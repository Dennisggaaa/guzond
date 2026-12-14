using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Guzond
{
    public sealed class GuzondBootstrap : MonoBehaviour
    {
        private Font font;
        private Canvas canvas;
        private GameObject page;

        private static readonly Color Background = new Color(0.025f, 0.035f, 0.055f, 1f);
        private static readonly Color Panel = new Color(0.055f, 0.075f, 0.105f, 0.96f);
        private static readonly Color Accent = new Color(0.20f, 0.88f, 0.82f, 1f);
        private static readonly Color Muted = new Color(0.58f, 0.66f, 0.73f, 1f);

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;

            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                Debug.LogError("GUZOND: Unity runtime font could not be loaded. UI initialization was stopped.");
                enabled = false;
                return;
            }

            EnsureEventSystem();
            BuildCanvas();
            ShowMainMenu();
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;

            var eventSystem = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(StandaloneInputModule));
            DontDestroyOnLoad(eventSystem);
        }

        private void BuildCanvas()
        {
            var root = new GameObject(
                "GUZOND_UI",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;

            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
        }

        private void ClearPage()
        {
            if (page != null)
            {
                Destroy(page);
            }

            // RectTransform is required by Stretch; a plain GameObject has no RectTransform.
            page = new GameObject("Page", typeof(RectTransform));
            page.transform.SetParent(canvas.transform, false);
            Stretch(page.GetComponent<RectTransform>());

            var image = page.AddComponent<Image>();
            image.color = Background;
            image.raycastTarget = true;
        }

        private void ShowMainMenu()
        {
            ClearPage();
            AddText("GUZOND", 88, Accent, new Vector2(0.5f, 0.72f), new Vector2(0.9f, 0.1f));
            AddText("ROOMS, REBUILT", 25, Muted, new Vector2(0.5f, 0.665f), new Vector2(0.9f, 0.04f));
            AddText("Capture the space around you.\nStep inside your reconstruction.", 29, Color.white,
                new Vector2(0.5f, 0.55f), new Vector2(0.85f, 0.1f));
            AddButton("START SCAN", new Vector2(0.5f, 0.34f), StartScan);
            AddButton("SETTINGS", new Vector2(0.5f, 0.245f), ShowSettings, true);
            AddText("EARLY ACCESS  •  MOBILE", 18, Muted, new Vector2(0.5f, 0.08f), new Vector2(0.9f, 0.035f));
        }

        private void ShowSettings()
        {
            ClearPage();
            AddText("SETTINGS", 58, Accent, new Vector2(0.5f, 0.78f), new Vector2(0.9f, 0.08f));
            AddText("Graphics and scan quality controls\nwill appear here as device support is added.",
                26, Muted, new Vector2(0.5f, 0.55f), new Vector2(0.84f, 0.15f));
            AddButton("BACK", new Vector2(0.5f, 0.2f), ShowMainMenu, true);
        }

        private void StartScan()
        {
            ClearPage();
            AddText("ROOM SCAN", 54, Accent, new Vector2(0.5f, 0.91f), new Vector2(0.9f, 0.07f));
            AddText("Move slowly. Keep the camera steady.\nCover walls, floor, ceiling and objects.",
                25, Color.white, new Vector2(0.5f, 0.79f), new Vector2(0.86f, 0.1f));
            AddText("AR CAMERA SESSION", 22, Muted, new Vector2(0.5f, 0.52f), new Vector2(0.9f, 0.05f));
            AddText("The reconstruction view is being integrated.\nThis first milestone establishes the app shell;\nit does not yet claim to produce a room mesh.",
                23, Muted, new Vector2(0.5f, 0.42f), new Vector2(0.86f, 0.16f));
            AddButton("END SCAN", new Vector2(0.5f, 0.2f), ShowScanReview);
            AddButton("CANCEL", new Vector2(0.5f, 0.105f), ShowMainMenu, true);
        }

        private void ShowScanReview()
        {
            ClearPage();
            AddText("SCAN REVIEW", 54, Accent, new Vector2(0.5f, 0.83f), new Vector2(0.9f, 0.07f));
            AddText("For a better reconstruction, make another pass\nclose to small objects and hard-to-see surfaces.",
                26, Color.white, new Vector2(0.5f, 0.65f), new Vector2(0.86f, 0.13f));
            AddButton("SCAN DETAILS AGAIN", new Vector2(0.5f, 0.39f), StartScan, true);
            AddButton("ENTER ROOM", new Vector2(0.5f, 0.28f), ShowPrototypeNotice);
        }

        private void ShowPrototypeNotice()
        {
            ClearPage();
            AddText("ROOM MODE", 54, Accent, new Vector2(0.5f, 0.75f), new Vector2(0.9f, 0.07f));
            AddText("First-person movement, scanned-mesh collision,\nand Blender NPC navigation are the next gameplay milestone.",
                25, Color.white, new Vector2(0.5f, 0.56f), new Vector2(0.86f, 0.16f));
            AddButton("BACK TO MENU", new Vector2(0.5f, 0.2f), ShowMainMenu, true);
        }

        private void AddText(string value, int size, Color color, Vector2 anchor, Vector2 dimensions)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(page.transform, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(dimensions.x * 1080f, dimensions.y * 1920f);
            rect.anchoredPosition = Vector2.zero;

            var text = go.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
        }

        private void AddButton(string label, Vector2 anchor, UnityEngine.Events.UnityAction action, bool secondary = false)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(page.transform, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(790, 118);
            rect.anchoredPosition = Vector2.zero;

            var image = go.GetComponent<Image>();
            image.color = secondary ? Panel : Accent;

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);

            var caption = new GameObject("Label", typeof(RectTransform), typeof(Text));
            caption.transform.SetParent(go.transform, false);
            Stretch(caption.GetComponent<RectTransform>());

            var text = caption.GetComponent<Text>();
            text.font = font;
            text.text = label;
            text.fontSize = 30;
            text.fontStyle = FontStyle.Bold;
            text.color = secondary ? Color.white : Background;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
        }

        private static void Stretch(RectTransform rect)
        {
            if (rect == null)
            {
                Debug.LogError("GUZOND: Stretch received a missing RectTransform.");
                return;
            }

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
