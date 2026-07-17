using System;
using Gameplay.Shooters;
using Gameplay.Slots;

namespace Gameplay
{
	public sealed class ShooterDeploymentService
	{
		private readonly ShooterQueueState shooterQueue;
		private readonly ActiveSlotsState activeSlots;

		public ShooterDeploymentService(
			ShooterQueueState shooterQueue,
			ActiveSlotsState activeSlots)
		{
			this.shooterQueue = shooterQueue ??
			                    throw new ArgumentNullException(
				                    nameof(shooterQueue));

			this.activeSlots = activeSlots ??
			                   throw new ArgumentNullException(
				                   nameof(activeSlots));
		}

		public bool TryDeploy(
			ShooterState requestedShooter,
			out ActiveSlotState assignedSlot)
		{
			assignedSlot = null;

			/*
			 * Find a slot before removing the shooter from its
			 * queue. This ensures a failed deployment doesn't
			 * lose the shooter.
			 */
			ActiveSlotState freeSlot =
				activeSlots.GetFirstFreeSlot();

			if (freeSlot == null)
				return false;

			if (!shooterQueue.TryTake(
				    requestedShooter,
				    out ShooterState takenShooter))
			{
				return false;
			}

			takenShooter.BeginDeployment();
			activeSlots.Occupy(freeSlot, takenShooter);

			assignedSlot = freeSlot;
			return true;
		}
	}
}