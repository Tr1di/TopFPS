using UnityEngine;

namespace _Shooter.Scripts.Triigers
{
    public class DamageTrigger : Trigger
    {
        [Header("Damage Trigger")]
        [SerializeField, Min(0f)] private float damage;
        
        public override void Activate(Collider other)
        {
            other.GetComponent<Health>()?.TakeDamage(new DamageInfo
            {
                Amount = damage
            });
        }
    }
}