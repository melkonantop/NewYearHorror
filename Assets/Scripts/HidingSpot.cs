using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    public string spotName = "Укрытие";
    public Transform hidePosition;
    public bool safeFromIntruder;

    private bool occupied;
    private PlayerController occupant;

    void Start()
    {
        Interactable item = GetComponent<Interactable>();
        if (item == null) item = gameObject.AddComponent<Interactable>();
        item.prompt = "E — спрятаться / выйти";
        item.onInteract.AddListener(ToggleHide);
    }

    void Update()
    {
        if (occupied && occupant != null && !occupant.IsHidden) occupied = false;
    }

    void ToggleHide()
    {
        if (occupant == null)
        {
            occupant = FindObjectOfType<PlayerController>();
            if (occupant == null) return;
        }

        occupied = !occupied;
        occupant.SetHidden(occupied, hidePosition != null ? hidePosition.position : transform.position, safeFromIntruder);
    }

    public bool IsOccupiedBy(PlayerController player)
    {
        return occupied && occupant == player;
    }
}
