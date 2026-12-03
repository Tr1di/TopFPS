using _Shooter.Scripts.Interactions;
using TMPro;
using UnityEngine;

namespace _Shooter.Scripts.UI
{
    public class InteractiveIndicator : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private Interactor interactor;
        [SerializeField] private Camera camera;

        private void Update()
        {
            var interactive = interactor.GetInteractive();

            if (!interactive)
            {
                text.enabled = false;
                return;
            }
            
            text.enabled = true;

            var screenPosition = camera.WorldToScreenPoint(interactive.transform.position);
            transform.position = screenPosition;
        }
    }
}
