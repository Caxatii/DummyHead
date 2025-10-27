using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Presentation
{
    [RequireComponent(typeof(DecalProjector))]
    public class FadeDecal : MonoBehaviour
    {
        [SerializeField] private float _fadeDuration;
        
        [SerializeField] private DecalProjector _projector;

        public event Action<FadeDecal> FadeCompleted;
        
        private void Awake()
        {
            _projector ??= GetComponent<DecalProjector>();
            Fade();
        }

        public void Fade()
        {
            _projector.fadeFactor = 1;
            StartCoroutine(FadeCoroutine());
        }
        
        private IEnumerator FadeCoroutine()
        {
            float elapsedTime = 0f;
            
            while (elapsedTime < _fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                _projector.fadeFactor = 1 - elapsedTime / _fadeDuration;
                yield return null;
            }
               
            FadeCompleted?.Invoke(this);
        }
    }
}