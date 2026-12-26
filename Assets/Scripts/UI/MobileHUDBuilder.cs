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

        RectTransform joystickRect = CreatePanel(canvasObject.transform, "Movement Joystick",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(220f, 220f),
            new Vector2(150f, 145f), new Color(0.1f, 0.1f, 0.1f, 0.38f));
        Image joystickImage = joystickRect.GetComponent<Image>();
        MobileJoystick joystick = joystickRect.gameObject.AddComponent<MobileJoystick>();
        RectTransform handle = CreatePanel(joystickRect, "Joystick Handle",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(90f, 90f),
            Vector2.zero, new Color(0.85f, 0.85f, 0.85f, 0.65f));
        joystick.Configure(joystickRect, handle);
        joystick.SetValueChangedListener(player.SetMoveInput);

        RectTransform lookRect = CreatePanel(canvasObject.transform, "Look Touch Area",
            new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero,
            Vector2.zero, new Color(1f, 1f, 1f, 0.001f));
        MobileLookArea look = lookRect.gameObject.AddComponent<MobileLookArea>();
        look.Configure(player);

        RectTransform fireRect = CreatePanel(canvasObject.transform, "FIRE",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(160f, 160f),
            new Vector2(-150f, 150f), new Color(0.75f, 0.16f, 0.12f, 0.85f));
        Button fireButton = fireRect.gameObject.AddComponent<Button>();
        MobileFireButton fire = fireRect.gameObject.AddComponent<MobileFireButton>();
        fire.Configure(weapon);
        fireButton.targetGraphic = fireRect.GetComponent<Image>();
        fireButton.onClick.AddListener(fire.Fire);
        fireRect.SetAsLastSibling();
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
