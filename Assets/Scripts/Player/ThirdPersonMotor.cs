using UnityEngine;
using ProjectOrigin.Input;

namespace ProjectOrigin.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float runSpeed = 5.4f;
        [SerializeField] private float turnSharpness = 13f;
        [SerializeField] private float jumpHeight = 1.35f;
        [SerializeField] private float gravity = -22f;
        private CharacterController _controller;
        private PlayerInputReader _input;
        private ThirdPersonCamera _camera;
        private float _verticalVelocity;

        public void Configure(PlayerInputReader input, ThirdPersonCamera cameraRig)
        {
            _input = input;
            _camera = cameraRig;
            _controller = GetComponent<CharacterController>();
        }

        private void Awake() => _controller = GetComponent<CharacterController>();

        private void Update()
        {
            if (_input == null || _camera == null) return;
            var planar = Vector3.ClampMagnitude(_input.Move, 1f);
            var forward = Vector3.ProjectOnPlane(_camera.transform.forward, Vector3.up).normalized;
            var right = Vector3.ProjectOnPlane(_camera.transform.right, Vector3.up).normalized;
            var desired = forward * planar.y + right * planar.x;
            if (desired.sqrMagnitude > 0.0025f)
            {
                var target = Quaternion.LookRotation(desired, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSharpness * Time.deltaTime);
            }
            var speed = _input.Sprint ? runSpeed : walkSpeed;
            if (_controller.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            if (_controller.isGrounded && _input.JumpPressed) _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _verticalVelocity += gravity * Time.deltaTime;
            var velocity = desired * speed + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
        }
    }
}
