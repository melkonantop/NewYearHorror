using UnityEngine;

public class NewYearBootstrap : MonoBehaviour
{
    private Material wallMat, floorMat, woodMat, darkMat, whiteMat, greenMat, redMat;
    private bool gameStarted;
    private bool settingsOpen;
    private float masterVolume = 0.12f;
    private float mouseSensitivity = 2f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        masterVolume = PlayerPrefs.GetFloat("NYH_VOLUME", 0.12f);
        mouseSensitivity = PlayerPrefs.GetFloat("NYH_SENSITIVITY", 2f);
    }

    void OnGUI()
    {
        if (gameStarted) return;
        float panelWidth = 440f;
        float panelHeight = settingsOpen ? 390f : 340f;
        GUILayout.BeginArea(new Rect(Screen.width / 2f - panelWidth / 2f,
            Screen.height / 2f - panelHeight / 2f, panelWidth, panelHeight), GUI.skin.box);
        GUILayout.Space(18);
        GUILayout.Label("НОВОГОДНЯЯ НОЧЬ", CenteredStyle(30));
        GUILayout.Space(24);

        if (settingsOpen)
        {
            GUILayout.Label("Громкость");
            masterVolume = GUILayout.HorizontalSlider(masterVolume, 0f, 0.5f);
            GUILayout.Label(Mathf.RoundToInt(masterVolume * 200f) + "%");
            GUILayout.Space(12);
            GUILayout.Label("Чувствительность мыши");
            mouseSensitivity = GUILayout.HorizontalSlider(mouseSensitivity, 0.5f, 5f);
            GUILayout.Label(mouseSensitivity.ToString("0.0"));
            GUILayout.Space(20);
            if (GUILayout.Button("Сохранить", GUILayout.Height(42)))
            {
                PlayerPrefs.SetFloat("NYH_VOLUME", masterVolume);
                PlayerPrefs.SetFloat("NYH_SENSITIVITY", mouseSensitivity);
                PlayerPrefs.Save();
                settingsOpen = false;
            }
            if (GUILayout.Button("Назад", GUILayout.Height(38))) settingsOpen = false;
        }
        else
        {
            if (GUILayout.Button("Новая игра", GUILayout.Height(48))) StartNewGame();
            GUI.enabled = SaveGame.HasSave();
            if (GUILayout.Button("Продолжить", GUILayout.Height(48))) ContinueGame();
            GUI.enabled = true;
            if (GUILayout.Button("Настройки", GUILayout.Height(42))) settingsOpen = true;
            if (GUILayout.Button("Выход", GUILayout.Height(42))) Application.Quit();
        }
        GUILayout.EndArea();
    }

    GUIStyle CenteredStyle(int size)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.alignment = TextAnchor.MiddleCenter;
        style.fontStyle = FontStyle.Bold;
        return style;
    }

    void StartNewGame()
    {
        SaveGame.Clear();
        BuildGame();
    }

    void ContinueGame()
    {
        BuildGame();
    }

    void BuildGame()
    {
        if (gameStarted) return;
        gameStarted = true;
        MandarinCollectible.ResetCounters();
        gameObject.AddComponent<WinterAmbience>();
        CreateMaterials();
        BuildLighting();
        BuildApartment();
        BuildPlayer();
        new GameObject("Objective Manager").AddComponent<ObjectiveManager>();
    }

    void CreateMaterials()
    {
        wallMat = Mat(new Color(0.72f, 0.68f, 0.60f));
        floorMat = Mat(new Color(0.30f, 0.22f, 0.16f));
        woodMat = Mat(new Color(0.22f, 0.12f, 0.07f));
        darkMat = Mat(new Color(0.035f, 0.045f, 0.06f));
        whiteMat = Mat(new Color(0.82f, 0.84f, 0.86f));
        greenMat = Mat(new Color(0.06f, 0.25f, 0.12f));
        redMat = Mat(new Color(0.55f, 0.035f, 0.04f));
    }

    Material Mat(Color color)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.color = color;
        return m;
    }

    void BuildLighting()
    {
        RenderSettings.ambientLight = new Color(0.34f, 0.34f, 0.38f);
        GameObject lamp = new GameObject("Warm ceiling light");
        Light light = lamp.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.72f, 0.46f);
        light.intensity = 2.2f;
        light.range = 15f;
        lamp.transform.position = new Vector3(0f, 2.65f, 0f);
    }

    void BuildApartment()
    {
        Cube("Floor", new Vector3(0f, -0.15f, 0f), new Vector3(12f, 0.3f, 10f), floorMat);
        Cube("Ceiling", new Vector3(0f, 3.1f, 0f), new Vector3(12f, 0.2f, 10f), whiteMat);

        // Outer walls. The front wall is split to leave a clear entrance.
        Cube("Back wall left", new Vector3(-1.35f, 1.5f, 5f), new Vector3(9.3f, 3f, 0.2f), wallMat);
        Cube("Back wall right", new Vector3(5.2f, 1.5f, 5f), new Vector3(1.6f, 3f, 0.2f), wallMat);
        Cube("Left wall", new Vector3(-6f, 1.5f, 0f), new Vector3(0.2f, 3f, 10f), wallMat);
        Cube("Right wall", new Vector3(6f, 1.5f, 0f), new Vector3(0.2f, 3f, 10f), wallMat);
        Cube("Front left wall", new Vector3(-4.3f, 1.5f, -5f), new Vector3(3.4f, 3f, 0.2f), wallMat);
        Cube("Front right wall", new Vector3(4.3f, 1.5f, -5f), new Vector3(3.4f, 3f, 0.2f), wallMat);
        Cube("Entrance lintel", new Vector3(0f, 2.65f, -5f), new Vector3(5.2f, 0.7f, 0.2f), wallMat);

        // Interior partitions make a hall, living room and side rooms.
        // Open-plan blockout: keep paths clear while the detailed room layout is being built.



        // Furniture and recognisable room props.
        Cube("Sofa base", new Vector3(-3.9f, 0.45f, 2.7f), new Vector3(2.8f, 0.65f, 1.0f), darkMat);
        Cube("Sofa back", new Vector3(-3.9f, 1.0f, 3.15f), new Vector3(2.8f, 0.9f, 0.25f), darkMat);
        Cube("TV stand", new Vector3(-3.9f, 0.35f, 0.2f), new Vector3(2.2f, 0.7f, 0.55f), woodMat);
        Cube("Television", new Vector3(-3.9f, 1.35f, 0.42f), new Vector3(2.0f, 1.15f, 0.12f), darkMat);
        Cube("Computer desk", new Vector3(3.9f, 0.8f, 2.8f), new Vector3(2.5f, 0.12f, 0.9f), woodMat);
        GameObject monitor = Cube("Computer monitor", new Vector3(3.9f, 1.45f, 3.0f), new Vector3(1.0f, 0.65f, 0.1f), darkMat);
        monitor.AddComponent<ComputerArcade>();
        GameObject kitchenCounter = Cube("Kitchen counter", new Vector3(3.8f, 0.85f, -2.8f), new Vector3(2.8f, 0.15f, 0.9f), whiteMat);
        kitchenCounter.AddComponent<KitchenCooking>();
        Cube("Fridge", new Vector3(5.0f, 1.2f, -4.0f), new Vector3(0.8f, 2.4f, 0.8f), whiteMat);
        Cube("Bed", new Vector3(-3.9f, 0.35f, -2.6f), new Vector3(2.4f, 0.45f, 3.0f), whiteMat);
        Cube("Bed headboard", new Vector3(-3.9f, 0.9f, -4.0f), new Vector3(2.5f, 1.1f, 0.18f), woodMat);

        BuildTree(new Vector3(-4.8f, 0f, 1.2f));
        BuildDoor("Bedroom door", new Vector3(-2.2f, 1.1f, -1.0f), 0f);
        BuildDoor("Kitchen door", new Vector3(2.2f, 1.1f, -1.0f), 0f);
        BuildDoor("Entrance door", new Vector3(0f, 1.1f, -4.88f), 0f);
        BuildSwitch(new Vector3(-1.95f, 1.4f, -3.8f));
        BuildSwitch(new Vector3(1.95f, 1.4f, -3.8f));
        BuildQuestItems();
        BuildBalcony();
        BuildHidingSpots();
        BuildWindowsAndFuse();
        BuildMandarins();
        BuildIntruder();
        BuildEscapeRoute();
    }

    void BuildQuestItems()
    {
        BuildQuestObject("Coat and shoes", new Vector3(0f, 0.35f, -3.05f), new Vector3(0.65f, 0.7f, 0.35f), redMat, "coat", "E — снять куртку и обувь");
        BuildQuestObject("Holiday decorations box", new Vector3(4.8f, 0.28f, 5.9f), new Vector3(0.75f, 0.5f, 0.65f), redMat, "decorations", "E — взять коробку с украшениями");
        BuildQuestObject("Tree decorations", new Vector3(-4.8f, 0.35f, 0.1f), new Vector3(0.55f, 0.45f, 0.45f), whiteMat, "tree", "E — украсить ёлку");
        BuildQuestObject("Food delivery", new Vector3(0f, 0.3f, -4.55f), new Vector3(0.55f, 0.45f, 0.45f), woodMat, "delivery", "E — забрать доставку");
        BuildQuestObject("Fridge groceries", new Vector3(4.5f, 0.35f, -3.1f), new Vector3(0.35f, 0.45f, 0.3f), whiteMat, "fridge", "E — убрать продукты в холодильник");
    }

    void BuildQuestObject(string label, Vector3 position, Vector3 scale, Material material, string questId, string prompt)
    {
        GameObject item = Cube(label, position, scale, material);
        QuestItem questItem = item.AddComponent<QuestItem>();
        questItem.questId = questId;
        questItem.actionLabel = prompt;
    }

    void BuildTree(Vector3 position)
    {
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Christmas tree trunk";
        trunk.transform.position = position + Vector3.up * 0.55f;
        trunk.transform.localScale = new Vector3(0.22f, 0.55f, 0.22f);
        trunk.GetComponent<Renderer>().material = woodMat;

        for (int i = 0; i < 3; i++)
        {
            GameObject tier = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tier.name = "Christmas tree tier";
            tier.transform.position = position + Vector3.up * (1.0f + i * 0.55f);
            tier.transform.localScale = new Vector3(1.5f - i * 0.35f, 0.65f, 1.5f - i * 0.35f);
            tier.GetComponent<Renderer>().material = greenMat;
        }

        for (int i = 0; i < 8; i++)
        {
            GameObject bauble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bauble.name = "Christmas bauble";
            float angle = i * Mathf.PI / 4f;
            bauble.transform.position = position + new Vector3(Mathf.Cos(angle) * 0.62f, 1.0f + (i % 3) * 0.48f, Mathf.Sin(angle) * 0.62f);
            bauble.transform.localScale = Vector3.one * 0.16f;
            bauble.GetComponent<Renderer>().material = i % 2 == 0 ? redMat : whiteMat;
        }
    }

    void BuildDoor(string label, Vector3 position, float angle)
    {
        GameObject door = Cube(label, position, new Vector3(0.95f, 2.15f, 0.12f), woodMat);
        door.transform.rotation = Quaternion.Euler(0f, angle, 0f);
        door.AddComponent<ApartmentDoor>();
    }

    void BuildSwitch(Vector3 position)
    {
        GameObject sw = Cube("Light switch", position, new Vector3(0.12f, 0.22f, 0.05f), whiteMat);
        Interactable interact = sw.AddComponent<Interactable>();
        interact.prompt = "E — щёлкнуть выключателем";
        Light roomLight = new GameObject("Room light").AddComponent<Light>();
        roomLight.type = LightType.Point;
        roomLight.intensity = 1.4f;
        roomLight.range = 7f;
        roomLight.color = new Color(1f, 0.78f, 0.55f);
        roomLight.transform.position = position + Vector3.up * 1.3f;
        interact.onInteract.AddListener(() => roomLight.enabled = !roomLight.enabled);
    }

    GameObject Cube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = material;
        return obj;
    }

    void BuildPlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0.15f, -3.8f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.75f;
        cc.radius = 0.28f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        GameObject cameraObject = new GameObject("Player Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        cameraObject.transform.localRotation = Quaternion.identity;
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        PlayerController controller = player.AddComponent<PlayerController>();
        controller.cameraPivot = cameraObject.transform;
        cameraObject.AddComponent<FlashlightController>();
    }

    void BuildBalcony()
    {
        Cube("Balcony floor", new Vector3(4.7f, -0.02f, 6.25f), new Vector3(3.0f, 0.18f, 2.5f), floorMat);
        Cube("Balcony left rail", new Vector3(3.25f, 0.55f, 6.25f), new Vector3(0.12f, 1.1f, 2.5f), darkMat);
        Cube("Balcony right rail", new Vector3(6.15f, 0.55f, 6.25f), new Vector3(0.12f, 1.1f, 2.5f), darkMat);
        Cube("Balcony front rail", new Vector3(4.7f, 0.55f, 7.45f), new Vector3(3.0f, 1.1f, 0.12f), darkMat);
        GameObject balconyDoor = Cube("Balcony door", new Vector3(3.85f, 1.1f, 5.02f), new Vector3(0.9f, 2.1f, 0.1f), woodMat);
        balconyDoor.AddComponent<ApartmentDoor>();
        Cube("Balcony table", new Vector3(5.35f, 0.55f, 6.75f), new Vector3(0.9f, 0.12f, 0.7f), woodMat);
        // A distant observer silhouette, visible through the balcony opening.
        GameObject observer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        observer.name = "Distant watcher";
        observer.transform.position = new Vector3(4.8f, 1.0f, 13.5f);
        observer.transform.localScale = new Vector3(0.55f, 1.0f, 0.55f);
        observer.GetComponent<Renderer>().material = darkMat;
    }

    void BuildHidingSpots()
    {
        BuildHideSpot("Шкаф", new Vector3(3.1f, 1.0f, 1.2f), new Vector3(3.1f, 0.9f, 0.2f), true);
        BuildHideSpot("Под кроватью", new Vector3(-3.9f, 0.25f, -2.6f), new Vector3(-3.9f, 0.25f, -2.0f), false);
        BuildHideSpot("Ванная", new Vector3(4.9f, 1.0f, -0.2f), new Vector3(4.3f, 0.2f, -0.2f), false);
    }

    void BuildHideSpot(string label, Vector3 position, Vector3 hidePosition, bool safe)
    {
        GameObject spot = Cube(label, position, new Vector3(0.85f, 1.9f, 0.55f), woodMat);
        HidingSpot hiding = spot.AddComponent<HidingSpot>();
        hiding.spotName = label;
        hiding.safeFromIntruder = safe;
        GameObject anchor = new GameObject(label + " hide position");
        anchor.transform.position = hidePosition;
        hiding.hidePosition = anchor.transform;
    }

    void BuildWindowsAndFuse()
    {
        GameObject livingWindow = Cube("Living room window", new Vector3(-3.8f, 1.8f, 4.86f), new Vector3(2.0f, 1.2f, 0.08f), whiteMat);
        livingWindow.AddComponent<WindowInteractable>();
        GameObject kitchenWindow = Cube("Kitchen window", new Vector3(4.0f, 1.8f, -4.86f), new Vector3(1.6f, 1.2f, 0.08f), whiteMat);
        kitchenWindow.AddComponent<WindowInteractable>();
        GameObject fuse = Cube("Apartment fuse box", new Vector3(1.2f, 1.45f, -4.65f), new Vector3(0.45f, 0.65f, 0.12f), darkMat);
        fuse.AddComponent<PowerFuseBox>();
    }

    void BuildMandarins()
    {
        Vector3[] places =
        {
            new Vector3(-4.8f, 0.35f, 0.7f), new Vector3(-3.8f, 0.35f, 1.8f),
            new Vector3(3.7f, 0.35f, 2.4f), new Vector3(4.8f, 0.35f, -2.2f),
            new Vector3(-4.5f, 0.35f, -3.4f), new Vector3(0.8f, 0.35f, -3.8f)
        };
        for (int i = 0; i < places.Length; i++)
        {
            GameObject fruit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fruit.name = "Secret mandarin " + (i + 1);
            fruit.transform.position = places[i];
            fruit.transform.localScale = Vector3.one * 0.22f;
            fruit.GetComponent<Renderer>().material = redMat;
            fruit.AddComponent<MandarinCollectible>();
        }
    }

    void BuildIntruder()
    {
        GameObject intruder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        intruder.name = "Hooded intruder";
        intruder.transform.position = new Vector3(0f, 1f, 4.2f);
        intruder.transform.localScale = new Vector3(0.65f, 1.0f, 0.65f);
        intruder.GetComponent<Renderer>().material = darkMat;
        IntruderAI ai = intruder.AddComponent<IntruderAI>();
        ai.patrolPoints = new Transform[2];
        GameObject pointA = new GameObject("Intruder patrol A");
        pointA.transform.position = new Vector3(-4f, 1f, 2f);
        GameObject pointB = new GameObject("Intruder patrol B");
        pointB.transform.position = new Vector3(4f, 1f, -2f);
        ai.patrolPoints[0] = pointA.transform;
        ai.patrolPoints[1] = pointB.transform;
    }


    void BuildEscapeRoute()
    {
        Cube("Snowy escape path", new Vector3(0f, -0.08f, -8.0f), new Vector3(5.5f, 0.12f, 7.0f), whiteMat);
        Cube("Street curb", new Vector3(0f, -0.02f, -11.5f), new Vector3(9f, 0.2f, 0.35f), darkMat);
        GameObject bike = Cube("Alfa RM3 motorcycle", new Vector3(0f, 0.55f, -9.0f), new Vector3(0.65f, 0.55f, 1.65f), darkMat);
        bike.AddComponent<FinalEscape>();
        GameObject frontWheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        frontWheel.name = "Alfa front wheel";
        frontWheel.transform.position = new Vector3(0f, 0.32f, -9.75f);
        frontWheel.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        frontWheel.transform.localScale = new Vector3(0.55f, 0.16f, 0.55f);
        frontWheel.GetComponent<Renderer>().material = darkMat;
        GameObject rearWheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rearWheel.name = "Alfa rear wheel";
        rearWheel.transform.position = new Vector3(0f, 0.32f, -8.25f);
        rearWheel.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        rearWheel.transform.localScale = new Vector3(0.55f, 0.16f, 0.55f);
        rearWheel.GetComponent<Renderer>().material = darkMat;
        Cube("Street lamp post", new Vector3(-3.2f, 2.0f, -9.0f), new Vector3(0.12f, 4f, 0.12f), darkMat);
        GameObject lamp = new GameObject("Street lamp glow");
        Light glow = lamp.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(0.72f, 0.82f, 1f);
        glow.intensity = 1.2f;
        glow.range = 8f;
        lamp.transform.position = new Vector3(-3.2f, 3.8f, -9f);
    }

}
