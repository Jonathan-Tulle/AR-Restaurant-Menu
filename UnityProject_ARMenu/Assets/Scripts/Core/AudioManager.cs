using UnityEngine;

namespace ARMenu.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Source")]
        [SerializeField] private AudioSource sfxSource;

        [Header("Audio Clips (Legal & Orisinal Tim)")]
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField] private AudioClip markerDetectedClip;
        [SerializeField] private AudioClip itemAddedClip;
        [SerializeField] private AudioClip resetViewClip;
        [SerializeField] private AudioClip orderSuccessClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
        }

        public void PlayButtonClick()
        {
            PlayClip(buttonClickClip, 0.7f);
        }

        public void PlayMarkerDetectedSound()
        {
            PlayClip(markerDetectedClip, 0.8f);
        }

        public void PlayItemAddedSound()
        {
            PlayClip(itemAddedClip, 0.85f);
        }

        public void PlayResetSound()
        {
            PlayClip(resetViewClip, 0.6f);
        }

        public void PlayOrderSuccessSound()
        {
            PlayClip(orderSuccessClip, 0.9f);
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
            else
            {
                // Fallback procedural beep jika audio clip belum di-assign di inspector
                #if UNITY_EDITOR
                // Debug log silent fallback
                #endif
            }
        }
    }
}
