using UnityEngine;

namespace _Internal.Scripts.Gameplay
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public bool IsPlaying { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            IsPlaying = true;
            Time.timeScale = 1f;
        }

        public void GameOver()
        {
            if (!IsPlaying) return;

            IsPlaying = false;
            Time.timeScale = 0f;
            Debug.Log("Game Over!");
        }

        public void RestartGame()
        {
            StartGame();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
