using UnityEngine;

namespace Presentation
{
    [RequireComponent(typeof(Camera))]
    public class CameraRaycast : MonoBehaviour, IRaycaster
    {
        [SerializeField] private Camera _camera;

        private void Awake()
        {
            _camera ??= GetComponent<Camera>();
        }

        public Ray GetRay()
        {
             return _camera.ScreenPointToRay(Input.mousePosition);
        }
    }
}