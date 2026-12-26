using UnityEngine;
using UnityEngine.UI;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    private Text objectiveText;
    private Text promptText;
    private Text collectibleText;
    private int step;

    private readonly string[] objectives =
    {
        "Сними верхнюю одежду в прихожей",
        "Найди коробку с новогодними украшениями на балконе",
        "Укрась ёлку в гостиной",
        "Забери доставку у входной двери",
        "Убери продукты в холодильник",
        "Вечер только начинается..."
    };

    void Awake()
    {
        Instance = this;
        step = Mathf.Clamp(SaveGame.LoadStage(), 0, objectives.Length - 1);
        BuildHud();
        RefreshObjective();
    }

    void Start()
    {
        if (step >= objectives.Length - 1)
        {
            PowerFuseBox fuseBox = FindObjectOfType<PowerFuseBox>();
            if (fuseBox != null) fuseBox.BeginSequence();
        }
    }

    void BuildHud()
    {
        Canvas canvas = new GameObject("Game HUD").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        objectiveText = MakeText(canvas.transform, new Vector2(0.02f, 0.96f), new Vector2(560f, 120f), 21, TextAnchor.UpperLeft);
        promptText = MakeText(canvas.transform, new Vector2(0.5f, 0.12f), new Vector2(700f, 55f), 20, TextAnchor.MiddleCenter);
        collectibleText = MakeText(canvas.transform, new Vector2(0.98f, 0.96f), new Vector2(220f, 55f), 18, TextAnchor.UpperRight);
        MandarinCollectible.RegisterCounter(collectibleText);
    }

    Text MakeText(Transform parent, Vector2 anchor, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject go = new GameObject("HUD Text");
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        Text text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    void Update()
    {
        promptText.text = "";
        Camera cam = Camera.main;
        if (cam == null || Cursor.lockState != CursorLockMode.Locked) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 2.8f))
        {
            Interactable item = hit.collider.GetComponentInParent<Interactable>();
            if (item != null)
            {
                promptText.text = item.prompt;
                if (Input.GetKeyDown(KeyCode.E)) item.Interact();
            }
        }
    }

    public bool CompleteQuestItem(string questId)
    {
        string expected = step switch
        {
            0 => "coat",
            1 => "decorations",
            2 => "tree",
            3 => "delivery",
            4 => "fridge",
            _ => ""
        };

        if (questId != expected) return false;
        step = Mathf.Min(step + 1, objectives.Length - 1);
        SaveGame.SaveStage(step);
        RefreshObjective();
        return true;
    }

    void RefreshObjective()
    {
        objectiveText.text = "ЗАДАЧА\n" + objectives[step];
    }
}
