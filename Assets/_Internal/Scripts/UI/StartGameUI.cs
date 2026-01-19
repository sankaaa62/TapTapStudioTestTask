using _Internal.Scripts.Core;
using _Internal.Scripts.Services;
using UnityEngine;
using UnityEngine.UI;

namespace _Internal.Scripts.UI
{
    public class StartGameUI : MonoBehaviour
    {
        [SerializeField] private GameStateService gameStateService;
        [SerializeField] private Button startButton;
        [SerializeField] private GameObject panel;

        private void OnEnable()
        {
            startButton.onClick.AddListener(OnStartClicked);
            gameStateService.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            startButton.onClick.RemoveListener(OnStartClicked);
            gameStateService.OnStateChanged -= HandleStateChanged;
        }

        private void Start()
        {
            UpdateVisibility(gameStateService.CurrentState);
        }

        private void HandleStateChanged(GameState state)
        {
            UpdateVisibility(state);
        }

        private void UpdateVisibility(GameState state)
        {
            panel.SetActive(state == GameState.WaitingToStart);
        }

        private void OnStartClicked()
        {
            gameStateService.StartGame();
        }
    }
}
