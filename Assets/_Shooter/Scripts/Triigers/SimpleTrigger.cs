using UnityEngine;
using UnityEngine.Events;

namespace _Shooter.Scripts.Triigers
{
    public class SimpleTrigger : Trigger
    {
        [Header("Simple Trigger")]
        [SerializeField] private UnityEvent onTrigger;
        
        public override void Activate(Collider other)
        {
            onTrigger.Invoke();
        }
    }
}