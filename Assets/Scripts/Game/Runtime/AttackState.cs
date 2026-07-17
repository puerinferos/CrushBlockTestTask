using System;
using Gameplay.Shooters;
using Runtime;

namespace Gameplay.Combat
{
	public sealed class AttackState
	{
		public ShooterState Shooter { get; }
		public BlockState Target { get; }
		public int SlotIndex { get; }

		public bool IsResolved { get; private set; }

		public AttackState(
			ShooterState shooter,
			BlockState target,
			int slotIndex)
		{
			Shooter = shooter ??
			          throw new ArgumentNullException(nameof(shooter));

			Target = target ??
			         throw new ArgumentNullException(nameof(target));

			SlotIndex = slotIndex;
		}

		internal void MarkResolved()
		{
			if (IsResolved)
			{
				throw new InvalidOperationException(
					"Attack was already resolved.");
			}

			IsResolved = true;
		}
	}
}