using System;
using UnityEngine;
using UnityEngine.Events;

namespace _Shooter.Scripts.Interactions
{
    public class Interactive : MonoBehaviour
    {
        [SerializeField] private bool once;
        [SerializeField] private UnityEvent onInteract;

        private bool _done;
        
        public event Action OnInteract;
        
        public void Interact()
        {
            if (_done) return;

            Debug.Log("Трассировка");
            
            _done = once;
            
            onInteract.Invoke();
            OnInteract?.Invoke();
        }
    }
}