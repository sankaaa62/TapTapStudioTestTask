using UnityEngine;

namespace _Internal.Scripts.Services
{
    public class InputProvider : MonoBehaviour
    {
        public Vector2 Movement => new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
    }
}
