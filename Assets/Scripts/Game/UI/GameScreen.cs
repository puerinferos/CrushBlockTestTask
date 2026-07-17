using System;
using UnityEngine;

namespace Presentation.UI
{
    public abstract class GameScreen : MonoBehaviour
    {
        private Action primaryAction;

        public virtual void Show(Action onPrimaryAction)
        {
            primaryAction = onPrimaryAction;
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            primaryAction = null;
            gameObject.SetActive(false);
        }

        protected void InvokePrimaryAction()
        {
            primaryAction?.Invoke();
        }
    }
}
