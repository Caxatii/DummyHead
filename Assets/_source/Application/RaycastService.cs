using System.Collections.Generic;
using Presentation;
using UnityEngine;

namespace Application
{
    public class RaycastService
    {
        private IRaycaster _raycaster;

        private List<IRaycastHandler> _handlers = new();

        public RaycastService(IRaycaster raycaster)
        {
            _raycaster = raycaster;
        }

        public void Add(IRaycastHandler handler)
        {
            _handlers.Add(handler);
        }
        
        public void Handle()
        {
            var hit = _raycaster.GetRay();
            
            if(Physics.Raycast(hit, out RaycastHit raycastHit) == false)
                return;
            
            foreach (IRaycastHandler raycastHandler in _handlers)
            {
                raycastHandler.Handle(raycastHit);
            }
        }
    }
}