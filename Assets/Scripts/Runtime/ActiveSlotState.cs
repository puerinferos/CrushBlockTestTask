using System;
using Gameplay.Shooters;

namespace Gameplay.Slots
{
	public sealed class ActiveSlotState
	{
		public int Index { get; }
		public ShooterState Occupant { get; private set; }

		public bool IsFree => Occupant == null;

		public ActiveSlotState(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException(
					nameof(index));
			}

			Index = index;
		}

		public void Occupy(ShooterState shooter)
		{
			if (!IsFree)
			{
				throw new InvalidOperationException(
					$"Slot {Index} is already occupied.");
			}

			Occupant = shooter ??
			           throw new ArgumentNullException(nameof(shooter));
		}

		public ShooterState Release()
		{
			if (IsFree)
			{
				throw new InvalidOperationException(
					$"Slot {Index} is already free.");
			}

			ShooterState releasedShooter = Occupant;
			Occupant = null;

			return releasedShooter;
		}
	}
}