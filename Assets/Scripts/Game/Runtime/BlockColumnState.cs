using System;
using System.Collections.Generic;
using Definitions;

namespace Runtime
{
	public class BlockColumnState
	{
		public BlockColumnStatus Status { get; private set; } = BlockColumnStatus.Ready;
		public bool IsCollapsing => Status == BlockColumnStatus.Collapsing;
		
		private readonly Queue<BlockState> blocks = new();

		public bool HasTarget => blocks.Count > 0;

		public BlockColumnState(
			BlockColumnDefinition definition,
			int columnIndex)
		{
			FillQueue(definition, columnIndex);
		}
		
		public BlockState GetAvailableTarget()
		{
			if (Status != BlockColumnStatus.Ready ||
			    blocks.Count == 0)
			{
				return null;
			}

			BlockState target = blocks.Peek();

			return target.IsAvailable
				? target
				: null;
		}

		public bool TryReserveTarget(
			BlockColor requestedColor,
			out BlockState target)
		{
			target = GetAvailableTarget();

			if (target == null ||
			    target.Color != requestedColor)
			{
				target = null;
				return false;
			}

			target.Reserve();

			// Do not dequeue until impact.
			return true;
		}

		public bool ResolveHit(BlockState target)
		{
			if (target == null)
				throw new ArgumentNullException(nameof(target));

			if (blocks.Count == 0 ||
			    !ReferenceEquals(blocks.Peek(), target))
			{
				throw new InvalidOperationException(
					"Resolved block is not at the front " +
					"of its column.");
			}

			target.Destroy();
			blocks.Dequeue();

			/*
			 * If this was the bottom layer, the complete block
			 * position is gone. Remaining positions must move.
			 *
			 * When it wasn't the bottom layer, only another layer
			 * of the same position was exposed, so no column movement
			 * is required.
			 */
			bool requiresCollapse =
				target.IsBottomLayer &&
				blocks.Count > 0;

			if (requiresCollapse)
			{
				Status = BlockColumnStatus.Collapsing;
			}

			return requiresCollapse;
		}
		
		public void CompleteCollapse()
		{
			if (Status != BlockColumnStatus.Collapsing)
			{
				throw new InvalidOperationException(
					"Column is not collapsing.");
			}

			Status = BlockColumnStatus.Ready;
		}

		private void FillQueue(
			BlockColumnDefinition definition,
			int columnIndex)
		{
			for (int positionIndex = 0; positionIndex < definition.BlocksFrontToBack.Count; positionIndex++)
			{
				BlockStackDefinition stack = definition.BlocksFrontToBack[positionIndex];

				for (int layerIndex = 0; layerIndex < stack.LayersTopToBottom.Count; layerIndex++)
				{
					bool isBottomLayer = layerIndex == stack.LayersTopToBottom.Count - 1;

					var address = new BlockAddress(
						columnIndex,
						positionIndex,
						layerIndex);

					var block = new BlockState(
						stack.LayersTopToBottom[layerIndex],
						address,
						isBottomLayer);

					blocks.Enqueue(block);
				}
			}
		}
	}
}