using System;
using UnityEngine;

namespace Presentation
{
    public class InputReader : MonoBehaviour, IInputReader
    {
        public event Action Clicked;

        private void Update()
        {
            if(Input.GetMouseButtonDown(0))
                Clicked?.Invoke();
        }
    }
}