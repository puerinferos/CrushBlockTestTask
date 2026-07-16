using System;
using UnityEngine;

namespace Presentation.UI
{
    public sealed class GameUIManager : MonoBehaviour
    {
        [SerializeField] private LevelCompleteScreen levelCompleteScreen;
        [SerializeField] private RestartLevelScreen restartLevelScreen;

        private GameScreen currentScreen;

        private void Awake()
        {
            HideAll();
        }

        public void ShowLevelComplete(Action onNextLevel)
        {
            Show(levelCompleteScreen, onNextLevel);
        }

        public void ShowRestartLevel(Action onRestartLevel)
        {
            Show(restartLevelScreen, onRestartLevel);
        }

        public void HideAll()
        {
            levelCompleteScreen?.Hide();
            restartLevelScreen?.Hide();
            currentScreen = null;
        }

        private void Show(GameScreen screen, Action onPrimaryAction)
        {
            currentScreen?.Hide();
            currentScreen = screen;
            currentScreen?.Show(onPrimaryAction);
        }
    }
}
