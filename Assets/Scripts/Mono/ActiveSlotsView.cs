using System;
using System.Collections.Generic;
using UnityEngine;

namespace Presentation.Slots
{
	public sealed class ActiveSlotsView : MonoBehaviour
	{
		[SerializeField]
		private List<Transform> slotPoints = new();

		public int Count => slotPoints.Count;

		public Transform GetSlotPoint(int index)
		{
			if (index < 0 || index >= slotPoints.Count)
			{
				throw new ArgumentOutOfRangeException(
					nameof(index));
			}

			return slotPoints[index];
		}
	}
}