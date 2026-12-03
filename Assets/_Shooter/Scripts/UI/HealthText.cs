using System.Globalization;
using TMPro;
using UnityEngine;

namespace _Shooter.Scripts.UI
{
    public class HealthText : MonoBehaviour
    {
        [SerializeField] private TMP_Text current;
        [SerializeField] private TMP_Text max;
        [SerializeField] private Health health;

        private void Start()
        {
            current.text = health.Current.ToString(CultureInfo.InvariantCulture);
            max.text = health.Max.ToString(CultureInfo.InvariantCulture);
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
            current.text = health.Current.ToString(CultureInfo.InvariantCulture);
        }
    }
}
