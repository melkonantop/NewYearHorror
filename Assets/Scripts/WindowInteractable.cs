using UnityEngine;

public class WindowInteractable : MonoBehaviour
{
    public float openAngle = 65f;
    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        Interactable item = GetComponent<Interactable>();
        if (item == null) item = gameObject.AddComponent<Interactable>();
        item.prompt = "E — открыть / закрыть окно";
        item.onInteract.AddListener(Toggle);
    }

    void Toggle()
    {
        isOpen = !isOpen;
        transform.localRotation = isOpen ? openRotation : closedRotation;
    }
}
