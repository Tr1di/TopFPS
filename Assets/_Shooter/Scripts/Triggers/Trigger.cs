using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

namespace _Shooter.Scripts.Triggers
{
    public enum TriggerType
    {
        Enter,
        Exit
    }
    
    public abstract class Trigger : MonoBehaviour
    {
        [Header("Trigger")]
        [Space]
        [SerializeField] private TriggerType type;
        [SerializeField] private bool once;
        [SerializeField, TagField] private string[] tags = { "Player" };

        private bool _done;
        
        private void OnTriggerEnter(Collider other)
        {
            if (type != TriggerType.Enter) return;
            Activate_Internal(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (type != TriggerType.Exit) return;
            Activate_Internal(other);
        }

        private void Activate_Internal(Collider other)
        {
            if (_done) return;
            if (!tags.Contains(other.tag)) return;
            
            _done = once;
            Activate(other);
        }
        
        public abstract void Activate(Collider other);
    }
}
