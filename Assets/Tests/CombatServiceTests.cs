using System.Collections.Generic;
using Definitions;
using Gameplay;
using Gameplay.Combat;
using Gameplay.Shooters;
using Gameplay.Slots;
using NUnit.Framework;
using Runtime;

namespace Tests.EditMode
{
	public class CombatServiceTests
	{
		[Test]
		public void MovingShooter_DoesNotAttack()
		{
			CreateCombatSystem(
				BlockColor.Red,
				charges: 2,
				out BoardState board,
				out ActiveSlotState slot,
				out CombatService combat);

			IReadOnlyList<AttackState> attacks =
				combat.CreateAttackPass();

			Assert.That(attacks, Is.Empty);
			Assert.That(board.RemainingBlocks, Is.EqualTo(1));
			Assert.That(slot.Occupant.RemainingCharges, Is.EqualTo(2));
		}

		[Test]
		public void ActiveShooter_ReservesTargetAndSpendsCharge()
		{
			CreateCombatSystem(
				BlockColor.Red,
				charges: 2,
				out BoardState board,
				out ActiveSlotState slot,
				out CombatService combat);

			combat.MarkShooterArrived(slot);

			IReadOnlyList<AttackState> attacks =
				combat.CreateAttackPass();

			Assert.That(attacks.Count, Is.EqualTo(1));
			Assert.That(attacks[0].Target.Color, Is.EqualTo(BlockColor.Red));
			Assert.That(slot.Occupant.RemainingCharges, Is.EqualTo(1));
			Assert.That(board.HasPendingHits, Is.True);
		}

		[Test]
		public void NoMatchingTarget_DoesNotSpendCharge()
		{
			CreateCombatSystem(
				shooterColor: BlockColor.Blue,
				charges: 2,
				out _,
				out ActiveSlotState slot,
				out CombatService combat);

			combat.MarkShooterArrived(slot);
			combat.CreateAttackPass();

			Assert.That(slot.Occupant.RemainingCharges, Is.EqualTo(2));
			Assert.That(slot.IsFree, Is.False);
			Assert.That(combat.PendingAttackCount, Is.Zero);
		}

		[Test]
		public void FinalCharge_ReleasesSlotBeforeImpact()
		{
			CreateCombatSystem(
				BlockColor.Red,
				charges: 1,
				out BoardState board,
				out ActiveSlotState slot,
				out CombatService combat);

			combat.MarkShooterArrived(slot);

			IReadOnlyList<AttackState> attacks =
				combat.CreateAttackPass();

			Assert.That(slot.IsFree, Is.True);
			Assert.That(board.IsCleared, Is.False);
			Assert.That(combat.HasPendingAttacks, Is.True);

			combat.ResolveAttack(attacks[0]);

			Assert.That(board.IsCleared, Is.True);
			Assert.That(combat.HasPendingAttacks, Is.False);
			Assert.That(attacks[0].IsResolved, Is.True);
		}

		private static void CreateCombatSystem(
			BlockColor shooterColor,
			int charges,
			out BoardState board,
			out ActiveSlotState slot,
			out CombatService combat)
		{
			board = new BoardState(new[]
			{
				new BlockColumnDefinition(
					new BlockStackDefinition(BlockColor.Red))
			});

			var queue = new ShooterQueueState(new[]
			{
				new ShooterQueueColumnDefinition(
					new ShooterDefinition(
						shooterColor,
						charges))
			});

			var slots = new ActiveSlotsState(5);
			var deployment = new ShooterDeploymentService(queue, slots);

			ShooterState shooter =
				queue.Columns[0].PeekAvailable();

			deployment.TryDeploy(shooter, out slot);

			combat = new CombatService(board, slots);
		}
	}
}