using UnityEngine;

public class QuestItem : MonoBehaviour
{
    public string questId;
    public string actionLabel = "E — взаимодействовать";

    void Start()
    {
        Interactable interactable = GetComponent<Interactable>();
        if (interactable == null) interactable = gameObject.AddComponent<Interactable>();
        interactable.prompt = actionLabel;
        interactable.onInteract.AddListener(Complete);
    }

    void Complete()
    {
        if (ObjectiveManager.Instance != null)
            ObjectiveManager.Instance.CompleteQuestItem(questId);
        gameObject.SetActive(false);
    }
}
