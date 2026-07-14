using Definitions;
using Gameplay;
using Gameplay.Shooters;
using Gameplay.Slots;
using NUnit.Framework;

namespace Tests.EditMode
{
    public sealed class ShooterDeploymentServiceTests
    {
        [Test]
        public void Deployment_UsesFirstFreeSlot()
        {
            CreateSystem(
                out ShooterQueueState queue,
                out ActiveSlotsState slots,
                out ShooterDeploymentService deployment);

            ShooterState first =
                queue.Columns[0].PeekAvailable();

            bool result = deployment.TryDeploy(
                first,
                out ActiveSlotState slot);

            Assert.That(result, Is.True);
            Assert.That(slot.Index, Is.EqualTo(0));
            Assert.That(slot.Occupant, Is.SameAs(first));
            Assert.That(slots.OccupiedCount, Is.EqualTo(1));
        }

        [Test]
        public void MultipleShooters_UseSlotsLeftToRight()
        {
            CreateSystem(
                out ShooterQueueState queue,
                out _,
                out ShooterDeploymentService deployment);

            ShooterState first =
                queue.Columns[0].PeekAvailable();

            deployment.TryDeploy(
                first,
                out ActiveSlotState firstSlot);

            ShooterState second =
                queue.Columns[0].PeekAvailable();

            deployment.TryDeploy(
                second,
                out ActiveSlotState secondSlot);

            Assert.That(firstSlot.Index, Is.EqualTo(0));
            Assert.That(secondSlot.Index, Is.EqualTo(1));
        }

        [Test]
        public void FullSlots_LeaveShooterInQueue()
        {
            var queue = CreateQueue(6);
            var slots = new ActiveSlotsState(5);

            var deployment = new ShooterDeploymentService(
                queue,
                slots);

            for (int index = 0; index < 5; index++)
            {
                ShooterState shooter =
                    queue.Columns[0].PeekAvailable();

                Assert.That(
                    deployment.TryDeploy(shooter, out _),
                    Is.True);
            }

            ShooterState sixthShooter =
                queue.Columns[0].PeekAvailable();

            bool result = deployment.TryDeploy(
                sixthShooter,
                out ActiveSlotState assignedSlot);

            Assert.That(result, Is.False);
            Assert.That(assignedSlot, Is.Null);

            Assert.That(
                queue.Columns[0].PeekAvailable(),
                Is.SameAs(sixthShooter));
        }

        [Test]
        public void SameShooter_CannotBeDeployedTwice()
        {
            CreateSystem(
                out ShooterQueueState queue,
                out ActiveSlotsState slots,
                out ShooterDeploymentService deployment);

            ShooterState shooter =
                queue.Columns[0].PeekAvailable();

            bool firstResult =
                deployment.TryDeploy(shooter, out _);

            bool secondResult =
                deployment.TryDeploy(shooter, out _);

            Assert.That(firstResult, Is.True);
            Assert.That(secondResult, Is.False);
            Assert.That(slots.OccupiedCount, Is.EqualTo(1));
        }

        [Test]
        public void ReleasedSlot_IsUsedAgain()
        {
            CreateSystem(
                out ShooterQueueState queue,
                out ActiveSlotsState slots,
                out ShooterDeploymentService deployment);

            ShooterState first =
                queue.Columns[0].PeekAvailable();

            deployment.TryDeploy(
                first,
                out ActiveSlotState firstSlot);

            ShooterState second =
                queue.Columns[0].PeekAvailable();

            deployment.TryDeploy(second, out _);

            slots.Release(firstSlot);

            ShooterState third =
                queue.Columns[0].PeekAvailable();

            deployment.TryDeploy(
                third,
                out ActiveSlotState reusedSlot);

            Assert.That(reusedSlot.Index, Is.EqualTo(0));
        }

        private static void CreateSystem(
            out ShooterQueueState queue,
            out ActiveSlotsState slots,
            out ShooterDeploymentService deployment)
        {
            queue = CreateQueue(6);
            slots = new ActiveSlotsState(5);

            deployment = new ShooterDeploymentService(
                queue,
                slots);
        }

        private static ShooterQueueState CreateQueue(
            int shooterCount)
        {
            var shooters = new ShooterDefinition[shooterCount];

            for (int index = 0;
                 index < shooterCount;
                 index++)
            {
                shooters[index] = new ShooterDefinition(
                    BlockColor.Red,
                    3);
            }

            var column =
                new ShooterQueueColumnDefinition(shooters);

            return new ShooterQueueState(
                new[] { column });
        }
    }
}