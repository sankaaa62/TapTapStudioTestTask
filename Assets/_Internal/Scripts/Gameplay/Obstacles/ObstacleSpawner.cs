using _Internal.Scripts.Configs;
using _Internal.Scripts.Core;
using _Internal.Scripts.Services;
using UnityEngine;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Obstacle obstaclePrefab;
        [SerializeField] private GameStateService gameStateService;
        [SerializeField] private BoundsProvider boundsProvider;
        [SerializeField] private ObstacleConfig config;

        private ObstaclePool _pool;
        private float _timer;
        private float _spawnY;
        private float _despawnY;
        private float _minSpawnX;
        private float _maxSpawnX;

        private void Start()
        {
            _pool = new ObstaclePool(obstaclePrefab, config.poolSize);
            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var bounds = boundsProvider.ScreenBounds;

            _spawnY = bounds.max.y + config.spawnOffsetY;
            _despawnY = bounds.min.y - config.despawnOffsetY;
            _minSpawnX = bounds.min.x + config.spawnMarginX;
            _maxSpawnX = bounds.max.x - config.spawnMarginX;
        }

        private void Update()
        {
            if (gameStateService.CurrentState != GameState.Playing) return;

            _timer += Time.deltaTime;

            if (_timer < config.spawnInterval) return;

            SpawnObstacle();
            _timer = 0f;
        }

        private void SpawnObstacle()
        {
            var obstacle = _pool.Get();

            var spawnX = Random.Range(_minSpawnX, _maxSpawnX);
            var position = new Vector2(spawnX, _spawnY);
            var speed = Random.Range(config.minSpeed, config.maxSpeed);

            obstacle.Activate(position, speed, _despawnY);
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
        }
    }
}
