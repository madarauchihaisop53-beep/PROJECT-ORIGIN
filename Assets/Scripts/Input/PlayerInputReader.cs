using System.Collections.Generic;
using UnityEngine;

namespace ProjectOrigin.Input
{
    /// <summary>Translates independent device pointers into a small movement/look/action snapshot.</summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private enum TouchRole { Move, Look, Sprint, Jump, Interact, Ignore }

        public Vector2 Move { get; private set; }
        /// <summary>Per-frame normalized viewport delta, not a velocity; camera sensitivity is degrees per full-screen swipe.</summary>
        public Vector2 Look { get; private set; }
        public bool Sprint { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        private readonly Dictionary<int, TouchRole> _touchRoles = new Dictionary<int, TouchRole>(5);
        private int _moveFinger = -1;
        private const float StickRadiusPixels = 115f;
        private const float MouseViewportScale = 0.006f;

        private void OnDisable()
        {
            _touchRoles.Clear();
            _moveFinger = -1;
        }

        private void Update()
        {
            Move = Vector2.zero;
            Look = Vector2.zero;
            JumpPressed = false;
            InteractPressed = false;
            Sprint = false;

            if (Application.isMobilePlatform || UnityEngine.Input.touchCount > 0)
                ReadTouches();
            else
                ReadDesktop();
        }

        private void ReadDesktop()
        {
            Move = Vector2.ClampMagnitude(
                new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical")), 1f);
            Sprint = UnityEngine.Input.GetKey(KeyCode.LeftShift);
            JumpPressed = UnityEngine.Input.GetKeyDown(KeyCode.Space);
            InteractPressed = UnityEngine.Input.GetKeyDown(KeyCode.E);

            if (UnityEngine.Input.GetMouseButton(1))
            {
                // Mouse axes are device-scaled deltas; map them to viewport fractions like touch input.
                Look = new Vector2(UnityEngine.Input.GetAxis("Mouse X"), UnityEngine.Input.GetAxis("Mouse Y")) * MouseViewportScale;
            }
        }

        private void ReadTouches()
        {
            var width = Mathf.Max(1, Screen.width);
            var height = Mathf.Max(1, Screen.height);
            for (var i = 0; i < UnityEngine.Input.touchCount; i++)
            {
                var touch = UnityEngine.Input.GetTouch(i);
                var p = touch.position;
                var x = p.x / width;
                var y = p.y / height;
                var began = touch.phase == TouchPhase.Began;

                if (began)
                    _touchRoles[touch.fingerId] = AssignRole(x, y, touch.fingerId, p);

                if (!_touchRoles.TryGetValue(touch.fingerId, out var role))
                    continue;

                switch (role)
                {
                    case TouchRole.Move:
                        Move = Vector2.ClampMagnitude((p - _moveOrigin) / StickRadiusPixels, 1f);
                        break;
                    case TouchRole.Look:
                        // Upward screen motion is positive Look.y. The camera maps that to decreasing pitch.
                        Look += new Vector2(touch.deltaPosition.x / width, touch.deltaPosition.y / height);
                        break;
                    case TouchRole.Sprint:
                        if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
                            Sprint = true;
                        break;
                    case TouchRole.Jump:
                        if (began) JumpPressed = true;
                        break;
                    case TouchRole.Interact:
                        if (began) InteractPressed = true;
                        break;
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (role == TouchRole.Move) _moveFinger = -1;
                    _touchRoles.Remove(touch.fingerId);
                }
            }
        }

        private TouchRole AssignRole(float x, float y, int fingerId, Vector2 position)
        {
            if (IsInButton(x, y, 0.79f, 0.02f, 0.98f, 0.19f)) return TouchRole.Interact;
            if (IsInButton(x, y, 0.60f, 0.02f, 0.77f, 0.19f)) return TouchRole.Jump;
            if (IsInButton(x, y, 0.79f, 0.21f, 0.98f, 0.37f)) return TouchRole.Sprint;
            if (x < 0.48f)
            {
                if (_moveFinger != -1) return TouchRole.Ignore;
                _moveFinger = fingerId;
                _moveOrigin = position;
                return TouchRole.Move;
            }
            return TouchRole.Look;
        }

        private static bool IsInButton(float x, float y, float minX, float minY, float maxX, float maxY) =>
            x >= minX && x <= maxX && y >= minY && y <= maxY;

        private void OnGUI()
        {
            if (!Application.isMobilePlatform && UnityEngine.Input.touchCount == 0) return;
            var w = Screen.width;
            var h = Screen.height;
            GUI.color = new Color(1f, 1f, 1f, 0.62f);
            GUI.Box(new Rect(18, h - 160, 120, 120), "MOVE");
            GUI.Box(new Rect(w - 142, h - 92, 118, 68), "LOOK");
            GUI.Box(new Rect(w * .80f, h - 150, 90, 64), "USE");
            GUI.Box(new Rect(w * .61f, h - 118, 76, 64), "JUMP");
            GUI.Box(new Rect(w * .80f, h - 220, 90, 58), "RUN");
            GUI.color = Color.white;
        }
    }
}
