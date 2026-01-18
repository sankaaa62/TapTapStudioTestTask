using UnityEngine;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Obstacle obstaclePrefab;
        [SerializeField] private float spawnInterval = 1f;
        [SerializeField] private float minSpeed = 3f;
        [SerializeField] private float maxSpeed = 6f;
        [SerializeField] private float spawnOffsetY = 1f;
        [SerializeField] private float despawnOffsetY = 1f;
        [SerializeField] private float spawnMarginX = 0.5f;
        [SerializeField] private int poolSize = 20;

        private ObstaclePool _pool;
        private float _timer;
        private float _spawnY;
        private float _despawnY;
        private float _minSpawnX;
        private float _maxSpawnX;

        private void Start()
        {
            _pool = new ObstaclePool(obstaclePrefab, poolSize);
            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
            var topRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

            _spawnY = topRight.y + spawnOffsetY;
            _despawnY = bottomLeft.y - despawnOffsetY;
            _minSpawnX = bottomLeft.x + spawnMarginX;
            _maxSpawnX = topRight.x - spawnMarginX;
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (!(_timer >= spawnInterval)) return;
            
            SpawnObstacle();
            _timer = 0f;
        }

        private void SpawnObstacle()
        {
            var obstacle = _pool.Get();

            var spawnX = Random.Range(_minSpawnX, _maxSpawnX);
            var position = new Vector2(spawnX, _spawnY);
            var speed = Random.Range(minSpeed, maxSpeed);

            obstacle.Activate(position, speed, _despawnY);
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
        }
    }
}
