using UnityEngine;

public class ApartmentDoor : MonoBehaviour
{
    public float openAngle = 95f;
    public float animationSpeed = 5f;
    public bool startsOpen;

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    void Start()
    {
        closedRotation = transform.localRotation;
        isOpen = startsOpen;
        targetRotation = closedRotation * Quaternion.Euler(0f, isOpen ? openAngle : 0f, 0f);
        transform.localRotation = targetRotation;

        Interactable interactable = GetComponent<Interactable>();
        if (interactable == null) interactable = gameObject.AddComponent<Interactable>();
        interactable.prompt = "E — открыть / закрыть";
        interactable.onInteract.AddListener(Toggle);
    }

    void Update()
    {
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation, targetRotation, Time.deltaTime * animationSpeed);
    }

    public void Toggle()
    {
        isOpen = !isOpen;
        targetRotation = closedRotation * Quaternion.Euler(0f, isOpen ? openAngle : 0f, 0f);
    }
}
