using Domain;
using Presentation;
using UnityEngine;

namespace Application
{
    public class PunchRaycastService : IRaycastHandler
    {
        private PunchData _data;

        public PunchRaycastService(PunchData data)
        {
            _data = data;
        }

        public void Handle(RaycastHit hit)
        {
            if (hit.collider.TryGetComponent(out Dummy dummy) == false)
                return;

            dummy.Rigidbody.AddForceAtPosition(hit.normal * -_data.Force, hit.point, ForceMode.Impulse);
        }
    }

}