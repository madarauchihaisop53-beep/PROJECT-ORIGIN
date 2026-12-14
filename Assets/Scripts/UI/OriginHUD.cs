using UnityEngine;
using ProjectOrigin.Interaction;
using ProjectOrigin.Persistence;

namespace ProjectOrigin.UI
{
    public sealed class OriginHUD : MonoBehaviour
    {
        private InteractionScanner _scanner;
        public void Configure(InteractionScanner scanner) => _scanner = scanner;
        private void OnGUI()
        {
            var scale = Mathf.Clamp(Screen.height / 800f, 0.75f, 1.4f);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
            GUI.color = Color.white;
            GUI.Box(new Rect(18, 48, 290, 56), "FIELD NOTE 01\nFollow the humming signal to its source.");
            GUI.Label(new Rect(20, 108, 290, 26), $"Discoveries: {SaveService.Data.discoveries.Count}");
            if (_scanner != null && !string.IsNullOrEmpty(_scanner.CurrentPrompt))
                GUI.Box(new Rect(Screen.width / scale * .37f, Screen.height / scale * .73f, 300, 52), _scanner.CurrentPrompt + "  [E / USE]");
            if (_scanner != null && !string.IsNullOrEmpty(_scanner.LastMessage))
                GUI.Label(new Rect(20, 142, 320, 28), _scanner.LastMessage);
            GUI.matrix = Matrix4x4.identity;
        }
    }
}
