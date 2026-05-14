using UnityEngine;

public interface IInteractable
{
    void Interact();
    string GetInteractionPrompt();
    void OnEnterInteractionZone();
    void OnExitInteractionZone();
}