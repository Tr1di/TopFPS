using UnityEngine;
using UnityEngine.InputSystem;

namespace _Shooter.Scripts.Interactions
{
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private Transform root;
        [SerializeField, Min(0f)] private float distance = 2f;
        [SerializeField, Min(0f)] private float radius = 0.25f;

        public Interactive GetInteractive()
        {
            var start = root.position;
            var direction = root.forward;

            var ray = new Ray(start, direction);
            
            if (!Physics.SphereCast(ray, radius, out var hit, distance)) return null;

            hit.collider.TryGetComponent(out Interactive interactive);
            
            return interactive;
        }

        public void OnInteract(InputValue value)
        {
            if (!value.isPressed) return;
            GetInteractive()?.Interact();
        }

        private void OnDrawGizmos()
        {
            if (!root) return;

            var start = root.position;
            var direction = root.forward;
            var end = start + direction * distance;

            Gizmos.color = Color.softRed;
            Gizmos.DrawLine(start, end);

            Gizmos.color = Color.lightGreen;
            Gizmos.DrawSphere(start, radius);
            Gizmos.DrawSphere(end, radius);

            var offset = root.right * radius;
            var verticalOffset = root.up * radius;
            
            Gizmos.DrawLine(start + offset, end + offset);
            Gizmos.DrawLine(start - offset, end - offset);
            
            Gizmos.DrawLine(start + verticalOffset, end + verticalOffset);
            Gizmos.DrawLine(start - verticalOffset, end - verticalOffset);
        }
    }
}