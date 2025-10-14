using UnityEngine;

namespace FlappyBird
{
    /// <summary>
    /// Creates infinite scrolling background by looping segments.
    /// </summary>
    public class BackgroundLoop : MonoBehaviour
    {
        [Tooltip("Scroll speed of the background")]
        [SerializeField] private float scrollSpeed = 1f;

        private float tileSize;
        private Transform[] segments;

        private void Start()
        {
            // Cache all child segments
            segments = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++)
            {
                segments[i] = transform.GetChild(i);
            }

            // Calculate tile width and position segments
            tileSize = segments[0].GetComponent<SpriteRenderer>().bounds.size.x;
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i].position = new Vector3(tileSize * i, segments[i].position.y, 0);
            }
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            foreach (var segment in segments)
            {
                segment.Translate(Vector3.left * scrollSpeed * Time.deltaTime);
                ResetPosition(segment);
            }
        }

        /// <summary>
        /// Resets segment position when it scrolls off screen.
        /// </summary>
        private void ResetPosition(Transform segment)
        {
            if (segment.position.x < -tileSize)
            {
                segment.position = new Vector3(
                    segment.position.x + tileSize * segments.Length, 
                    segment.position.y, 
                    0);
            }
        }
    }
}