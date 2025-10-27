using UnityEngine;
using UnityEngine.Pool;

namespace Presentation
{
    public class FadeDecalSpawner : MonoBehaviour, IFadeDecalSpawner
    {
        [SerializeField] private FadeDecal _prefab;

        private ObjectPool<FadeDecal> _pool;
            
        private void Awake()
        {
            _pool = new ObjectPool<FadeDecal>(
                createFunc: Create,
                actionOnGet: OnGet,
                actionOnRelease: OnRelease);
        }

        public void Spawn(Vector3 position, Vector3 rotation, Transform parent)
        {
            FadeDecal decal = _pool.Get();
            decal.transform.position = position;
            decal.transform.forward = rotation;
            decal.transform.SetParent(parent);
            decal.Fade();
        }
        
        private void OnRelease(FadeDecal decal)
        {
            decal.FadeCompleted -= _pool.Release;
            decal.gameObject.SetActive(false);
            decal.transform.SetParent(null);
        }

        private void OnGet(FadeDecal decal)
        {
            decal.gameObject.SetActive(true);
            decal.FadeCompleted += _pool.Release;
        }

        private FadeDecal Create()
        {
            return Instantiate(_prefab);
        }
    }
}