using UnityEngine;
using UnityEngine;
using UnityEngine.UI;

namespace Presentation.UI
{
    public sealed class RestartLevelScreen : GameScreen
    {
        [SerializeField] private Button restartButton;

        private void OnEnable()
        {
            if (restartButton != null)
                restartButton.onClick.AddListener(InvokePrimaryAction);
        }

        private void OnDisable()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveListener(InvokePrimaryAction);
        }
    }
}
