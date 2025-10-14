using UnityEngine;

namespace FlappyBird
{
    /// <summary>
    /// Controls the bird's movement, input handling, and collision detection.
    /// </summary>
    public class Bird : MonoBehaviour
    {
        [SerializeField] private float flapStrength = 10f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float tilt = 5f;
        [SerializeField] private float maxHeight = 4.8f;

        private Vector3 direction;
        private bool hasCollided = false;

        private void OnEnable()
        {
            direction = Vector3.zero;
            hasCollided = false;
        }

        private void Update()
        {
            HandleInput();
            HandleGravity();
            HandleRotation();
        }

        /// <summary>
        /// Handles player input for flapping.
        /// </summary>
        private void HandleInput()
        {
            if (GameManager.Instance.CurrentState != GameState.Playing) return;
            
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || 
                Input.GetKeyDown(KeyCode.UpArrow) || Input.GetMouseButtonDown(0))
            {
                direction = Vector3.up * flapStrength;
                AudioManager.Instance?.PlayWing();
            }
        }

        /// <summary>
        /// Applies gravity and updates bird position. Clamps bird to max height.
        /// </summary>
        private void HandleGravity()
        {
            var state = GameManager.Instance.CurrentState;
            if (state != GameState.Playing && state != GameState.Falling) return;

            // Apply stronger gravity when falling after collision
            var gravityValue = state == GameState.Falling ? gravity * 3f : gravity;
            direction.y += gravityValue * Time.deltaTime;
            transform.position += direction * Time.deltaTime;
            
            // Prevent bird from flying above screen
            if (transform.position.y > maxHeight)
            {
                var position = transform.position;
                position.y = maxHeight;
                transform.position = position;
                
                // Reset upward velocity to prevent sticking at ceiling
                if (direction.y > 0)
                    direction.y = 0;
            }
        }

        /// <summary>
        /// Rotates the bird based on vertical velocity.
        /// </summary>
        private void HandleRotation()
        {
            var state = GameManager.Instance.CurrentState;
            if (state != GameState.Playing && state != GameState.Falling) return;
            
            var rotation = transform.eulerAngles;
            rotation.z = direction.y * tilt;
            transform.eulerAngles = rotation;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Obstacle") && !hasCollided)
            {
                hasCollided = true;
                AudioManager.Instance?.PlayHit();
                AudioManager.Instance?.PlayDie();
                GameManager.Instance.OnBirdHit();
            }
            else if (other.CompareTag("Ground"))
            {
                GameManager.Instance.OnBirdHitGround();
            }
        }
    }
}