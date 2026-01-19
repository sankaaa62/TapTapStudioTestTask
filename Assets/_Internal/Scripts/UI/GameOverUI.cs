using _Internal.Scripts.Core;
using _Internal.Scripts.Services;
using UnityEngine;
using UnityEngine.UI;

namespace _Internal.Scripts.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameStateService gameStateService;
        [SerializeField] private ScoreService scoreService;
        [SerializeField] private Button restartButton;
        [SerializeField] private ScoreViewer scoreViewer;
        [SerializeField] private GameObject panel;

        private void OnEnable()
        {
            restartButton.onClick.AddListener(OnRestartClicked);
            gameStateService.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(OnRestartClicked);
            gameStateService.OnStateChanged -= HandleStateChanged;
        }

        private void Start()
        {
            scoreViewer.Initialize(scoreService);
            UpdateVisibility(gameStateService.CurrentState);
        }

        private void HandleStateChanged(GameState state)
        {
            UpdateVisibility(state);
        }

        private void UpdateVisibility(GameState state)
        {
            panel.SetActive(state == GameState.GameOver);
        }

        private void OnRestartClicked()
        {
            gameStateService.RestartGame();
            gameStateService.StartGame();
        }
    }
}
