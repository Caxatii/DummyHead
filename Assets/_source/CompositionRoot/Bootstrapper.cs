using Application;
using Domain;
using Presentation;
using UnityEngine;

namespace CompositionRoot
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private CameraRaycast _raycaster;
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private FadeDecalSpawner _fadeDecalSpawner;
        [SerializeField] private PunchData _punchData;
        
        private Game _game;

        private void Awake()
        {
            _game = new Game(_inputReader, CreateRaycastService());
        }

        private void Start()
        {
            _game.Start();
        }

        private void OnDestroy()
        {
            _game.Dispose();
        }

        private RaycastService CreateRaycastService()
        {
            RaycastService raycastService = new RaycastService(_raycaster);
            
            raycastService.Add(new PunchRaycastService(_punchData));
            raycastService.Add(new PunchDecalService(_fadeDecalSpawner));
            
            return raycastService;
        }
    }
}