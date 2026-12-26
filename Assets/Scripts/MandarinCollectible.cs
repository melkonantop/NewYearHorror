using UnityEngine;
using UnityEngine.UI;

public class MandarinCollectible : MonoBehaviour
{
    public static int Found { get; private set; }
    public static int Total { get; private set; }
    private static Text counterText;

    void Awake()
    {
        Total++;
        RefreshCounter();
    }

    void Start()
    {
        Interactable item = GetComponent<Interactable>();
        if (item == null) item = gameObject.AddComponent<Interactable>();
        item.prompt = "E — подобрать мандарин";
        item.onInteract.AddListener(Collect);
    }

    void Collect()
    {
        Found++;
        RefreshCounter();
        SaveGame.SaveCollectibles(Found);
        gameObject.SetActive(false);
    }

    public static void ResetCounters()
    {
        Found = 0;
        Total = 0;
        RefreshCounter();
    }

    public static void RegisterCounter(Text text)
    {
        counterText = text;
        RefreshCounter();
    }

    static void RefreshCounter()
    {
        if (counterText != null) counterText.text = "Мандарины: " + Found + " / " + Total;
    }
}
