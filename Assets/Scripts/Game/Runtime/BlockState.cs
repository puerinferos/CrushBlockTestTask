using System;
using Definitions;

namespace Runtime
{
	public class BlockState
	{
		public BlockColor Color { get; }
		public BlockAddress Address { get; }
		public bool IsBottomLayer { get; }

		public BlockStatus Status { get; private set; }

		public bool IsAvailable =>
			Status == BlockStatus.Available;

		public BlockState(
			BlockColor color,
			BlockAddress address,
			bool isBottomLayer)
		{
			Color = color;
			Address = address;
			IsBottomLayer = isBottomLayer;
			Status = BlockStatus.Available;
		}

		public void Reserve()
		{
			if (Status != BlockStatus.Available)
			{
				throw new InvalidOperationException(
					$"Block {Address} is not available.");
			}

			Status = BlockStatus.Reserved;
		}

		public void Destroy()
		{
			if (Status != BlockStatus.Reserved)
			{
				throw new InvalidOperationException(
					$"Block {Address} was not reserved.");
			}

			Status = BlockStatus.Destroyed;
		}
	}
}