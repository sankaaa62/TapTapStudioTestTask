using _Internal.Scripts.Core;
using _Internal.Scripts.Services;
using UnityEngine;

namespace _Internal.Scripts.UI
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private GameStateService gameStateService;
        [SerializeField] private ScoreService scoreService;
        [SerializeField] private ScoreViewer scoreViewer;
        [SerializeField] private GameObject panel;

        private void OnEnable()
        {
            gameStateService.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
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
            panel.SetActive(state == GameState.Playing);
        }
    }
}
