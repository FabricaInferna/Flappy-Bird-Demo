using UnityEngine;
using UnityEngine.UI;

namespace FlappyBird
{
    /// <summary>
    /// Displays score using sprite-based digit images.
    /// </summary>
    public class ScoreDisplay : MonoBehaviour
    {
        [SerializeField] private Sprite[] digits;    // Array of 10 digit sprites (0-9)
        [SerializeField] private Image[] slots;      // Image slots for displaying digits

        private string lastScore = "";

        /// <summary>
        /// Updates the score display with new value.
        /// </summary>
        public void SetScore(int score)
        {
            var text = score.ToString();
            if (text == lastScore) return;
            lastScore = text;

            // Update each digit slot
            for (int i = 0; i < slots.Length; i++)
            {
                if (i < text.Length)
                {
                    slots[i].enabled = true;
                    slots[i].sprite = digits[text[i] - '0'];
                }
                else
                {
                    slots[i].enabled = false;
                }
            }
        }
    }
}