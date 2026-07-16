using System;
using DG.Tweening;
using Gameplay.Shooters;
using Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Presentation.Shooters
{
    public sealed class ShooterView :
        MonoBehaviour,
        IPointerClickHandler
    {
        [SerializeField] private MeshRenderer[] meshRenderer;
        [SerializeField] private Transform projectileOrigin;
        [SerializeField] private Collider interactionCollider;
        [SerializeField] private Transform shooterHead;
        [SerializeField] private TMP_Text chargesText;

        [Header("Feedback")]
        [SerializeField] private float shootShakeStrength = 0.06f;
        [SerializeField] private float shootShakeDuration = 0.12f;
        [SerializeField] private int shootShakeVibrato = 12;

        private const float HeadRotationDuration = 0.12f;

        private Transform[] rendererTransforms;
        private Vector3[] defaultRendererLocalPositions;
        private Quaternion defaultHeadLocalRotation;
        private Tween headRotationTween;
        private Sequence shootFeedbackTween;
        private int activeAimCount;

        public bool IsSelectable { get; private set; }

        public ShooterState State { get; private set; }

        public Vector3 ProjectileOrigin =>
            projectileOrigin != null
                ? projectileOrigin.position
                : transform.position;

        public event Action<ShooterView> Clicked;

        private void Awake()
        {
            CacheDefaultHeadRotation();
            CacheRendererPositions();
        }

        public void Initialize(
            ShooterState state,
            Material material)
        {
            State = state;

            CacheDefaultHeadRotation();
            CacheRendererPositions();
            RefreshCharges();

            foreach (var meshRenderer1 in meshRenderer)
                meshRenderer1.material = material;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsSelectable ||
                State == null ||
                State.Status != ShooterStatus.Queued)
            {
                return;
            }

            Clicked?.Invoke(this);
        }

        public void AimAt(Vector3 targetPosition)
        {
            if (shooterHead == null)
                return;

            activeAimCount++;
            headRotationTween?.Kill();
            headRotationTween = shooterHead
                .DOLookAt(targetPosition, HeadRotationDuration)
                .SetEase(Ease.OutSine);
        }

        public void PlayShootFeedback()
        {
            if (rendererTransforms == null ||
                rendererTransforms.Length == 0 ||
                shootShakeStrength <= 0f ||
                shootShakeDuration <= 0f)
            {
                return;
            }

            shootFeedbackTween?.Kill();
            shootFeedbackTween = DOTween.Sequence();

            for (int index = 0; index < rendererTransforms.Length; index++)
            {
                int rendererIndex = index;
                Transform rendererTransform = rendererTransforms[index];
                if (rendererTransform == null)
                    continue;

                rendererTransform.localPosition =
                    defaultRendererLocalPositions[index];

                shootFeedbackTween.Join(
                    rendererTransform
                        .DOShakePosition(
                            shootShakeDuration,
                            shootShakeStrength,
                            shootShakeVibrato)
                        .SetEase(Ease.OutQuad)
                        .OnComplete(() =>
                        {
                            rendererTransform.localPosition =
                                defaultRendererLocalPositions[rendererIndex];
                        }));
            }
        }

        public void ResetAim()
        {
            if (shooterHead == null)
                return;

            activeAimCount = Mathf.Max(0, activeAimCount - 1);
            if (activeAimCount > 0)
                return;

            headRotationTween?.Kill();
            headRotationTween = shooterHead
                .DOLocalRotateQuaternion(
                    defaultHeadLocalRotation,
                    HeadRotationDuration)
                .SetEase(Ease.OutSine);
        }

        public void RefreshCharges()
        {
            if (chargesText == null || State == null)
                return;

            chargesText.text = State.RemainingCharges.ToString();
        }
        
        public void Complete()
        {
            SetSelectable(false);
            gameObject.SetActive(false);
        }
        
        public Tween MoveToSlot(
            Transform slotPoint,
            float duration)
        {
            if (slotPoint == null)
                return null;

            SetSelectable(false);

            Vector3 targetPosition = slotPoint.position;
            Quaternion targetRotation = slotPoint.rotation;

            if (duration <= 0f)
            {
                transform.SetPositionAndRotation(
                    targetPosition,
                    targetRotation);
                AttachToSlot(slotPoint);
                return null;
            }

            return DOTween.Sequence()
                .Join(transform
                    .DOMove(targetPosition, duration)
                    .SetEase(Ease.InOutSine))
                .Join(transform
                    .DORotateQuaternion(targetRotation, duration)
                    .SetEase(Ease.InOutSine))
                .OnComplete(() => AttachToSlot(slotPoint));
        }
        
        private void AttachToSlot(Transform slotPoint)
        {
            transform.SetParent(slotPoint);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        private void CacheDefaultHeadRotation()
        {
            if (shooterHead != null)
            {
                defaultHeadLocalRotation = shooterHead.localRotation;
            }
        }

        private void CacheRendererPositions()
        {
            if (meshRenderer == null)
            {
                rendererTransforms = Array.Empty<Transform>();
                defaultRendererLocalPositions = Array.Empty<Vector3>();
                return;
            }

            rendererTransforms = new Transform[meshRenderer.Length];
            defaultRendererLocalPositions = new Vector3[meshRenderer.Length];

            for (int index = 0; index < meshRenderer.Length; index++)
            {
                if (meshRenderer[index] == null)
                    continue;

                Transform rendererTransform = meshRenderer[index].transform;
                rendererTransforms[index] = rendererTransform;
                defaultRendererLocalPositions[index] =
                    rendererTransform.localPosition;
            }
        }

        private void OnDestroy()
        {
            headRotationTween?.Kill();
            shootFeedbackTween?.Kill();
        }
        
        public void SetSelectable(bool isSelectable)
        {
            IsSelectable = isSelectable;

            if (interactionCollider != null)
            {
                interactionCollider.enabled = isSelectable;
            }
        }
    }
}
