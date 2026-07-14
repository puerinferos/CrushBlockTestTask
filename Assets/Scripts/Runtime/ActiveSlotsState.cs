using System;
using System.Collections.Generic;

namespace Gameplay.Slots
{
	public sealed class ActiveSlotsState
	{
		private readonly List<ActiveSlotState> slots;

		public IReadOnlyList<ActiveSlotState> Slots => slots;

		public int OccupiedCount { get; private set; }
		public bool HasFreeSlot => OccupiedCount < slots.Count;
		public bool IsFull => OccupiedCount == slots.Count;

		public ActiveSlotsState(int slotCount = 5)
		{
			if (slotCount <= 0)
			{
				throw new ArgumentOutOfRangeException(
					nameof(slotCount));
			}

			slots = new List<ActiveSlotState>(slotCount);

			for (int index = 0; index < slotCount; index++)
			{
				slots.Add(new ActiveSlotState(index));
			}
		}

		public ActiveSlotState GetFirstFreeSlot()
		{
			foreach (ActiveSlotState slot in slots)
			{
				if (slot.IsFree)
					return slot;
			}

			return null;
		}

		public void Occupy(
			ActiveSlotState slot,
			Shooters.ShooterState shooter)
		{
			ValidateOwnedSlot(slot);

			slot.Occupy(shooter);
			OccupiedCount++;
		}

		public Shooters.ShooterState Release(
			ActiveSlotState slot)
		{
			ValidateOwnedSlot(slot);

			Shooters.ShooterState shooter = slot.Release();
			OccupiedCount--;

			return shooter;
		}

		private void ValidateOwnedSlot(ActiveSlotState slot)
		{
			if (slot == null || !slots.Contains(slot))
			{
				throw new ArgumentException(
					"Slot does not belong to this collection.",
					nameof(slot));
			}
		}
	}
}