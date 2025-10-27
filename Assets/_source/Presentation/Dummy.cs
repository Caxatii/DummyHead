using UnityEngine;

namespace Presentation
{
    [RequireComponent(typeof(Rigidbody))]
    public class Dummy : MonoBehaviour
    {
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }

        private void Awake()
        {
            Rigidbody ??= GetComponent<Rigidbody>();
        }
    }
}