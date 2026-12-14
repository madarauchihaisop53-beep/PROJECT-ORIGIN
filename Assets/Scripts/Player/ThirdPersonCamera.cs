using UnityEngine;
using ProjectOrigin.Input;

namespace ProjectOrigin.Player
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private float distance = 4.8f;
        [SerializeField] private float height = 1.55f;
        [SerializeField] private float sensitivity = 145f;
        [SerializeField] private float smoothing = 14f;
        private Transform _target;
        private PlayerInputReader _input;
        private float _yaw;
        private float _pitch = 13f;
        private Vector3 _velocity;

        public void Configure(Transform target, PlayerInputReader input)
        {
            _target = target;
            _input = input;
            _yaw = target.eulerAngles.y;
        }

        private void LateUpdate()
        {
            if (_target == null || _input == null) return;
            _yaw += _input.Look.x * sensitivity * Time.deltaTime;
            _pitch = Mathf.Clamp(_pitch - _input.Look.y * sensitivity * Time.deltaTime, -8f, 58f);
            var pivot = _target.position + Vector3.up * height + _target.right * 0.38f;
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            var desired = pivot - rotation * Vector3.forward * distance;
            if (Physics.SphereCast(pivot, 0.22f, desired - pivot, out var hit, distance, ~0, QueryTriggerInteraction.Ignore))
                desired = pivot - rotation * Vector3.forward * Mathf.Max(0.55f, hit.distance - 0.12f);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, 1f / smoothing);
            transform.rotation = rotation;
        }
    }
}
