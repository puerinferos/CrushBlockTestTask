using System;
using System.Collections.Generic;
using System.Linq;
using Definitions;
using SO;

namespace Runtime
{
	public class BoardState
	{
		private readonly List<BlockColumnState> columns;

        public IReadOnlyList<BlockColumnState> Columns => columns;

        public int RemainingBlocks { get; private set; }
        public int ReservedBlocks { get; private set; }

        public bool IsCleared => RemainingBlocks == 0;
        public bool HasPendingHits => ReservedBlocks > 0;
        public bool HasCollapsingColumns => columns.Any(column => column.IsCollapsing);

        public event Action<BlockState> TargetReserved;
        public event Action<BlockState> BlockDestroyed;

        public BoardState(LevelDefinition definition)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));

            columns = new List<BlockColumnState>(
                definition.BlockColumns.Count);

            for (int columnIndex = 0;
                 columnIndex < definition.BlockColumns.Count;
                 columnIndex++)
            {
                BlockColumnDefinition columnDefinition =
                    definition.BlockColumns[columnIndex];

                columns.Add(new BlockColumnState(
                    columnDefinition,
                    columnIndex));
            }

            RemainingBlocks = CountBlocks(definition);
        }
        
        public BoardState(
            IReadOnlyList<BlockColumnDefinition> definitions)
        {
            if (definitions == null)
                throw new ArgumentNullException(nameof(definitions));

            columns = new List<BlockColumnState>(
                definitions.Count);

            for (int columnIndex = 0;
                 columnIndex < definitions.Count;
                 columnIndex++)
            {
                columns.Add(new BlockColumnState(
                    definitions[columnIndex],
                    columnIndex));
            }

            RemainingBlocks = definitions.Sum(
                column => column.BlocksFrontToBack.Sum(
                    stack => stack.LayersTopToBottom.Count));
        }

        public bool TryReserveTarget(
            BlockColor color,
            out BlockState target)
        {
            // Iterating in list order produces left-to-right priority.
            foreach (BlockColumnState column in columns)
            {
                if (!column.TryReserveTarget(color, out target))
                    continue;

                ReservedBlocks++;
                TargetReserved?.Invoke(target);

                return true;
            }

            target = null;
            return false;
        }

        public bool HasAvailableTarget(BlockColor color)
        {
            foreach (BlockColumnState column in columns)
            {
                BlockState target = column.GetAvailableTarget();

                if (target != null && target.Color == color)
                    return true;
            }

            return false;
        }

        public bool ResolveHit(BlockState target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            int columnIndex = target.Address.ColumnIndex;

            if (columnIndex < 0 ||
                columnIndex >= columns.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(target));
            }

            bool requiresCollapse =
                columns[columnIndex].ResolveHit(target);

            RemainingBlocks--;
            ReservedBlocks--;

            BlockDestroyed?.Invoke(target);

            return requiresCollapse;
        }
        
        public void CompleteColumnCollapse(int columnIndex)
        {
            if (columnIndex < 0 ||
                columnIndex >= columns.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(columnIndex));
            }

            columns[columnIndex].CompleteCollapse();
        }

        private static int CountBlocks(
            LevelDefinition definition)
        {
            return definition.BlockColumns.Sum(
                column => column.BlocksFrontToBack.Sum(
                    stack => stack.LayersTopToBottom.Count));
        }
	}
}