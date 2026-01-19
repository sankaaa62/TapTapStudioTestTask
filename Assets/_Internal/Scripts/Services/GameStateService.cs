using System;
using _Internal.Scripts.Core;
using UnityEngine;

namespace _Internal.Scripts.Services
{
    public class GameStateService : MonoBehaviour
    {
        public event Action<GameState> OnStateChanged;

        public GameState CurrentState { get; private set; } = GameState.WaitingToStart;

        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            if (CurrentState != GameState.WaitingToStart) return;

            CurrentState = GameState.Playing;
            OnStateChanged?.Invoke(CurrentState);
        }

        public void EndGame()
        {
            if (CurrentState != GameState.Playing) return;

            CurrentState = GameState.GameOver;
            OnStateChanged?.Invoke(CurrentState);
        }

        public void RestartGame()
        {
            CurrentState = GameState.WaitingToStart;
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}
