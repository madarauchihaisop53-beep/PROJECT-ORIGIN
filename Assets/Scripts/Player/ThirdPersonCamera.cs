using UnityEngine;
using ProjectOrigin.Input;

namespace ProjectOrigin.Player
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        private const string SensitivityKey = "project_origin_camera_sensitivity";
        private const float MinimumSensitivity = 45f;
        private const float MaximumSensitivity = 360f;
        private const float CollisionRadius = 0.22f;
        private const float CollisionSkin = 0.08f;

        [SerializeField, Min(0.1f)] private float distance = 4.8f;
        [SerializeField] private float height = 1.55f;
        [SerializeField, Range(MinimumSensitivity, MaximumSensitivity)] private float sensitivity = 180f;
        [SerializeField, Min(0.01f)] private float smoothing = 14f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private readonly RaycastHit[] _collisionHits = new RaycastHit[16];
        private Transform _target;
        private PlayerInputReader _input;
        private float _yaw;
        private float _pitch = 13f;
        private Vector3 _velocity;

        /// <summary>Degrees rotated by a full viewport swipe. Exposed for settings UI and persisted locally.</summary>
        public float SensitivityDegreesPerScreen
        {
            get => sensitivity;
            set => SetSensitivity(value, true);
        }

        public void Configure(Transform target, PlayerInputReader input)
        {
            _target = target;
            _input = input;
            _yaw = target.eulerAngles.y;
            sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, sensitivity), MinimumSensitivity, MaximumSensitivity);
        }

        public static float CalculatePitchFromSwipe(float currentPitch, float normalizedSwipeY, float degreesPerScreen)
        {
            // Positive viewport Y is an upward swipe; positive Unity Euler X aims down, so subtract the delta.
            return Mathf.Clamp(currentPitch - normalizedSwipeY * degreesPerScreen, -8f, 58f);
        }

        public void SetSensitivity(float degreesPerScreen, bool persist = true)
        {
            sensitivity = Mathf.Clamp(degreesPerScreen, MinimumSensitivity, MaximumSensitivity);
            if (persist)
            {
                PlayerPrefs.SetFloat(SensitivityKey, sensitivity);
                PlayerPrefs.Save();
            }
        }

        private void OnValidate()
        {
            sensitivity = Mathf.Clamp(sensitivity, MinimumSensitivity, MaximumSensitivity);
            distance = Mathf.Max(0.1f, distance);
            smoothing = Mathf.Max(0.01f, smoothing);
        }

        private void LateUpdate()
        {
            if (_target == null || _input == null) return;

            // Look is an input delta, not a velocity, so this is frame-rate independent.
            _yaw += _input.Look.x * sensitivity;
            _pitch = CalculatePitchFromSwipe(_pitch, _input.Look.y, sensitivity);

            var pivot = _target.position + Vector3.up * height + _target.right * 0.38f;
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            var desired = pivot - rotation * Vector3.forward * distance;
            desired = ConstrainToCollision(pivot, desired);

            // Smooth outward movement, then constrain the result again: damping alone can carry the camera through a corner.
            var smoothed = Vector3.SmoothDamp(transform.position, desired, ref _velocity, 1f / smoothing);
            var constrained = ConstrainToCollision(pivot, smoothed);
            if ((constrained - smoothed).sqrMagnitude > 0.0001f)
                _velocity = Vector3.zero;
            transform.position = constrained;
            transform.rotation = rotation;
        }

        private Vector3 ConstrainToCollision(Vector3 pivot, Vector3 candidate)
        {
            var offset = candidate - pivot;
            var length = offset.magnitude;
            if (length <= 0.001f) return candidate;

            var count = Physics.SphereCastNonAlloc(pivot, CollisionRadius, offset / length, _collisionHits,
                length, collisionMask, QueryTriggerInteraction.Ignore);
            var nearestDistance = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                var hit = _collisionHits[i];
                if (hit.collider == null || IsOwnedByCameraOrTarget(hit.collider.transform)) continue;
                if (hit.distance < nearestDistance) nearestDistance = hit.distance;
            }

            if (nearestDistance == float.MaxValue) return candidate;
            var safeDistance = Mathf.Clamp(nearestDistance - CollisionSkin, 0f, length);
            return pivot + offset / length * safeDistance;
        }

        private bool IsOwnedByCameraOrTarget(Transform candidate)
        {
            return candidate == transform || candidate.IsChildOf(transform) ||
                   candidate == _target || candidate.IsChildOf(_target);
        }
    }
}
