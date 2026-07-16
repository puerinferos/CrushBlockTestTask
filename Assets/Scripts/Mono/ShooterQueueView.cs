using System;
using System.Collections.Generic;
using DG.Tweening;
using Gameplay.Shooters;
using Runtime;
using UnityEngine;

namespace Presentation.Shooters
{
    public sealed class ShooterQueueView : MonoBehaviour
    {
        [SerializeField]
        private ShooterView shooterPrefab;

        [SerializeField]
        private ColorPaletteDefinition palette;

        [Header("Layout")]
        [SerializeField]
        private float columnSpacing = 1.2f;

        [SerializeField]
        private float positionSpacing = 0.8f;

        [SerializeField]
        private float refreshMoveDuration = 0.2f;

        private readonly Dictionary<ShooterState, ShooterView>
            shooterViews = new();

        private readonly Dictionary<ShooterState, Tween>
            movementTweens = new();

        private ShooterQueueState queueState;

        public event Action<ShooterView> ShooterClicked;

        public void Build(ShooterQueueState state)
        {
            Clear();

            queueState = state;

            int columnCount = state.Columns.Count;
            float horizontalCenter = (columnCount - 1) * 0.5f;

            for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
            {
                ShooterQueueColumnState column =
                    state.Columns[columnIndex];

                for (int positionIndex = 0;
                     positionIndex < column.AllShooters.Count;
                     positionIndex++)
                {
                    ShooterState shooter =
                        column.AllShooters[positionIndex];

                    ShooterView view = Instantiate(
                        shooterPrefab,
                        transform);

                    view.name =
                        $"Shooter_C{columnIndex}" +
                        $"_P{positionIndex}_{shooter.Color}";

                    float x =
                        (columnIndex - horizontalCenter) *
                        columnSpacing;

                    float z =
                        positionIndex * positionSpacing;

                    view.transform.localPosition =
                        new Vector3(x, 0f, z);

                    view.Initialize(
                        shooter,
                        palette.GetMaterial(shooter.Color));

                    view.Clicked += HandleShooterClicked;
                    shooterViews.Add(shooter, view);
                }

                RefreshColumn(columnIndex);
            }
        }

        public ShooterView GetView(ShooterState shooter)
        {
            return shooterViews[shooter];
        }

        public void RefreshColumn(int columnIndex)
        {
            ShooterQueueColumnState column =
                queueState.Columns[columnIndex];

            ShooterState available =
                column.PeekAvailable();

            int queuePositionIndex = 0;
            foreach (ShooterState shooter in column.QueuedShooters)
            {
                ShooterView view = shooterViews[shooter];

                MoveQueuedShooterToPosition(
                    view,
                    columnIndex,
                    queuePositionIndex);

                queuePositionIndex++;
            }

            foreach (ShooterState shooter
                     in column.AllShooters)
            {
                ShooterView view = shooterViews[shooter];

                bool isSelectable =
                    ReferenceEquals(shooter, available) &&
                    shooter.Status == ShooterStatus.Queued;

                view.SetSelectable(isSelectable);
            }
        }

        private void MoveQueuedShooterToPosition(
            ShooterView view,
            int columnIndex,
            int queuePositionIndex)
        {
            if (view == null)
                return;

            float horizontalCenter =
                (queueState.Columns.Count - 1) * 0.5f;

            Vector3 targetPosition = new Vector3(
                (columnIndex - horizontalCenter) * columnSpacing,
                0f,
                queuePositionIndex * positionSpacing);

            if (movementTweens.Remove(view.State, out Tween tween))
            {
                tween.Kill();
            }

            if (refreshMoveDuration <= 0f)
            {
                view.transform.localPosition = targetPosition;
                return;
            }

            movementTweens[view.State] = view.transform
                .DOLocalMove(targetPosition, refreshMoveDuration)
                .SetEase(Ease.InOutSine)
                .OnComplete(() => movementTweens.Remove(view.State));
        }

        private void HandleShooterClicked(ShooterView view)
        {
            ShooterClicked?.Invoke(view);
        }

        private void Clear()
        {
            foreach (ShooterView view in shooterViews.Values)
            {
                if (view != null)
                    view.Clicked -= HandleShooterClicked;
            }

            foreach (Tween tween in movementTweens.Values)
            {
                tween?.Kill();
            }

            movementTweens.Clear();
            shooterViews.Clear();

            for (int index = transform.childCount - 1;
                 index >= 0;
                 index--)
            {
                Destroy(transform.GetChild(index).gameObject);
            }
        }
    }
}
