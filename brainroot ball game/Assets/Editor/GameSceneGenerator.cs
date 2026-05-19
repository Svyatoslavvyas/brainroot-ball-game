using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Автоматический скрипт для создания полной игровой сцены
/// Rolling Ball Game с готовыми объектами и настройками
/// </summary>
public class GameSceneGenerator : MonoBehaviour
{
    [MenuItem("Tools/Generate Rolling Ball Game Scene")]
    public static void GenerateCompleteScene()
    {
        Debug.Log("🎮 Начинаю создание полной игровой сцены...");

        // Создаем новую сцену
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Создаем основные объекты
        CreatePlayer();
        CreateGround();
        CreateCoins();
        CreateHazards();
        CreateAccelerators();
        CreateUI();
        CreateGameManager();
        CreateLevelFinish();

        // Сохраняем сцену
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GeneratedGameScene.unity");

        Debug.Log("✅ Сцена успешно создана! Путь: Assets/Scenes/GeneratedGameScene.unity");
    }

    static void CreatePlayer()
    {
        Debug.Log("Creating Player...");

        GameObject player = new GameObject("Player");
        player.tag = "Player";

        // Rigidbody
        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.drag = 0.05f;
        rb.angularDrag = 0.05f;
        rb.constraints = RigidbodyConstraints.FreezeRotationZ;

        // SphereCollider
        SphereCollider sphere = player.AddComponent<SphereCollider>();
        sphere.radius = 0.5f;
        sphere.isTrigger = false;

        // Материал
        Renderer rend = player.GetComponent<Renderer>();
        rend.material.color = Color.white;

        // Скрипты
        player.AddComponent<PlayerController>();
        player.AddComponent<JumpController>();
        player.AddComponent<PlayerHealth>();

        // Позиция
        player.transform.position = new Vector3(0, 2, 0);

        Debug.Log("✓ Player создан");
    }

    static void CreateGround()
    {
        Debug.Log("Creating Ground...");

        // Главная платформа
        GameObject ground = new GameObject("Ground");
        ground.transform.position = new Vector3(0, 0, 0);

        GameObject groundCube = new GameObject("Main");
        groundCube.transform.parent = ground.transform;
        groundCube.transform.localPosition = Vector3.zero;

        MeshFilter mf = groundCube.AddComponent<MeshFilter>();
        mf.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        MeshCollider mc = groundCube.AddComponent<MeshCollider>();
        mc.isTrigger = false;

        Renderer rend = groundCube.AddComponent<MeshRenderer>();
        Material groundMat = new Material(Shader.Find("Standard"));
        groundMat.color = new Color(0.5f, 0.5f, 0.5f);
        rend.material = groundMat;

        groundCube.transform.localScale = new Vector3(20, 1, 20);

        // Платформа 1
        CreatePlatform(new Vector3(5, 1.5f, 5), new Vector3(3, 1, 2), "Platform_1");

        // Платформа 2
        CreatePlatform(new Vector3(10, 2.5f, 8), new Vector3(3, 1, 2), "Platform_2");

        // Платформа 3
        CreatePlatform(new Vector3(15, 3.5f, 10), new Vector3(3, 1, 2), "Platform_3");

        Debug.Log("✓ Ground создан");
    }

    static void CreatePlatform(Vector3 position, Vector3 scale, string name)
    {
        GameObject platform = new GameObject(name);
        platform.transform.position = position;

        MeshFilter mf = platform.AddComponent<MeshFilter>();
        mf.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        MeshCollider mc = platform.AddComponent<MeshCollider>();

        Renderer rend = platform.AddComponent<MeshRenderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.7f, 0.7f, 0.9f);
        rend.material = mat;

        platform.transform.localScale = scale;
    }

    static void CreateCoins()
    {
        Debug.Log("Creating Coins...");

        Vector3[] positions = new Vector3[]
        {
            new Vector3(2, 2, 2),
            new Vector3(4, 2, 4),
            new Vector3(6, 2.5f, 3),
            new Vector3(8, 3, 5),
            new Vector3(10, 3.5f, 7),
            new Vector3(12, 4, 8),
            new Vector3(14, 4.5f, 10),
            new Vector3(16, 5, 9),
            new Vector3(18, 5.5f, 11),
            new Vector3(20, 6, 12)
        };

        Material coinMat = new Material(Shader.Find("Standard"));
        coinMat.color = new Color(1f, 0.84f, 0f); // Золотой

        foreach (Vector3 pos in positions)
        {
            GameObject coin = new GameObject("Coin");
            coin.transform.position = pos;

            MeshFilter mf = coin.AddComponent<MeshFilter>();
            mf.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");

            SphereCollider sc = coin.AddComponent<SphereCollider>();
            sc.isTrigger = true;

            Renderer rend = coin.AddComponent<MeshRenderer>();
            rend.material = coinMat;

            coin.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            coin.AddComponent<CoinPickup>();
        }

        Debug.Log("✓ 10 монет создано");
    }

    static void CreateHazards()
    {
        Debug.Log("Creating Hazards...");

        // Лава
        GameObject lava = new GameObject("Lava");
        lava.transform.position = new Vector3(7, 0.3f, 0);

        MeshFilter lavaMF = lava.AddComponent<MeshFilter>();
        lavaMF.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        BoxCollider lavaBC = lava.AddComponent<BoxCollider>();
        lavaBC.isTrigger = true;

        Renderer lavaRend = lava.AddComponent<MeshRenderer>();
        Material lavaMat = new Material(Shader.Find("Standard"));
        lavaMat.color = new Color(1f, 0.2f, 0f); // Красная лава
        lavaRend.material = lavaMat;

        lava.transform.localScale = new Vector3(5, 0.5f, 20);

        LavaHazard lavaScript = lava.AddComponent<LavaHazard>();
        lavaScript.damageAmount = 50;

        // Шипы
        GameObject spikes = new GameObject("Spikes");
        spikes.transform.position = new Vector3(12, 1, -3);

        MeshFilter spikesMF = spikes.AddComponent<MeshFilter>();
        spikesMF.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        BoxCollider spikesBC = spikes.AddComponent<BoxCollider>();
        spikesBC.isTrigger = true;

        Renderer spikesRend = spikes.AddComponent<MeshRenderer>();
        Material spikesMat = new Material(Shader.Find("Standard"));
        spikesMat.color = new Color(0.2f, 0.2f, 0.2f); // Темно-серый
        spikesRend.material = spikesMat;

        spikes.transform.localScale = new Vector3(3, 1, 2);

        SpikeHazard spikesScript = spikes.AddComponent<SpikeHazard>();
        spikesScript.damageAmount = 100;

        Debug.Log("✓ Опасности созданы");
    }

    static void CreateAccelerators()
    {
        Debug.Log("Creating Accelerators...");

        // Рампа
        GameObject ramp = new GameObject("Ramp");
        ramp.transform.position = new Vector3(10, 1.5f, 2);
        ramp.transform.rotation = Quaternion.Euler(25, 0, 0);

        MeshFilter rampMF = ramp.AddComponent<MeshFilter>();
        rampMF.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        BoxCollider rampBC = ramp.AddComponent<BoxCollider>();
        rampBC.isTrigger = true;

        Renderer rampRend = ramp.AddComponent<MeshRenderer>();
        Material rampMat = new Material(Shader.Find("Standard"));
        rampMat.color = new Color(0f, 1f, 0f); // Зеленый ускоритель
        rampRend.material = rampMat;

        ramp.transform.localScale = new Vector3(3, 1, 4);

        RampAccelerator rampScript = ramp.AddComponent<RampAccelerator>();
        rampScript.accelerationForce = 50;
        rampScript.accelerationDirection = new Vector3(0, 0.5f, 1).normalized;

        // Boost Pad
        GameObject boostPad = new GameObject("BoostPad");
        boostPad.transform.position = new Vector3(18, 2, 5);

        MeshFilter boostMF = boostPad.AddComponent<MeshFilter>();
        boostMF.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        BoxCollider boostBC = boostPad.AddComponent<BoxCollider>();
        boostBC.isTrigger = true;

        Renderer boostRend = boostPad.AddComponent<MeshRenderer>();
        Material boostMat = new Material(Shader.Find("Standard"));
        boostMat.color = new Color(0f, 1f, 1f); // Голубой boost
        boostRend.material = boostMat;

        boostPad.transform.localScale = new Vector3(2, 0.5f, 2);

        BoostPad boostScript = boostPad.AddComponent<BoostPad>();
        boostScript.boostForce = 80;

        Debug.Log("✓ Ускорители созданы");
    }

    static void CreateUI()
    {
        Debug.Log("Creating UI...");

        // Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler canvasScaler = canvasObj.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

        // Coin Text
        GameObject coinTextObj = new GameObject("CoinText");
        coinTextObj.transform.parent = canvasObj.transform;
        coinTextObj.transform.localPosition = new Vector3(-650, 300, 0);

        Text coinText = coinTextObj.AddComponent<Text>();
        coinText.text = "Coins: 0/10";
        coinText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        coinText.fontSize = 30;
        coinText.fontStyle = FontStyle.Bold;

        RectTransform coinRect = coinTextObj.GetComponent<RectTransform>();
        coinRect.sizeDelta = new Vector2(300, 100);

        // Timer Text
        GameObject timerTextObj = new GameObject("TimerText");
        timerTextObj.transform.parent = canvasObj.transform;
        timerTextObj.transform.localPosition = new Vector3(0, 300, 0);

        Text timerText = timerTextObj.AddComponent<Text>();
        timerText.text = "Time: 00:00:00";
        timerText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        timerText.fontSize = 30;
        timerText.fontStyle = FontStyle.Bold;
        timerText.alignment = TextAnchor.UpperCenter;

        RectTransform timerRect = timerTextObj.GetComponent<RectTransform>();
        timerRect.sizeDelta = new Vector2(300, 100);

        // Health Text
        GameObject healthTextObj = new GameObject("HealthText");
        healthTextObj.transform.parent = canvasObj.transform;
        healthTextObj.transform.localPosition = new Vector3(650, 300, 0);

        Text healthText = healthTextObj.AddComponent<Text>();
        healthText.text = "HP: 100/100";
        healthText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        healthText.fontSize = 30;
        healthText.fontStyle = FontStyle.Bold;
        healthText.alignment = TextAnchor.UpperRight;

        RectTransform healthRect = healthTextObj.GetComponent<RectTransform>();
        healthRect.sizeDelta = new Vector2(300, 100);

        // Level Complete Text
        GameObject completeTextObj = new GameObject("LevelCompleteText");
        completeTextObj.transform.parent = canvasObj.transform;
        completeTextObj.transform.localPosition = Vector3.zero;

        Text completeText = completeTextObj.AddComponent<Text>();
        completeText.text = "";
        completeText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        completeText.fontSize = 40;
        completeText.fontStyle = FontStyle.Bold;
        completeText.alignment = TextAnchor.MiddleCenter;

        RectTransform completeRect = completeTextObj.GetComponent<RectTransform>();
        completeRect.sizeDelta = new Vector2(800, 400);

        // Health Bar (Slider)
        GameObject sliderObj = new GameObject("HealthBar");
        sliderObj.transform.parent = canvasObj.transform;
        sliderObj.transform.localPosition = new Vector3(650, -250, 0);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 100;
        slider.wholeNumbers = true;

        RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(200, 30);

        Debug.Log("✓ UI создан");
    }

    static void CreateGameManager()
    {
        Debug.Log("Creating GameManager...");

        GameObject gmObj = new GameObject("GameManager");

        GameManager gm = gmObj.AddComponent<GameManager>();

        // Найти и связать UI элементы
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            gm.coinText = canvas.transform.Find("CoinText").GetComponent<Text>();
            gm.timerText = canvas.transform.Find("TimerText").GetComponent<Text>();
            gm.levelCompleteText = canvas.transform.Find("LevelCompleteText").GetComponent<Text>();
            gm.coinsRequiredToWin = 10;
        }

        // Связать PlayerHealth
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                Canvas c = FindObjectOfType<Canvas>();
                if (c != null)
                {
                    ph.healthBar = c.transform.Find("HealthBar").GetComponent<Slider>();
                    ph.healthText = c.transform.Find("HealthText").GetComponent<Text>();
                }
            }
        }

        Debug.Log("✓ GameManager создан и настроен");
    }

    static void CreateLevelFinish()
    {
        Debug.Log("Creating Level Finish...");

        GameObject finish = new GameObject("Finish");
        finish.transform.position = new Vector3(25, 2, 15);

        MeshFilter finishMF = finish.AddComponent<MeshFilter>();
        finishMF.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        BoxCollider finishBC = finish.AddComponent<BoxCollider>();
        finishBC.isTrigger = true;

        Renderer finishRend = finish.AddComponent<MeshRenderer>();
        Material finishMat = new Material(Shader.Find("Standard"));
        finishMat.color = new Color(1f, 0.84f, 0f); // Золото для финиша
        finishRend.material = finishMat;

        finish.transform.localScale = new Vector3(3, 1, 3);

        finish.AddComponent<LevelFinish>();

        Debug.Log("✓ Финиш создан");
    }
}
