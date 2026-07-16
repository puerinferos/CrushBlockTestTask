using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Gameplay.Combat;
using Gameplay.Shooters;
using Gameplay.Slots;
using Gameplay.State;
using Presentation.Board;
using Presentation.Combat;
using Presentation.Shooters;
using Presentation.Slots;
using Runtime;
using UnityEngine;

namespace Gameplay
{
    public sealed class GameplayController : MonoBehaviour
    {
        [SerializeField] private float deploymentDuration = 0.35f;
        [Header("Combat")]
        [SerializeField] private ProjectileView projectilePrefab;
        [SerializeField] private Transform projectileRoot;
        [SerializeField] private float shotInterval = 0.25f;
        [SerializeField] private float projectileDuration = 0.3f;
        [SerializeField] private float columnCollapseDuration = 0.25f;

        private BoardState board;
        private BoardView boardView;

        private readonly HashSet<ShooterState>
            completedShooterViews = new();

        private Coroutine combatLoop;

        private ShooterQueueState shooterQueue;
        private ShooterDeploymentService deployment;
        private CombatService combat;
        private OutcomeEvaluator outcomeEvaluator;

        private ShooterQueueView shooterQueueView;
        private ActiveSlotsView activeSlotsView;
        private bool isFinished;

        public event Action<GameOutcome> Finished;

        public void Initialize(
            BoardState board,
            ShooterQueueState shooterQueue,
            ShooterDeploymentService deployment,
            CombatService combat,
            ActiveSlotsState activeSlots,
            BoardView boardView,
            ShooterQueueView shooterQueueView,
            ActiveSlotsView activeSlotsView)
        {
            CleanupCurrentSession();
            
            this.board = board ??
                         throw new ArgumentNullException(nameof(board));

            this.shooterQueue = shooterQueue ??
                                throw new ArgumentNullException(nameof(shooterQueue));

            this.deployment = deployment ??
                              throw new ArgumentNullException(nameof(deployment));

            this.combat = combat ??
                          throw new ArgumentNullException(nameof(combat));
            
            activeSlots = activeSlots ??
                          throw new ArgumentNullException(
                              nameof(activeSlots));

            this.boardView = boardView ??
                             throw new ArgumentNullException(nameof(boardView));

            this.shooterQueueView = shooterQueueView ??
                                    throw new ArgumentNullException(
                                        nameof(shooterQueueView));

            this.activeSlotsView = activeSlotsView ??
                                   throw new ArgumentNullException(
                                       nameof(activeSlotsView));
            
            outcomeEvaluator = new OutcomeEvaluator(
                board,
                shooterQueue,
                activeSlots,
                combat);
            
            completedShooterViews.Clear();
            isFinished = false;
            ClearProjectiles();

            shooterQueueView.ShooterClicked +=
                HandleShooterClicked;

            combatLoop = StartCoroutine(CombatLoop());
        }
        
        private IEnumerator CombatLoop()
        {
            var delay = new WaitForSeconds(shotInterval);

            while (true)
            {
                IReadOnlyList<AttackState> attacks =
                    combat.CreateAttackPass();

                foreach (AttackState attack in attacks)
                {
                    StartCoroutine(PlayAttack(attack));
                }
                
                EvaluateOutcome();

                yield return delay;
            }
        }
        
        private IEnumerator PlayAttack(AttackState attack)
        {
            ShooterView shooterView =
                shooterQueueView.GetView(attack.Shooter);
            
            shooterView.RefreshCharges();

            BlockView targetView =
                boardView.GetBlockView(
                    attack.Target.Address);

            Vector3 startPosition =
                shooterView.ProjectileOrigin;

            Vector3 targetPosition =
                targetView.AimPosition;

            shooterView.AimAt(targetPosition);
            shooterView.PlayShootFeedback();

            ProjectileView projectile = Instantiate(
                projectilePrefab,
                projectileRoot);

            Tween flight = projectile.Fly(
                startPosition,
                targetPosition,
                projectileDuration);

            bool shouldCompleteShooterView =
                attack.Shooter.Status == ShooterStatus.Completed &&
                completedShooterViews.Add(attack.Shooter);

            if (flight != null)
            {
                yield return flight.WaitForCompletion();
            }
            
            shooterView.ResetAim();
            
            Tween hitFeedback = targetView.PlayHitFeedback(
                targetPosition - startPosition);

            if (hitFeedback != null)
            {
                yield return hitFeedback.WaitForCompletion();
            }

            if (shouldCompleteShooterView)
            {
                shooterView.Complete();
            }

            bool requiresCollapse =
                combat.ResolveAttack(attack);

            boardView.DestroyBlock(
                attack.Target.Address);

            Destroy(projectile.gameObject);

            if (requiresCollapse)
            {
                int columnIndex =
                    attack.Target.Address.ColumnIndex;

                Tween collapse = boardView.CollapseColumn(
                    columnIndex,
                    columnCollapseDuration);

                if (collapse != null)
                {
                    yield return collapse.WaitForCompletion();
                }

                board.CompleteColumnCollapse(columnIndex);
            }

            if (board.IsCleared)
            {
                Debug.Log("Level completed.");
            }
            
            EvaluateOutcome();
        }

        private void OnDestroy()
        {
            CleanupCurrentSession();
        }

        private void HandleShooterClicked(ShooterView shooterView)
        {
            if (isFinished)
                return;
            
            ShooterState shooter = shooterView.State;

            if (!deployment.TryDeploy(
                    shooter,
                    out ActiveSlotState assignedSlot))
            {
                return;
            }

            shooterQueueView.RefreshColumn(
                shooter.Address.ColumnIndex);

            StartCoroutine(MoveShooterToSlot(
                shooterView,
                assignedSlot));
        }

        private IEnumerator MoveShooterToSlot(
            ShooterView shooterView,
            ActiveSlotState slot)
        {
            Transform slotPoint =
                activeSlotsView.GetSlotPoint(slot.Index);

            Tween deploymentTween = shooterView.MoveToSlot(
                slotPoint,
                deploymentDuration);

            if (deploymentTween != null)
            {
                yield return deploymentTween.WaitForCompletion();
            }

            combat.MarkShooterArrived(slot);

            Debug.Log(
                $"Shooter {shooterView.State.Color} " +
                $"activated in slot {slot.Index}.");
            
            EvaluateOutcome();
        }

        private void EvaluateOutcome()
        {
            if (isFinished || outcomeEvaluator == null)
                return;

            GameOutcome outcome = outcomeEvaluator.Evaluate();
            if (outcome == GameOutcome.Playing)
                return;

            isFinished = true;

            if (combatLoop != null)
            {
                StopCoroutine(combatLoop);
                combatLoop = null;
            }

            Finished?.Invoke(outcome);
        }

        private void CleanupCurrentSession()
        {
            if (shooterQueueView != null)
            {
                shooterQueueView.ShooterClicked -=
                    HandleShooterClicked;
            }

            if (combatLoop != null)
            {
                StopCoroutine(combatLoop);
                combatLoop = null;
            }
        }

        private void ClearProjectiles()
        {
            if (projectileRoot == null)
                return;

            for (int index = projectileRoot.childCount - 1;
                 index >= 0;
                 index--)
            {
                Destroy(projectileRoot.GetChild(index).gameObject);
            }
        }
    }
}
