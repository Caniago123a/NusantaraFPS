using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileHUDBuilder : MonoBehaviour
{
    [SerializeField] private PlayerMobileController player;
    [SerializeField] private PlayerWeapon weapon;

    private void Start()
    {
        if (player == null) player = FindObjectOfType<PlayerMobileController>();
        if (weapon == null) weapon = FindObjectOfType<PlayerWeapon>();
        Build();
    }

    public void Build()
    {
        if (player == null) return;
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObject = new GameObject("Mobile HUD", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform safeAreaRoot = new GameObject("Safe Area HUD", typeof(RectTransform)).GetComponent<RectTransform>();
        safeAreaRoot.SetParent(canvasObject.transform, false);
        safeAreaRoot.anchorMin = Vector2.zero;
        safeAreaRoot.anchorMax = Vector2.one;
        safeAreaRoot.offsetMin = Vector2.zero;
        safeAreaRoot.offsetMax = Vector2.zero;
        safeAreaRoot.gameObject.AddComponent<MobileSafeArea>();

        RectTransform joystickRect = CreatePanel(safeAreaRoot, "Movement Joystick",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(220f, 220f),
            new Vector2(150f, 145f), new Color(0.1f, 0.1f, 0.1f, 0.38f));
        Image joystickImage = joystickRect.GetComponent<Image>();
        MobileJoystick joystick = joystickRect.gameObject.AddComponent<MobileJoystick>();
        RectTransform handle = CreatePanel(joystickRect, "Joystick Handle",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(90f, 90f),
            Vector2.zero, new Color(0.85f, 0.85f, 0.85f, 0.65f));
        joystick.Configure(joystickRect, handle);
        joystick.SetValueChangedListener(player.SetMoveInput);

        RectTransform lookRect = CreatePanel(safeAreaRoot, "Look Touch Area",
            new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero,
            Vector2.zero, new Color(1f, 1f, 1f, 0.001f));
        MobileLookArea look = lookRect.gameObject.AddComponent<MobileLookArea>();
        look.Configure(player);

        RectTransform jumpRect = CreatePanel(safeAreaRoot, "JUMP",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(130f, 130f),
            new Vector2(-350f, 150f), new Color(0.12f, 0.42f, 0.72f, 0.88f));
        Button jumpButton = jumpRect.gameObject.AddComponent<Button>();
        jumpButton.targetGraphic = jumpRect.GetComponent<Image>();
        jumpButton.onClick.AddListener(player.RequestJump);
        CreateLabel(jumpRect, "LOMPAT", Vector2.zero, new Vector2(120f, 60f), TextAnchor.MiddleCenter);
        jumpRect.SetAsLastSibling();

        RectTransform fireRect = CreatePanel(safeAreaRoot, "FIRE",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(160f, 160f),
            new Vector2(-150f, 150f), new Color(0.75f, 0.16f, 0.12f, 0.85f));
        Button fireButton = fireRect.gameObject.AddComponent<Button>();
        MobileFireButton fire = fireRect.gameObject.AddComponent<MobileFireButton>();
        fire.Configure(weapon);
        fireButton.targetGraphic = fireRect.GetComponent<Image>();
        fireButton.onClick.AddListener(fire.Fire);
        fireRect.SetAsLastSibling();
        BuildMatchScoreboard(safeAreaRoot);
    }

    private void BuildMatchScoreboard(Transform canvasRoot)
    {
        TeamDeathmatchManager manager = FindObjectOfType<TeamDeathmatchManager>();
        if (manager == null) return;

        RectTransform panel = CreatePanel(canvasRoot, "Match Scoreboard",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(620f, 90f),
            new Vector2(0f, -65f), new Color(0f, 0f, 0f, 0.48f));
        Text blue = CreateLabel(panel, "GARUDA  0", new Vector2(-190f, 0f), new Vector2(180f, 65f), TextAnchor.MiddleCenter);
        Text timer = CreateLabel(panel, "05:00", Vector2.zero, new Vector2(150f, 65f), TextAnchor.MiddleCenter);
        Text red = CreateLabel(panel, "RAJAWALI  0", new Vector2(190f, 0f), new Vector2(180f, 65f), TextAnchor.MiddleCenter);
        Text result = CreateLabel(panel, "", new Vector2(0f, -55f), new Vector2(420f, 45f), TextAnchor.MiddleCenter);
        Text localStats = CreateLabel(panel, "K 0    D 0    A 0",
            new Vector2(0f, -95f), new Vector2(420f, 40f), TextAnchor.MiddleCenter);
        localStats.fontSize = 24;

        // Full-screen overlay stays hidden until the local match ends.
        RectTransform overlay = CreatePanel(canvasRoot, "Match Result Overlay",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            new Color(0f, 0f, 0f, 0.82f));
        Text headline = CreateLabel(overlay, "PERTANDINGAN SELESAI",
            new Vector2(0f, 90f), new Vector2(900f, 110f), TextAnchor.MiddleCenter);
        headline.fontSize = 58;
        Text finalScore = CreateLabel(overlay, "GARUDA  0  -  0  RAJAWALI",
            new Vector2(0f, -15f), new Vector2(900f, 90f), TextAnchor.MiddleCenter);
        finalScore.fontSize = 42;
        Text note = CreateLabel(overlay, "HASIL AKHIR",
            new Vector2(0f, -105f), new Vector2(600f, 60f), TextAnchor.MiddleCenter);
        note.fontSize = 28;
        Text resultStats = CreateLabel(overlay, "STATISTIKMU   KILL 0   DEATH 0   ASSIST 0",
            new Vector2(0f, -190f), new Vector2(1000f, 70f), TextAnchor.MiddleCenter);
        resultStats.fontSize = 30;
        overlay.SetAsLastSibling();
        overlay.gameObject.SetActive(false);

        MatchHUD matchHud = canvasRoot.gameObject.AddComponent<MatchHUD>();
        TeamIdentity localIdentity = player != null ? player.GetComponentInParent<TeamIdentity>() : null;
        matchHud.Configure(manager, blue, red, timer, headline, finalScore, overlay.gameObject,
            localIdentity, localStats, resultStats);
    }

    private Text CreateLabel(Transform parent, string label, Vector2 position, Vector2 size, TextAnchor alignment)
    {
        GameObject labelObject = new GameObject(label + " Label", typeof(RectTransform));
        labelObject.transform.SetParent(parent, false);
        RectTransform rect = labelObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        Text text = labelObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 34;
        text.alignment = alignment;
        text.color = Color.white;
        text.text = label;
        text.raycastTarget = false;
        return text;
    }

    private RectTransform CreatePanel(Transform parent, string objectName, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 size, Vector2 position, Color color)
    {
        GameObject item = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        item.transform.SetParent(parent, false);
        RectTransform rect = item.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        Image image = item.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return rect;
    }
}
