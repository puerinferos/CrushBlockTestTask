using Definitions;
using NUnit.Framework;
using Runtime;

namespace Tests.EditMode
{
    public sealed class BoardStateTests
    {
        [Test]
        public void ReserveTarget_SelectsColumnsFromLeftToRight()
        {
            var board = CreateBoard(
                Column(Stack(BlockColor.Red)),
                Column(Stack(BlockColor.Red)));

            bool firstResult = board.TryReserveTarget(
                BlockColor.Red,
                out BlockState firstTarget);

            bool secondResult = board.TryReserveTarget(
                BlockColor.Red,
                out BlockState secondTarget);

            Assert.That(firstResult, Is.True);
            Assert.That(secondResult, Is.True);

            Assert.That(
                firstTarget.Address.ColumnIndex,
                Is.EqualTo(0));

            Assert.That(
                secondTarget.Address.ColumnIndex,
                Is.EqualTo(1));
        }

        [Test]
        public void ReserveTarget_SkipsColumnWithWrongColor()
        {
            var board = CreateBoard(
                Column(Stack(BlockColor.Blue)),
                Column(Stack(BlockColor.Red)));

            bool result = board.TryReserveTarget(
                BlockColor.Red,
                out BlockState target);

            Assert.That(result, Is.True);

            Assert.That(
                target.Address.ColumnIndex,
                Is.EqualTo(1));
        }

        [Test]
        public void LowerLayer_IsUnavailableUntilUpperLayerDestroyed()
        {
            var board = CreateBoard(
                Column(Stack(
                    BlockColor.Red,
                    BlockColor.Blue)));

            bool redResult = board.TryReserveTarget(
                BlockColor.Red,
                out BlockState redTarget);

            bool blueBeforeImpact = board.TryReserveTarget(
                BlockColor.Blue,
                out _);

            board.ResolveHit(redTarget);

            bool blueAfterImpact = board.TryReserveTarget(
                BlockColor.Blue,
                out BlockState blueTarget);

            Assert.That(redResult, Is.True);
            Assert.That(blueBeforeImpact, Is.False);
            Assert.That(blueAfterImpact, Is.True);

            Assert.That(
                blueTarget.Address.LayerIndex,
                Is.EqualTo(1));
        }

        [Test]
        public void NextPosition_BecomesAvailableWhenPreviousIsReserved()
        {
            var board = CreateBoard(
                Column(
                    Stack(BlockColor.Red),
                    Stack(BlockColor.Red)));

            bool firstResult = board.TryReserveTarget(
                BlockColor.Red,
                out BlockState firstTarget);

            bool secondResult = board.TryReserveTarget(
                BlockColor.Red,
                out BlockState secondTarget);

            Assert.That(firstResult, Is.True);
            Assert.That(secondResult, Is.True);

            Assert.That(
                firstTarget.Address.PositionIndex,
                Is.EqualTo(0));

            Assert.That(
                secondTarget.Address.PositionIndex,
                Is.EqualTo(1));
        }

        [Test]
        public void Board_IsClearedOnlyAfterFinalHitIsResolved()
        {
            var board = CreateBoard(
                Column(Stack(BlockColor.Red)));

            board.TryReserveTarget(
                BlockColor.Red,
                out BlockState target);

            Assert.That(board.IsCleared, Is.False);
            Assert.That(board.HasPendingHits, Is.True);
            Assert.That(board.RemainingBlocks, Is.EqualTo(1));

            board.ResolveHit(target);

            Assert.That(board.IsCleared, Is.True);
            Assert.That(board.HasPendingHits, Is.False);
            Assert.That(board.RemainingBlocks, Is.EqualTo(0));
        }

        private static BoardState CreateBoard(
            params BlockColumnDefinition[] columns)
        {
            return new BoardState(columns);
        }

        private static BlockColumnDefinition Column(
            params BlockStackDefinition[] positions)
        {
            return new BlockColumnDefinition(positions);
        }

        private static BlockStackDefinition Stack(
            params BlockColor[] layers)
        {
            return new BlockStackDefinition(layers);
        }
    }
}