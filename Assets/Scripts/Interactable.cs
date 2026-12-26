using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [TextArea] public string prompt = "Осмотреть";
    public UnityEvent onInteract;

    public void Interact()
    {
        onInteract?.Invoke();
    }
}
