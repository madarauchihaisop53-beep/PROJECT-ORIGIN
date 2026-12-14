using UnityEngine;

namespace ProjectOrigin.Performance
{
    public sealed class PerformanceMonitor : MonoBehaviour
    {
        private float _elapsed;
        private int _frames;
        private float _fps;
        private float _nextSample;
        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            _frames++;
            if (Time.unscaledTime >= _nextSample)
            {
                _fps = _elapsed > 0f ? _frames / _elapsed : 0f;
                _elapsed = 0f;
                _frames = 0;
                _nextSample = Time.unscaledTime + 0.5f;
            }
        }
        private void OnGUI()
        {
            GUI.color = Color.white;
            GUI.Label(new Rect(12, 12, 260, 26), $"PROJECT ORIGIN  |  {_fps:0} FPS  |  {SystemInfo.deviceModel}");
            if (Application.isMobilePlatform)
                GUI.Label(new Rect(12, 34, 250, 22), $"Memory: {SystemInfo.systemMemorySize} MB device RAM");
        }
    }
}
