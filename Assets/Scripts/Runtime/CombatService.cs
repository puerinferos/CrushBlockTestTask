using System;
using System.Collections.Generic;
using System.Linq;
using Gameplay.Shooters;
using Gameplay.Slots;
using Runtime;

namespace Gameplay.Combat
{
    public sealed class CombatService
    {
        private readonly BoardState board;
        private readonly ActiveSlotsState activeSlots;
        private readonly HashSet<AttackState> pendingAttacks = new();

        public int PendingAttackCount => pendingAttacks.Count;
        public bool HasPendingAttacks => pendingAttacks.Count > 0;

        public CombatService(
            BoardState board,
            ActiveSlotsState activeSlots)
        {
            this.board = board ??
                throw new ArgumentNullException(nameof(board));

            this.activeSlots = activeSlots ??
                throw new ArgumentNullException(
                    nameof(activeSlots));
        }

        public void MarkShooterArrived(ActiveSlotState slot)
        {
            ValidateOccupiedSlot(slot);
            slot.Occupant.Activate();
        }

        public IReadOnlyList<AttackState> CreateAttackPass()
        {
            var attacks = new List<AttackState>();

            // Slot list order guarantees left-to-right priority.
            foreach (ActiveSlotState slot in activeSlots.Slots)
            {
                ShooterState shooter = slot.Occupant;

                if (shooter == null ||
                    shooter.Status != ShooterStatus.Active)
                {
                    continue;
                }

                if (!board.TryReserveTarget(
                        shooter.Color,
                        out BlockState target))
                {
                    // No target: shooter remains in its slot.
                    continue;
                }

                shooter.SpendCharge();

                var attack = new AttackState(
                    shooter,
                    target,
                    slot.Index);

                pendingAttacks.Add(attack);
                attacks.Add(attack);

                if (!shooter.HasCharges)
                {
                    shooter.Complete();
                    activeSlots.Release(slot);
                }
            }

            return attacks;
        }

        public bool ResolveAttack(AttackState attack)
        {
            if (attack == null)
                throw new ArgumentNullException(nameof(attack));

            if (!pendingAttacks.Remove(attack))
            {
                throw new InvalidOperationException(
                    "Attack does not belong to this combat service " +
                    "or was already resolved.");
            }

            bool requiresCollapse =
                board.ResolveHit(attack.Target);

            attack.MarkResolved();

            return requiresCollapse;
        }

        private void ValidateOccupiedSlot(ActiveSlotState slot)
        {
            if (slot == null ||
                !activeSlots.Slots.Contains(slot) ||
                slot.IsFree)
            {
                throw new ArgumentException(
                    "An occupied slot from this collection is required.",
                    nameof(slot));
            }
        }
    }
}