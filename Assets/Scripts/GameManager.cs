using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlappyBird
{
    public enum GameState
    {
        Menu,
        Playing,
        Falling,    // Bird is falling after collision
        GameOver
    }

    /// <summary>
    /// Manages game state, score, and scene transitions.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameState CurrentState => currentState;
        public int Score { get; private set; }
        public Transform BirdTransform => bird != null ? bird.transform : null;

        [SerializeField] private UIController ui;
        [SerializeField] private Bird bird;

        private GameState currentState;

        private void Awake()
        {
            Instance = this;
            SetState(GameState.Menu);
        }

        private void Update()
        {
            // Start game from menu on input
            if (currentState == GameState.Menu && 
                (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || 
                 Input.GetKeyDown(KeyCode.UpArrow) || Input.GetMouseButtonDown(0)))
            {
                AudioManager.Instance?.PlaySwoosh();
                SetState(GameState.Playing);
            }
        }

        public void StartGame() => SetState(GameState.Playing);

        /// <summary>
        /// Called when bird hits a pipe obstacle.
        /// </summary>
        public void OnBirdHit() => SetState(GameState.Falling);

        /// <summary>
        /// Called when bird hits the ground after falling.
        /// </summary>
        public void OnBirdHitGround()
        {
            SetState(GameState.GameOver);
            Invoke(nameof(Restart), 2f);
        }

        private void SetState(GameState next)
        {
            if (next == currentState) return;
            
            currentState = next;
            switch (currentState)
            {
                case GameState.Menu:
                    Time.timeScale = 0f;
                    ResetScore();
                    ui.ShowMenu();
                    break;
                    
                case GameState.Playing:
                    Time.timeScale = 1f;
                    ResetScore();
                    ui.ShowGameUI();
                    break;
                    
                case GameState.Falling:
                    // Keep time running for fall animation, wait for ground collision
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.GameOver:
                    ui.ShowGameOverUI();
                    break;
            }
        }

        private void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        public void AddScore(int score)
        {
            Score += score;
            ui.UpdateScore(Score);
        }

        private void ResetScore()
        {
            Score = 0;
            ui.UpdateScore(Score);
        }
    }
}