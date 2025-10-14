using UnityEngine;

namespace FlappyBird
{
    /// <summary>
    /// Manages all game audio playback.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Clips")]
        [SerializeField] private AudioClip wingSound;
        [SerializeField] private AudioClip pointSound;
        [SerializeField] private AudioClip hitSound;
        [SerializeField] private AudioClip dieSound;
        [SerializeField] private AudioClip swooshSound;

        private AudioSource audioSource;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                if (!gameObject.TryGetComponent(out audioSource))
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                }
                
                // Configure AudioSource for sound effects
                audioSource.playOnAwake = false;
                audioSource.loop = false;
                audioSource.volume = 1f;
                audioSource.spatialBlend = 0f; // 2D sound
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Plays wing flap sound when bird jumps.
        /// </summary>
        public void PlayWing()
        {
            if (wingSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(wingSound, 1f);
                Debug.Log($"Playing wing sound - Volume: {audioSource.volume}, IsPlaying: {audioSource.isPlaying}");
            }
            else
            {
                Debug.LogWarning($"Cannot play wing sound - Clip: {wingSound != null}, AudioSource: {audioSource != null}");
            }
        }

        /// <summary>
        /// Plays point sound when scoring.
        /// </summary>
        public void PlayPoint()
        {
            if (pointSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(pointSound);
                Debug.Log("Playing point sound");
            }
        }

        /// <summary>
        /// Plays hit sound when bird collides with obstacle.
        /// </summary>
        public void PlayHit()
        {
            if (hitSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(hitSound);
                Debug.Log("Playing hit sound");
            }
        }

        /// <summary>
        /// Plays die sound when bird hits ground.
        /// </summary>
        public void PlayDie()
        {
            if (dieSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(dieSound);
                Debug.Log("Playing die sound");
            }
        }

        /// <summary>
        /// Plays swoosh sound for UI transitions.
        /// </summary>
        public void PlaySwoosh()
        {
            if (swooshSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(swooshSound);
                Debug.Log("Playing swoosh sound");
            }
        }
    }
}