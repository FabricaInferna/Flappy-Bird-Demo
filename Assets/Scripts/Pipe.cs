using System;
using UnityEngine;

namespace FlappyBird
{
    /// <summary>
    /// Controls individual pipe movement, scoring, and recycling.
    /// </summary>
    public class Pipe : MonoBehaviour
    {
        public event Action<Pipe> OnRecycle;
        
        private Transform topPipe;
        private Transform bottomPipe;
        private SpriteRenderer topPipeRenderer;
        private Vector3 topPipeInitialLocalPos;
        private Vector3 bottomPipeInitialLocalPos;
        private bool scored;

        private void Awake()
        {
            topPipe = transform.Find("Top");
            bottomPipe = transform.Find("Bottom");
            
            // Cache SpriteRenderer to avoid GetComponent every frame
            topPipeRenderer = topPipe.GetComponent<SpriteRenderer>();
            
            // Store initial local positions for reset
            topPipeInitialLocalPos = topPipe.localPosition;
            bottomPipeInitialLocalPos = bottomPipe.localPosition;
        }

        private void Update()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            transform.Translate(Vector3.left * GameConst.PipeScrollSpeed * Time.deltaTime);
            TryScore();
            TryRecycle();
        }

        /// <summary>
        /// Sets the vertical gap between top and bottom pipes.
        /// </summary>
        public void SetVerticalGap(float gap)
        {
            // Reset to initial position then apply gap
            topPipe.localPosition = topPipeInitialLocalPos + Vector3.up * gap / 2;
            bottomPipe.localPosition = bottomPipeInitialLocalPos + Vector3.down * gap / 2;
        }
        
        /// <summary>
        /// Resets pipe to initial state for object pooling.
        /// </summary>
        public void ResetPipe()
        {
            topPipe.localPosition = topPipeInitialLocalPos;
            bottomPipe.localPosition = bottomPipeInitialLocalPos;
            scored = false;
        }

        /// <summary>
        /// Checks if bird has passed pipe and awards score.
        /// </summary>
        private void TryScore()
        {
            if (scored) return;

            var bird = GameManager.Instance.BirdTransform;
            if (bird == null) return;

            // Use cached renderer to avoid GetComponent every frame
            if (topPipeRenderer != null && 
                transform.position.x + topPipeRenderer.bounds.extents.x < bird.position.x)
            {
                scored = true;
                AudioManager.Instance?.PlayPoint();
                GameManager.Instance.AddScore(1);
            }
        }

        /// <summary>
        /// Recycles pipe when it moves off screen.
        /// </summary>
        private void TryRecycle()
        {
            if (transform.position.x < -10f)
            {
                scored = false;
                OnRecycle?.Invoke(this);
            }
        }
    }
}