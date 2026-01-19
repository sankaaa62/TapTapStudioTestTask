using UnityEngine;

namespace _Internal.Scripts.Services
{
    public class BoundsProvider : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;

        public Bounds ScreenBounds { get; private set; }

        private void Awake()
        {
            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
            var topRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

            ScreenBounds = new Bounds();
            ScreenBounds.SetMinMax(bottomLeft, topRight);
        }
    }
}
