using _Internal.Scripts.Services;
using TMPro;
using UnityEngine;

namespace _Internal.Scripts.UI
{
    public class ScoreViewer : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;

        private ScoreService _scoreService;

        public void Initialize(ScoreService scoreService)
        {
            _scoreService = scoreService;
            _scoreService.OnScoreChanged += UpdateScore;
            UpdateScore(_scoreService.Score);
        }

        private void OnDestroy()
        {
            if (_scoreService != null)
            {
                _scoreService.OnScoreChanged -= UpdateScore;
            }
        }

        private void UpdateScore(int score)
        {
            scoreText.text = score.ToString();
        }
    }
}
