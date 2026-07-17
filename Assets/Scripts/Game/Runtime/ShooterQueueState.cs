using System;
using System.Collections.Generic;
using Definitions;
using SO;

namespace Gameplay.Shooters
{
	public sealed class ShooterQueueState
	{
		private readonly List<ShooterQueueColumnState> columns;

		public IReadOnlyList<ShooterQueueColumnState> Columns =>
			columns;
		
		public bool HasAvailableShooters
		{
			get
			{
				foreach (ShooterQueueColumnState column in columns)
				{
					if (column.HasShooters)
						return true;
				}

				return false;
			}
		}

		public ShooterQueueState(LevelDefinition definition)
			: this(definition != null
				? definition.ShooterColumns
				: throw new ArgumentNullException(
					nameof(definition)))
		{
		}

		public ShooterQueueState(
			IReadOnlyList<ShooterQueueColumnDefinition> definitions)
		{
			if (definitions == null)
				throw new ArgumentNullException(nameof(definitions));

			columns = new List<ShooterQueueColumnState>(
				definitions.Count);

			for (int columnIndex = 0;
			     columnIndex < definitions.Count;
			     columnIndex++)
			{
				columns.Add(new ShooterQueueColumnState(
					definitions[columnIndex],
					columnIndex));
			}
		}

		public bool TryTake(
			ShooterState requestedShooter,
			out ShooterState takenShooter)
		{
			takenShooter = null;

			if (requestedShooter == null)
				return false;

			int columnIndex =
				requestedShooter.Address.ColumnIndex;

			if (columnIndex < 0 ||
			    columnIndex >= columns.Count)
			{
				return false;
			}

			return columns[columnIndex].TryTake(
				requestedShooter,
				out takenShooter);
		}
	}
}