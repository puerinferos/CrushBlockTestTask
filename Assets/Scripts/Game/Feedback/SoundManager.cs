using UnityEngine;

namespace Presentation.Feedback
{
    public sealed class SoundManager : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] [Range(0f, 1f)] private float volume = 1f;

        private void Awake()
        {
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
        }

        public void PlayShoot()
        {
            Play(shootClip);
        }

        private void Play(AudioClip clip)
        {
            if (audioSource == null || clip == null)
                return;

            audioSource.PlayOneShot(clip, volume);
        }
    }
}
