using Definitions;
using Gameplay.Shooters;
using NUnit.Framework;

namespace Tests.EditMode
{
    public sealed class ShooterQueueStateTests
    {
        [Test]
        public void OnlyFirstShooterInColumnCanBeTaken()
        {
            var queue = CreateQueue(
                Column(
                    Shooter(BlockColor.Red),
                    Shooter(BlockColor.Blue)));

            ShooterState first =
                queue.Columns[0].PeekAvailable();

            bool result = queue.TryTake(first, out _);

            Assert.That(result, Is.True);
        }

        [Test]
        public void TakingShooterExposesNextShooter()
        {
            var queue = CreateQueue(
                Column(
                    Shooter(BlockColor.Red),
                    Shooter(BlockColor.Blue)));

            ShooterState first =
                queue.Columns[0].PeekAvailable();

            queue.TryTake(first, out _);

            ShooterState second =
                queue.Columns[0].PeekAvailable();

            Assert.That(second, Is.Not.Null);
            Assert.That(second.Color, Is.EqualTo(BlockColor.Blue));
            Assert.That(
                second.Address.PositionIndex,
                Is.EqualTo(1));
        }

        [Test]
        public void ObstructedShooterCannotBeTaken()
        {
            var columnDefinition = Column(
                Shooter(BlockColor.Red),
                Shooter(BlockColor.Blue));

            var queue = CreateQueue(columnDefinition);

            ShooterState first =
                queue.Columns[0].PeekAvailable();

            queue.TryTake(first, out _);

            bool takingOldShooterAgain =
                queue.TryTake(first, out _);

            Assert.That(takingOldShooterAgain, Is.False);
        }

        private static ShooterQueueState CreateQueue(
            params ShooterQueueColumnDefinition[] columns)
        {
            return new ShooterQueueState(columns);
        }

        private static ShooterQueueColumnDefinition Column(
            params ShooterDefinition[] shooters)
        {
            return new ShooterQueueColumnDefinition(shooters);
        }

        private static ShooterDefinition Shooter(
            BlockColor color,
            int charges = 3)
        {
            return new ShooterDefinition(color, charges);
        }
    }
}