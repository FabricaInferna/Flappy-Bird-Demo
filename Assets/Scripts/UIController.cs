using UnityEngine;

namespace FlappyBird
{
    /// <summary>
    /// Manages UI panel visibility and score display.
    /// </summary>
    public class UIController : MonoBehaviour
    {
        [SerializeField] private GameObject menuUI;
        [SerializeField] private GameObject gameUI;
        [SerializeField] private GameObject gameOverUI;
        [SerializeField] private ScoreDisplay scoreDisplay;

        private void Awake()
        {
            ShowMenuUI();
        }

        private void ShowMenuUI()
        {
            menuUI.SetActive(true);
            gameUI.SetActive(false);
            gameOverUI.SetActive(false);
        }

        public void ShowMenu() => ShowGameUI();

        public void ShowGameUI()
        {
            menuUI.SetActive(false);
            gameUI.SetActive(true);
            gameOverUI.SetActive(false);
        }

        public void ShowGameOverUI()
        {
            menuUI.SetActive(false);
            gameUI.SetActive(false);
            gameOverUI.SetActive(true);
        }

        public void UpdateScore(int score) => scoreDisplay.SetScore(score);
    }
}