using UnityEngine;
using ProjectOrigin.Input;

namespace ProjectOrigin.Interaction
{
    public sealed class InteractionScanner : MonoBehaviour
    {
        [SerializeField] private float range = 3.2f;
        private Camera _camera;
        private PlayerInputReader _input;
        private readonly RaycastHit[] _hitBuffer = new RaycastHit[8];
        public string CurrentPrompt { get; private set; }
        public string LastMessage { get; private set; }

        public void Configure(Camera cameraRig, PlayerInputReader input) { _camera = cameraRig; _input = input; }

        private void Update()
        {
            CurrentPrompt = null;
            if (_camera == null || _input == null) return;
            // Camera ray length includes the shoulder camera's offset, while the actual usable radius remains player-relative.
            var rayLength = range + Vector3.Distance(_camera.transform.position, transform.position) + 0.5f;
            var count = Physics.RaycastNonAlloc(_camera.transform.position, _camera.transform.forward,
                _hitBuffer, rayLength, ~0, QueryTriggerInteraction.Ignore);
            var nearestIndex = -1;
            var nearestDistance = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                var candidate = _hitBuffer[i];
                if (candidate.collider == null || candidate.collider.transform == transform || candidate.collider.transform.IsChildOf(transform))
                    continue;
                if (candidate.distance < nearestDistance)
                {
                    nearestDistance = candidate.distance;
                    nearestIndex = i;
                }
            }
            if (nearestIndex >= 0 && Vector3.Distance(transform.position, _hitBuffer[nearestIndex].point) <= range)
            {
                var interactable = _hitBuffer[nearestIndex].collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    CurrentPrompt = interactable.Prompt;
                    if (_input.InteractPressed)
                    {
                        interactable.Interact(gameObject);
                    }
                }
            }
        }

        public void SetMessage(string message) => LastMessage = message;
    }
}
