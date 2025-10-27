using Presentation;
using UnityEngine;

namespace Application
{
    public class PunchDecalService : IRaycastHandler
    {
        private IFadeDecalSpawner _fadeDecalSpawner;

        public PunchDecalService(IFadeDecalSpawner fadeDecalSpawner)
        {
            _fadeDecalSpawner = fadeDecalSpawner;
        }

        public void Handle(RaycastHit hit)
        {
            _fadeDecalSpawner.Spawn(hit.point, hit.normal, hit.collider.transform);
        }
    }
}