using UnityEngine;

namespace Presentation
{
    public interface IFadeDecalSpawner
    {
        public void Spawn(Vector3 position, Vector3 rotation, Transform parent);
    }
}