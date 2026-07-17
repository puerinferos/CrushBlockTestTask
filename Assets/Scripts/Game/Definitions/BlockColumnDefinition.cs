using System;
using System.Collections.Generic;
using UnityEngine;

namespace Definitions
{
	public enum BlockColor
	{
		Red,
		Blue,
		Green,
		Yellow,
		Purple
	}

	[Serializable]
	public sealed class BlockStackDefinition
	{
		[SerializeField]
		private List<BlockColor> layersTopToBottom = new();

		public IReadOnlyList<BlockColor> LayersTopToBottom =>
			layersTopToBottom;

		public BlockStackDefinition()
		{
		}

		public BlockStackDefinition(params BlockColor[] layers)
		{
			layersTopToBottom = new List<BlockColor>(layers);
		}
	}
	[Serializable]
	public sealed class BlockColumnDefinition
	{
		[SerializeField]
		private List<BlockStackDefinition> blocksFrontToBack = new();

		public IReadOnlyList<BlockStackDefinition>
			BlocksFrontToBack => blocksFrontToBack;

		public BlockColumnDefinition()
		{
		}

		public BlockColumnDefinition(
			params BlockStackDefinition[] blocks)
		{
			blocksFrontToBack =
				new List<BlockStackDefinition>(blocks);
		}
	}

	[Serializable]
	public sealed class ShooterDefinition
	{
		[SerializeField]
		private BlockColor color;

		[Min(1)]
		[SerializeField]
		private int charges = 1;

		public BlockColor Color => color;
		public int Charges => charges;

		public ShooterDefinition()
		{
		}

		public ShooterDefinition(
			BlockColor color,
			int charges)
		{
			this.color = color;
			this.charges = charges;
		}
	}

	[Serializable]
	public sealed class ShooterQueueColumnDefinition
	{
		[SerializeField]
		private List<ShooterDefinition> shootersFrontToBack = new();

		public IReadOnlyList<ShooterDefinition>
			ShootersFrontToBack => shootersFrontToBack;

		public ShooterQueueColumnDefinition()
		{
		}

		public ShooterQueueColumnDefinition(
			params ShooterDefinition[] shooters)
		{
			shootersFrontToBack =
				new List<ShooterDefinition>(shooters);
		}
	}
}