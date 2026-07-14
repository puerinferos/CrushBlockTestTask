namespace Runtime
{
	public enum BlockStatus
	{
		Available,
		Reserved,
		Destroyed
	}
	
	public readonly struct BlockAddress
	{
		public int ColumnIndex { get; }
		public int PositionIndex { get; }
		public int LayerIndex { get; }

		public BlockAddress(
			int columnIndex,
			int positionIndex,
			int layerIndex)
		{
			ColumnIndex = columnIndex;
			PositionIndex = positionIndex;
			LayerIndex = layerIndex;
		}

		public override string ToString()
		{
			return
				$"Column: {ColumnIndex}, " +
				$"Position: {PositionIndex}, " +
				$"Layer: {LayerIndex}";
		}
	}
	
	public readonly struct ShooterAddress
	{
		public int ColumnIndex { get; }
		public int PositionIndex { get; }

		public ShooterAddress(
			int columnIndex,
			int positionIndex)
		{
			ColumnIndex = columnIndex;
			PositionIndex = positionIndex;
		}
	}
	
	public enum ShooterStatus
	{
		Queued,
		MovingToSlot,
		Active,
		Completed
	}
	
	public enum GameOutcome
	{
		Playing,
		Won,
		Lost
	}
}