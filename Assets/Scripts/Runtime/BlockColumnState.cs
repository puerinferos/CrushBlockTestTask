using System;
using System.Collections.Generic;
using Definitions;

namespace Runtime
{
	public class BlockColumnState
	{
		private readonly Queue<BlockState> blocks = new();

		public bool HasTarget => blocks.Count > 0;

		public BlockColumnState(
			BlockColumnDefinition definition,
			int columnIndex)
		{
			FillQueue(definition, columnIndex);
		}
		
		public BlockState GetAvailableTarget()
		{
			if (blocks.Count == 0)
				return null;

			BlockState target = blocks.Peek();

			return target.IsAvailable
				? target
				: null;
		}

		public bool TryReserveTarget(
			BlockColor requestedColor,
			out BlockState target)
		{
			target = null;

			if (blocks.Count == 0)
				return false;

			BlockState firstBlock = blocks.Peek();

			if (!firstBlock.IsAvailable)
				return false;

			if (firstBlock.Color != requestedColor)
				return false;

			firstBlock.Reserve();
			target = firstBlock;

			/*
			 * This is the final layer of its position, so the
			 * next block position becomes logically available
			 * immediately.
			 */
			if (firstBlock.IsBottomLayer)
			{
				blocks.Dequeue();
			}

			return true;
		}

		public void ResolveHit(BlockState target)
		{
			if (target == null)
				throw new ArgumentNullException(nameof(target));

			target.Destroy();

			/*
			 * A non-final layer remains at the front of the
			 * queue while its shot is travelling. Only impact
			 * exposes the layer underneath it.
			 */
			if (!target.IsBottomLayer)
			{
				if (blocks.Count == 0 ||
				    !ReferenceEquals(blocks.Peek(), target))
				{
					throw new InvalidOperationException(
						"The resolved block is not at the " +
						"front of its column.");
				}

				blocks.Dequeue();
			}
		}

		private void FillQueue(
			BlockColumnDefinition definition,
			int columnIndex)
		{
			for (int positionIndex = 0; positionIndex < definition.BlocksFrontToBack.Count; positionIndex++)
			{
				BlockStackDefinition stack = definition.BlocksFrontToBack[positionIndex];

				for (int layerIndex = 0; layerIndex < stack.LayersTopToBottom.Count; layerIndex++)
				{
					bool isBottomLayer = layerIndex == stack.LayersTopToBottom.Count - 1;

					var address = new BlockAddress(
						columnIndex,
						positionIndex,
						layerIndex);

					var block = new BlockState(
						stack.LayersTopToBottom[layerIndex],
						address,
						isBottomLayer);

					blocks.Enqueue(block);
				}
			}
		}
	}
}