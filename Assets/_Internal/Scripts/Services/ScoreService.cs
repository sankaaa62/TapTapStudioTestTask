using System;
using _Internal.Scripts.Configs;
using _Internal.Scripts.Core;
using UnityEngine;

namespace _Internal.Scripts.Services
{
    public class ScoreService : MonoBehaviour
    {
        [SerializeField] private GameStateService gameStateService;
        [SerializeField] private GameConfig gameConfig;

        public event Action<int> OnScoreChanged;

        public int Score { get; private set; }

        private float _accumulatedTime;

        private void Update()
        {
            if (gameStateService.CurrentState != GameState.Playing) return;

            _accumulatedTime += Time.deltaTime;

            if (_accumulatedTime < gameConfig.scoreInterval) return;

            Score += gameConfig.scorePerInterval;
            _accumulatedTime -= gameConfig.scoreInterval;
            OnScoreChanged?.Invoke(Score);
        }

        public void ResetScore()
        {
            Score = 0;
            _accumulatedTime = 0f;
            OnScoreChanged?.Invoke(Score);
        }
    }
}
