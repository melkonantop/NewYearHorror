using UnityEngine;

public class FinalEscape : MonoBehaviour
{
    private IntruderAI intruder;
    private bool finished;

    void Start()
    {
        intruder = FindObjectOfType<IntruderAI>();
        Interactable item = GetComponent<Interactable>();
        if (item == null) item = gameObject.AddComponent<Interactable>();
        item.prompt = "E — сесть на Alfa RM3 и уехать";
        item.onInteract.AddListener(Finish);
    }

    void Finish()
    {
        if (finished) return;
        if (intruder == null || !intruder.IsActive)
        {
            Debug.Log("Сейчас ещё рано уезжать.");
            return;
        }
        finished = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (!finished) return;
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = 25;
        style.normal.textColor = Color.white;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(40, Screen.height * 0.30f, Screen.width - 80, 80),
            "ТЫ ДОБРАЛСЯ ДО ПОЛИЦИИ. НОЧЬ ЗАКОНЧИЛАСЬ.", style);
        style.fontSize = 18;
        GUI.Label(new Rect(40, Screen.height * 0.43f, Screen.width - 80, 70),
            "История завершена. Спасибо за игру.", style);
        if (GUI.Button(new Rect(Screen.width / 2f - 100, Screen.height * 0.60f, 200, 48), "В главное меню"))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}
