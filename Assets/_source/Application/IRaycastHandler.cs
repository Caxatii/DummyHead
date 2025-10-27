using UnityEngine;

namespace Application
{
    public interface IRaycastHandler
    {
        public void Handle(RaycastHit hit);
    }
}