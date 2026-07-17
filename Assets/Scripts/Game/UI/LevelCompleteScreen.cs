using UnityEngine;
using UnityEngine;
using UnityEngine.UI;

namespace Presentation.UI
{
    public sealed class LevelCompleteScreen : GameScreen
    {
        [SerializeField] private Button nextButton;

        private void OnEnable()
        {
            if (nextButton != null)
                nextButton.onClick.AddListener(InvokePrimaryAction);
        }

        private void OnDisable()
        {
            if (nextButton != null)
                nextButton.onClick.RemoveListener(InvokePrimaryAction);
        }
    }
}
