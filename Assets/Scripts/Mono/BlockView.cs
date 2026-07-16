using DG.Tweening;
using Runtime;
using UnityEngine;

namespace Presentation.Board
{
    public sealed class BlockView : MonoBehaviour
    {
        private const float DestroyDuration = .1f; 
        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private Transform aimPoint;
        [SerializeField] private ParticleSystem destroyParticles;

        [Header("Feedback")]
        [SerializeField]
        private float hitMoveDistance = 0.12f;

        [SerializeField]
        private float hitMoveDuration = 0.08f;

        private Vector3 defaultRendererLocalPosition;
        private Tween hitTween;

        public BlockAddress Address { get; private set; }

        public Vector3 AimPosition =>
            aimPoint != null
                ? aimPoint.position
                : transform.position;

        private void Awake()
        {
            CacheRendererPosition();
        }

        public void Initialize(
            BlockAddress address,
            Material material)
        {
            Address = address;
            meshRenderer.sharedMaterial = material;
            destroyParticles.GetComponent<ParticleSystemRenderer>().material = material;
            CacheRendererPosition();
        }

        public Tween PlayHitFeedback(Vector3 hitDirection)
        {
            if (meshRenderer == null || hitMoveDistance <= 0f)
                return null;

            Transform rendererTransform = meshRenderer.transform;
            Vector3 localDirection = rendererTransform.parent != null
                ? rendererTransform.parent.InverseTransformDirection(hitDirection.normalized)
                : hitDirection.normalized;

            if (localDirection.sqrMagnitude <= Mathf.Epsilon)
                return null;

            hitTween?.Kill();
            rendererTransform.localPosition = defaultRendererLocalPosition;

            hitTween = DOTween.Sequence()
                .Append(rendererTransform
                    .DOLocalMove(
                        defaultRendererLocalPosition +
                        localDirection.normalized * hitMoveDistance,
                        hitMoveDuration)
                    .SetEase(Ease.OutQuad))
                .Append(rendererTransform
                    .DOLocalMove(
                        defaultRendererLocalPosition,
                        hitMoveDuration)
                    .SetEase(Ease.OutSine));

            return hitTween;
        }

        public void DestroyView()
        {
            destroyParticles.transform.SetParent(null);
            
            transform.DOScale(.25f, DestroyDuration).OnComplete(() =>
            {
                destroyParticles.Play();
                Destroy(gameObject);
            });
        }

        private void CacheRendererPosition()
        {
            if (meshRenderer != null)
                defaultRendererLocalPosition = meshRenderer.transform.localPosition;
        }

        private void OnDestroy()
        {
            hitTween?.Kill();
        }
    }
}
