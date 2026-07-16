using DG.Tweening;
using UnityEngine;

namespace Presentation.Combat
{
    public sealed class ProjectileView : MonoBehaviour
    {
        public Tween Fly(
            Vector3 startPosition,
            Vector3 targetPosition,
            float duration)
        {
            transform.position = startPosition;

            if (duration <= 0f)
            {
                transform.position = targetPosition;
                return null;
            }

            return transform
                .DOMove(targetPosition, duration)
                .SetEase(Ease.Linear);
        }
    }
}
