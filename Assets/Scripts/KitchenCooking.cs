using UnityEngine;

public class KitchenCooking : MonoBehaviour
{
    private readonly string[] steps =
    {
        "Открой холодильник и найди упаковку пельменей",
        "Достань кастрюлю",
        "Набери воду",
        "Поставь кастрюлю на плиту",
        "Дождись закипания",
        "Добавь пельмени",
        "Дождись готовности",
        "Переложи пельмени в тарелку",
        "Поешь"
    };

    private int step;
    private Interactable interactable;

    void Start()
    {
        interactable = GetComponent<Interactable>();
        if (interactable == null) interactable = gameObject.AddComponent<Interactable>();
        UpdatePrompt();
        interactable.onInteract.AddListener(Advance);
    }

    void Advance()
    {
        if (step < steps.Length - 1) step++;
        else step = 0;
        UpdatePrompt();
    }

    void UpdatePrompt()
    {
        interactable.prompt = "Квест пельменей: " + steps[step] + " — E";
    }
}
