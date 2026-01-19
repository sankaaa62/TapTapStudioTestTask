using UnityEngine;

namespace _Internal.Scripts.Services
{
    public class BoundsProvider : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;

        public Bounds ScreenBounds { get; private set; }

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var height = mainCamera.orthographicSize * 2f;
            var width = height * mainCamera.aspect;

            var center = new Vector3(mainCamera.transform.position.x, mainCamera.transform.position.y, 0f);
            var size = new Vector3(width, height, 0f);

            ScreenBounds = new Bounds(center, size);
        }
    }
}
