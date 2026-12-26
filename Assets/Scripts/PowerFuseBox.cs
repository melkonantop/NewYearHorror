using UnityEngine;
using UnityEngine.UI;

public class PowerFuseBox : MonoBehaviour
{
    private Light[] apartmentLights;
    private bool powerOff;
    private int outages;
    private bool sequenceStarted;
    private string message = "";

    void Start()
    {
        Interactable item = GetComponent<Interactable>();
        if (item == null) item = gameObject.AddComponent<Interactable>();
        item.prompt = "E — проверить электрощиток";
        item.onInteract.AddListener(RestorePower);
    }

    public void BeginSequence()
    {
        if (sequenceStarted) return;
        sequenceStarted = true;
        Invoke(nameof(CutPower), 18f);
    }

    void CutPower()
    {
        apartmentLights = FindObjectsOfType<Light>();
        foreach (Light lamp in apartmentLights)
        {
            if (lamp.gameObject.name != "Handheld Flashlight")
                lamp.enabled = false;
        }
        powerOff = true;
        message = outages == 0 ? "Свет отключился. Проверь электрощиток в коридоре." :
            "Снова нет электричества. Нужно вернуться к щитку.";
    }

    void RestorePower()
    {
        if (!powerOff) return;
        foreach (Light lamp in apartmentLights)
        {
            if (lamp != null && lamp.gameObject.name != "Handheld Flashlight")
                lamp.enabled = true;
        }
        powerOff = false;
        outages++;
        message = "Электричество восстановлено.";
        if (outages == 1)
        {
            Invoke(nameof(CutPower), 28f);
        }
        else
        {
            IntruderAI intruder = FindObjectOfType<IntruderAI>();
            if (intruder != null) intruder.Activate();
            message = "Свет вернулся... Но в квартире что-то изменилось.";
        }
    }

    void OnGUI()
    {
        if (string.IsNullOrEmpty(message)) return;
        GUI.Box(new Rect(Screen.width / 2 - 230, 28, 460, 54), message);
    }
}
