using UnityEngine;
using UnityEngine.UI;

namespace _Shooter.Scripts.UI
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private Health health;

        private void Start()
        {
            slider.value = health.Ratio;
        }

        private void OnEnable()
        {
            health.OnDamage += HealthOnDamage;
        }

        private void OnDisable()
        {
            health.OnDamage -= HealthOnDamage;
        }

        private void HealthOnDamage(Health _, DamageInfo damage)
        {
            slider.value = health.Ratio;
        }
    }
}
