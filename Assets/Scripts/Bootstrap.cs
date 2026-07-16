using System.Collections.Generic;
using Gameplay;
using Gameplay.Combat;
using Gameplay.Shooters;
using Gameplay.Slots;
using Presentation.Board;
using Presentation.Shooters;
using Presentation.Slots;
using Presentation.UI;
using Runtime;
using SO;
using UnityEngine;
using UnityEngine.Serialization;

namespace Bootstrap
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Levels")]
        [SerializeField] private List<LevelDefinition> levels = new();
        
        [FormerlySerializedAs("level")]
        [SerializeField] private LevelDefinition fallbackLevel;

        [Tooltip("Zero-based index where random level selection starts after all configured levels are completed.")]
        [Min(0)]
        [SerializeField] private int randomLevelsStartIndex;

        [Header("Scene References")]
        [SerializeField] private BoardView boardView;
        [SerializeField] private ShooterQueueView shooterQueueView;
        [SerializeField] private ActiveSlotsView activeSlotsView;
        [SerializeField] private GameplayController gameplayController;
        [SerializeField] private GameUIManager uiManager;

        private LevelLoop levelLoop;

        public BoardState BoardState { get; private set; }
        public ShooterQueueState ShooterQueueState { get; private set; }
        public ActiveSlotsState ActiveSlotsState { get; private set; }
        public CombatService CombatService { get; private set; }

        private void Start()
        {
            levelLoop = new LevelLoop(
                GetConfiguredLevels(),
                randomLevelsStartIndex);

            gameplayController.Finished += HandleGameplayFinished;
            LoadCurrentLevel();
        }

        private void OnDestroy()
        {
            if (gameplayController != null)
            {
                gameplayController.Finished -= HandleGameplayFinished;
            }
        }

        private void LoadCurrentLevel()
        {
            uiManager?.HideAll();

            LevelDefinition level = levelLoop.CurrentLevel;

            BoardState = new BoardState(level);
            ShooterQueueState = new ShooterQueueState(level);

            ActiveSlotsState = new ActiveSlotsState(
                activeSlotsView.Count);

            var deploymentService =
                new ShooterDeploymentService(
                    ShooterQueueState,
                    ActiveSlotsState);

            CombatService = new CombatService(
                BoardState,
                ActiveSlotsState);

            boardView.Build(level);
            shooterQueueView.Build(ShooterQueueState);

            gameplayController.Initialize(
                BoardState,
                ShooterQueueState,
                deploymentService,
                CombatService,
                ActiveSlotsState,
                boardView,
                shooterQueueView,
                activeSlotsView);
        }

        private void HandleGameplayFinished(GameOutcome outcome)
        {
            switch (outcome)
            {
                case GameOutcome.Won:
                    uiManager?.ShowLevelComplete(LoadNextLevel);
                    break;

                case GameOutcome.Lost:
                    uiManager?.ShowRestartLevel(LoadCurrentLevel);
                    break;
            }
        }

        private void LoadNextLevel()
        {
            levelLoop.MoveNext();
            LoadCurrentLevel();
        }

        private IReadOnlyList<LevelDefinition> GetConfiguredLevels()
        {
            if (levels != null && levels.Count > 0)
                return levels;

            if (fallbackLevel != null)
                return new[] { fallbackLevel };

            return levels;
        }
    }
}
