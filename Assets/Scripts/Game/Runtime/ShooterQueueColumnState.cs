using System;
using System.Collections.Generic;
using Definitions;
using Runtime;

namespace Gameplay.Shooters
{
	public sealed class ShooterQueueColumnState
	{
		private readonly Queue<ShooterState> shooters = new();
		private readonly List<ShooterState> allShooters = new();

		public IReadOnlyList<ShooterState> AllShooters =>
			allShooters;
		
		public IEnumerable<ShooterState> QueuedShooters =>
			shooters;
		
		public int Count => shooters.Count;
		public bool HasShooters => shooters.Count > 0;

		public ShooterQueueColumnState(
			ShooterQueueColumnDefinition definition,
			int columnIndex)
		{
			if (definition == null)
				throw new ArgumentNullException(nameof(definition));

			for (int positionIndex = 0;
			     positionIndex <
			     definition.ShootersFrontToBack.Count;
			     positionIndex++)
			{
				var address = new ShooterAddress(
					columnIndex,
					positionIndex);

				var shooter = new ShooterState(
					definition.ShootersFrontToBack[positionIndex],
					address);

				shooters.Enqueue(shooter);
				allShooters.Add(shooter);
			}
		}

		public ShooterState PeekAvailable()
		{
			return shooters.Count > 0
				? shooters.Peek()
				: null;
		}

		public bool TryTake(
			ShooterState requestedShooter,
			out ShooterState takenShooter)
		{
			takenShooter = null;

			if (requestedShooter == null || shooters.Count == 0)
				return false;

			if (!ReferenceEquals(
				    shooters.Peek(),
				    requestedShooter))
			{
				return false;
			}

			takenShooter = shooters.Dequeue();
			return true;
		}
	}
}
