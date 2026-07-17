using System;
using System.Reflection;
using UnityEngine;

namespace Presentation.Feedback
{
    public sealed class HapticsManager : MonoBehaviour
    {
        [SerializeField] private bool hapticsEnabled = true;
        [SerializeField] private float hapticCooldown = 0.05f;

        private Type hapticFeedbackType;
        private Type hapticTypesType;
        private MethodInfo generateWithCooldownMethod;
        private MethodInfo generateMethod;

        private void Awake()
        {
            CacheHapticsApi();
        }

        public void PlayLightImpact()
        {
            Play("LightImpact");
        }

        public void PlayMediumImpact()
        {
            Play("MediumImpact");
        }

        private void Play(string hapticTypeName)
        {
            if (!hapticsEnabled)
                return;

            if (hapticFeedbackType == null)
                CacheHapticsApi();

            if (hapticTypesType == null)
                return;

            object hapticType = Enum.Parse(
                hapticTypesType,
                hapticTypeName);

            if (generateWithCooldownMethod != null)
            {
                generateWithCooldownMethod.Invoke(
                    null,
                    new[] { hapticType, hapticCooldown });
                return;
            }

            generateMethod?.Invoke(
                null,
                new[] { hapticType });
        }

        private void CacheHapticsApi()
        {
            hapticFeedbackType = FindType(
                "Solo.MOST_IN_ONE.MOST_HapticFeedback");

            if (hapticFeedbackType == null)
                return;

            hapticTypesType = hapticFeedbackType.GetNestedType(
                "HapticTypes",
                BindingFlags.Public);

            if (hapticTypesType == null)
                return;

            generateWithCooldownMethod = hapticFeedbackType.GetMethod(
                "GenerateWithCooldown",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { hapticTypesType, typeof(float) },
                null);

            generateMethod = hapticFeedbackType.GetMethod(
                "Generate",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { hapticTypesType },
                null);
        }

        private static Type FindType(string typeName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(typeName);
                if (type != null)
                    return type;
            }

            return null;
        }
    }
}
