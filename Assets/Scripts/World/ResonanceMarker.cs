using UnityEngine;
using ProjectOrigin.Interaction;
using ProjectOrigin.Persistence;

namespace ProjectOrigin.World
{
    public sealed class ResonanceMarker : MonoBehaviour, IInteractable
    {
        [SerializeField] private string markerId = "first_resonance";
        [SerializeField] private string markerName = "The First Resonance";
        public string Prompt => "Study " + markerName;
        public void Configure(string id, string title) { markerId = id; markerName = title; }

        public void Interact(GameObject actor)
        {
            var created = SaveService.RecordDiscovery(markerId);
            var scanner = actor.GetComponent<ProjectOrigin.Interaction.InteractionScanner>();
            if (scanner != null)
            {
                var message = SaveService.IsReadOnly ? "Profile is newer than this game; progress was not changed."
                    : created ? markerName + " discovered" : "Already recorded";
                scanner.SetMessage(message);
            }
            var glow = GetComponent<Light>();
            if (glow != null) glow.intensity = 2.1f;
        }
    }
}
