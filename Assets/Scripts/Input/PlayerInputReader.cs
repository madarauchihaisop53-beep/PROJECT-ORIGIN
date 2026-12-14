using UnityEngine;

namespace ProjectOrigin.Input
{
    /// <summary>Small device-independent input snapshot. Touch layout is deliberately kept separate from movement.</summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool Sprint { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        private int _moveFinger = -1;
        private int _lookFinger = -1;
        private Vector2 _moveOrigin;
        private const float StickRadius = 115f;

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
            Move = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));
            Move = Vector2.ClampMagnitude(Move, 1f);
            Sprint = UnityEngine.Input.GetKey(KeyCode.LeftShift);
            JumpPressed = UnityEngine.Input.GetKeyDown(KeyCode.Space);
            InteractPressed = UnityEngine.Input.GetKeyDown(KeyCode.E);
            if (UnityEngine.Input.GetMouseButton(1))
                Look = new Vector2(UnityEngine.Input.GetAxis("Mouse X"), UnityEngine.Input.GetAxis("Mouse Y")) * 3f;
        }

        private void ReadTouches()
        {
            for (var i = 0; i < UnityEngine.Input.touchCount; i++)
            {
                var touch = UnityEngine.Input.GetTouch(i);
                var p = touch.position;
                var x = p.x / Screen.width;
                var y = p.y / Screen.height;
                if (touch.phase == TouchPhase.Began)
                {
                    if (IsButton(x, y, 0.79f, 0.02f, 0.98f, 0.19f)) InteractPressed = true;
                    else if (IsButton(x, y, 0.60f, 0.02f, 0.77f, 0.19f)) JumpPressed = true;
                    else if (IsButton(x, y, 0.79f, 0.21f, 0.98f, 0.37f)) _lookFinger = -2; // sprint-held sentinel
                    else if (x < 0.48f && _moveFinger == -1) { _moveFinger = touch.fingerId; _moveOrigin = p; }
                    else if (x >= 0.48f && _lookFinger == -1) _lookFinger = touch.fingerId;
                }

                if (touch.fingerId == _moveFinger)
                {
                    Move = Vector2.ClampMagnitude((p - _moveOrigin) / StickRadius, 1f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) _moveFinger = -1;
                }
                else if (touch.fingerId == _lookFinger)
                {
                    Look += touch.deltaPosition * (180f / Mathf.Max(1, Screen.height));
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) _lookFinger = -1;
                }
                else if (_lookFinger == -2 && x >= 0.79f && y >= 0.21f && y <= 0.37f)
                {
                    Sprint = touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
                    if (!Sprint) _lookFinger = -1;
                }
            }
        }

        private static bool IsButton(float x, float y, float minX, float minY, float maxX, float maxY) =>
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
