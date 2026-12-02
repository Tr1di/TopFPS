using System;
using UnityEngine;
using UnityEngine.Events;

namespace _Shooter.Scripts
{
    public struct DamageInfo
    {
        public float Amount { get; set; }
    }
    
    public class Health : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float max = 100f;
        [Space]
        [SerializeField] private UnityEvent onDamage;
        [SerializeField] private UnityEvent onDeath;
        
        private float _current;

        public float Max => max;

        public float Current
        {
            get => _current;
            private set => _current = Mathf.Clamp(value, 0, max);
        }

        public float Ratio => Mathf.Clamp01(Current / Max);
        
        public bool IsAlive => Current > 0f;
        
        public event Action<Health, DamageInfo> OnDamage;
        public event Action<Health, DamageInfo> OnDeath; 
        
        private void Start()
        {
            Current = Max;
        }

        public float TakeDamage(DamageInfo damage)
        {
            if (damage.Amount <= 0f) return 0f;
            if (!IsAlive) return 0f;
            
            var oldHealth = Current;
            Current -= damage.Amount;
            var delta = oldHealth - Current;

            damage.Amount = delta;
            
            if (delta > 0f)
            {
                onDamage.Invoke();
                OnDamage?.Invoke(this, damage);
            }

            if (!IsAlive)
            {
                onDeath.Invoke();
                OnDeath?.Invoke(this,damage);
            }

            return delta;
        }
    }
}
