using System.Collections.Generic;
using Definitions;
using UnityEngine;

namespace SO
{
	[CreateAssetMenu(fileName = "Level_", menuName = "Color Block Crush/Level")]
	public class LevelDefinition : ScriptableObject
	{
		[Min(1)] [SerializeField] private int levelNumber = 1;

		[SerializeField] private List<BlockColumnDefinition> blockColumns = new();

		[SerializeField] private List<ShooterQueueColumnDefinition> shooterColumns = new();

		public int LevelNumber => levelNumber;
		public IReadOnlyList<BlockColumnDefinition> BlockColumns => blockColumns;
		public IReadOnlyList<ShooterQueueColumnDefinition> ShooterColumns => shooterColumns;

		[ContextMenu("Validate Level")]
		private void ValidateLevel()
		{
			var warnings = new List<string>();

			ValidateChargeCounts(warnings);

			if (warnings.Count > 0)
			{
				Debug.LogWarning(
					$"Level {LevelNumber} has warnings:\n" +
					$"- {string.Join("\n- ", warnings)}",
					this);
			}
		}

		private void ValidateChargeCounts(ICollection<string> warnings)
		{
			var blocksByColor = new Dictionary<BlockColor, int>();
			var chargesByColor = new Dictionary<BlockColor, int>();

			foreach (BlockColumnDefinition column in BlockColumns)
			{
				if (column == null)
					continue;

				foreach (BlockStackDefinition blockStack in column.BlocksFrontToBack)
				{
					if (blockStack == null)
						continue;

					foreach (BlockColor color in blockStack.LayersTopToBottom)
						AddCount(blocksByColor, color, 1);
				}
			}

			foreach (ShooterQueueColumnDefinition column in ShooterColumns)
			{
				if (column == null)
					continue;

				foreach (ShooterDefinition shooter in column.ShootersFrontToBack)
				{
					if (shooter != null)
					{
						AddCount(
							chargesByColor,
							shooter.Color,
							shooter.Charges);
					}
				}
			}

			foreach (KeyValuePair<BlockColor, int> pair
			         in blocksByColor)
			{
				chargesByColor.TryGetValue(
					pair.Key,
					out int availableCharges);

				if (availableCharges < pair.Value)
				{
					warnings.Add(
						$"{pair.Key}: {pair.Value} blocks but only " +
						$"{availableCharges} charges.");
				}
			}
		}

		private static void AddCount(
			IDictionary<BlockColor, int> counts,
			BlockColor color,
			int amount)
		{
			counts.TryGetValue(color, out int current);
			counts[color] = current + amount;
		}
	}
}