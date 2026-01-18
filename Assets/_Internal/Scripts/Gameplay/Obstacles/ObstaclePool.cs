using System;
using UnityEngine;
using UnityEngine.Pool;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    public class ObstaclePool : IDisposable
    {
        private readonly ObjectPool<Obstacle> _pool;
        private readonly Obstacle _prefab;
        private readonly Transform _container;

        public ObstaclePool(Obstacle prefab, int defaultCapacity = 20)
        {
            _prefab = prefab;
            _container = new GameObject(typeof(ObstaclePool).ToString()).transform;

            _pool = new ObjectPool<Obstacle>(
                createFunc: CreateObstacle,
                actionOnGet: OnGet,
                actionOnRelease: OnRelease,
                actionOnDestroy: OnDestroyObstacle,
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: defaultCapacity * 2
            );
        }

        public Obstacle Get()
        {
            return _pool.Get();
        }

        public void Release(Obstacle obstacle)
        {
            _pool.Release(obstacle);
        }

        private Obstacle CreateObstacle()
        {
            var obstacle = UnityEngine.Object.Instantiate(_prefab, _container);
            obstacle.Initialize(this);
            return obstacle;
        }

        private void OnGet(Obstacle obstacle)
        {
            obstacle.gameObject.SetActive(true);
        }

        private void OnRelease(Obstacle obstacle)
        {
            obstacle.gameObject.SetActive(false);
        }

        private void OnDestroyObstacle(Obstacle obstacle)
        {
            UnityEngine.Object.Destroy(obstacle.gameObject);
        }

        public void Dispose()
        {
            _pool?.Dispose();
            if (_container == null) return;
            
            UnityEngine.Object.Destroy(_container.gameObject);
        }
    }
}
