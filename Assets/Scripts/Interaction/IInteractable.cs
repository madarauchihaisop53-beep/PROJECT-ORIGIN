using UnityEngine;

namespace ProjectOrigin.Interaction
{
    public interface IInteractable
    {
        string Prompt { get; }
        void Interact(GameObject actor);
    }
}
