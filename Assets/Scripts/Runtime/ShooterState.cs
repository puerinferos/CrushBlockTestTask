using System;
using Definitions;
using Runtime;

namespace Gameplay.Shooters
{
	public sealed class ShooterState
	{
		public BlockColor Color { get; }
		public ShooterAddress Address { get; }
		public int RemainingCharges { get; private set; }

		public bool HasCharges => RemainingCharges > 0;

		public ShooterState(
			ShooterDefinition definition,
			ShooterAddress address)
		{
			if (definition == null)
				throw new ArgumentNullException(nameof(definition));

			if (definition.Charges <= 0)
			{
				throw new ArgumentOutOfRangeException(
					nameof(definition),
					"Shooter must contain at least one charge.");
			}

			Color = definition.Color;
			RemainingCharges = definition.Charges;
			Address = address;
		}
		
		public ShooterStatus Status { get; private set; } =
			ShooterStatus.Queued;

		public void BeginDeployment()
		{
			if (Status != ShooterStatus.Queued)
			{
				throw new InvalidOperationException(
					$"Cannot deploy shooter in state {Status}.");
			}

			Status = ShooterStatus.MovingToSlot;
		}

		public void Activate()
		{
			if (Status != ShooterStatus.MovingToSlot)
			{
				throw new InvalidOperationException(
					$"Cannot activate shooter in state {Status}.");
			}

			Status = ShooterStatus.Active;
		}

		public void Complete()
		{
			if (Status != ShooterStatus.Active || HasCharges)
			{
				throw new InvalidOperationException(
					"Only an active shooter without charges can complete.");
			}

			Status = ShooterStatus.Completed;
		}

		public void SpendCharge()
		{
			if (!HasCharges)
			{
				throw new InvalidOperationException(
					"Shooter has no remaining charges.");
			}

			RemainingCharges--;
		}
	}
}