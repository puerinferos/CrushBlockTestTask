using System;
using Gameplay.Combat;
using Gameplay.Shooters;
using Gameplay.Slots;
using Runtime;

namespace Gameplay.State
{
    public sealed class OutcomeEvaluator
    {
        private readonly BoardState board;
        private readonly ShooterQueueState shooterQueue;
        private readonly ActiveSlotsState activeSlots;
        private readonly CombatService combat;

        public OutcomeEvaluator(
            BoardState board,
            ShooterQueueState shooterQueue,
            ActiveSlotsState activeSlots,
            CombatService combat)
        {
            this.board = board ??
                throw new ArgumentNullException(nameof(board));

            this.shooterQueue = shooterQueue ??
                throw new ArgumentNullException(
                    nameof(shooterQueue));

            this.activeSlots = activeSlots ??
                throw new ArgumentNullException(
                    nameof(activeSlots));

            this.combat = combat ??
                throw new ArgumentNullException(nameof(combat));
        }

        public GameOutcome Evaluate()
        {
            // Victory always has the highest priority.
            if (board.IsCleared)
                return GameOutcome.Won;

            /*
             * A projectile may destroy a block or expose a lower
             * layer, so we cannot declare a deadlock yet.
             */
            if (combat.HasPendingAttacks)
                return GameOutcome.Playing;
            
            /*
             * A column collapse can expose the next valid target.
             * Declaring loss during the collapse animation would be
             * premature because columns intentionally report no
             * available target until they are ready again.
             */
            if (board.HasPendingHits ||
                board.HasCollapsingColumns)
            {
                return GameOutcome.Playing;
            }

            foreach (ActiveSlotState slot in activeSlots.Slots)
            {
                ShooterState shooter = slot.Occupant;

                if (shooter == null)
                    continue;

                /*
                 * This shooter will become active after its
                 * movement animation completes.
                 */
                if (shooter.Status == ShooterStatus.MovingToSlot)
                    return GameOutcome.Playing;

                if (shooter.Status == ShooterStatus.Active &&
                    board.HasAvailableTarget(shooter.Color))
                {
                    return GameOutcome.Playing;
                }
            }

            /*
             * The player can still make a valid input, even if
             * the selected shooter may later become stuck.
             */
            if (activeSlots.HasFreeSlot &&
                shooterQueue.HasAvailableShooters)
            {
                return GameOutcome.Playing;
            }

            return GameOutcome.Lost;
        }
    }
}
