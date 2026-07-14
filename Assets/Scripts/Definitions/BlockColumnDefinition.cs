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
	public class BlockStackDefinition
	{
		[field: SerializeField] public List<BlockColor> LayersTopToBottom { get; private set; } = new();
		
		public BlockStackDefinition()
		{
		}

		public BlockStackDefinition(params BlockColor[] layers)
		{
			LayersTopToBottom = new List<BlockColor>(layers);
		}
	}

	[Serializable]
	public class BlockColumnDefinition
	{
		[field: SerializeField] public List<BlockStackDefinition> BlocksFrontToBack { get; private set; } = new();
		
		public BlockColumnDefinition()
		{
		}

		public BlockColumnDefinition(
			params BlockStackDefinition[] blocks)
		{
			BlocksFrontToBack =
				new List<BlockStackDefinition>(blocks);
		}
	}

	[Serializable]
	public class ShooterDefinition
	{
		[field: SerializeField] public BlockColor Color { get; private set; }
		[field: SerializeField] public int Charges { get; private set; }
		
		public ShooterDefinition()
		{
		}

		public ShooterDefinition(
			BlockColor color,
			int charges)
		{
			Color = color;
			Charges = charges;
		}
	}

	[Serializable]
	public class ShooterQueueColumnDefinition
	{
		[field: SerializeField] public List<ShooterDefinition> ShootersFrontToBack { get; private set; }
		
		public ShooterQueueColumnDefinition()
		{
		}

		public ShooterQueueColumnDefinition(
			params ShooterDefinition[] shooters)
		{
			ShootersFrontToBack =
				new List<ShooterDefinition>(shooters);
		}
	}
}