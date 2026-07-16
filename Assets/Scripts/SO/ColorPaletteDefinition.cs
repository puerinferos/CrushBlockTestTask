using System;
using System.Collections.Generic;
using Definitions;
using UnityEngine;

namespace Presentation
{
	[Serializable]
	public sealed class ColorMaterialEntry
	{
		[field: SerializeField]
		public BlockColor Color { get; private set; }

		[field: SerializeField]
		public Material Material { get; private set; }
	}

	[CreateAssetMenu(
		fileName = "ColorPalette",
		menuName = "Color Block Crush/Color Palette")]
	public sealed class ColorPaletteDefinition : ScriptableObject
	{
		[SerializeField]
		private List<ColorMaterialEntry> entries = new();

		public Material GetMaterial(BlockColor color)
		{
			foreach (ColorMaterialEntry entry in entries)
			{
				if (entry.Color == color)
					return entry.Material;
			}

			throw new InvalidOperationException(
				$"Material for {color} is not configured.");
		}
	}
}