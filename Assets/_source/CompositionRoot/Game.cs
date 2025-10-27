using System;
using Application;
using Presentation;

namespace CompositionRoot
{
    public class Game : IDisposable
    {
        private RaycastService _raycastService;
        private IInputReader _inputReader;

        public Game(IInputReader inputReader, RaycastService raycastService)
        {
            _inputReader = inputReader;
            _raycastService = raycastService;
        }

        public void Start()
        {
            _inputReader.Clicked += OnClicked;
        }

        private void OnClicked()
        {
            _raycastService.Handle();
        }

        public void Dispose()
        {
            _inputReader.Clicked -= OnClicked;
        }
    }
}