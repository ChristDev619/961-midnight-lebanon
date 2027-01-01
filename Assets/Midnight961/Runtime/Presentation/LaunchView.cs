using Midnight961.Flow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Midnight961.Presentation
{
    public sealed class LaunchView : MonoBehaviour
    {
        private static readonly Color Gold = new Color32(255, 177, 67, 255);
        private static readonly Color Ink = new Color32(6, 14, 26, 255);
        private static readonly Color Pearl = new Color32(245, 245, 239, 255);
        private LaunchSession session;
        private RectTransform canvas, panel, title, details;
        private Font font;
        private Text readout, caption;
        private Rect lastArea;
        private Vector2Int lastSize;
        private float elapsed;
        private int frames;

        public Button CheckButton { get; private set; }

        public void Initialize(LaunchSession state, Texture2D background)
        {
            session = state;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            canvas = new GameObject("961 Launch", typeof(RectTransform), typeof(Canvas),
                typeof(GraphicRaycaster)).GetComponent<RectTransform>();
            var screen = canvas.GetComponent<Canvas>();
            screen.renderMode = RenderMode.ScreenSpaceCamera;
            screen.worldCamera = GetComponent<Camera>();
            screen.planeDistance = 1;

            var image = Create<RawImage>(canvas, "Jounieh, Lebanon");
            image.texture = background;
            var fit = image.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = (float)background.width / background.height;

            panel = Block(canvas, "Safe area");
            title = Block(panel, "Title");
            details = Block(panel, "Diagnostics");
            var mark = Create<CoastMark>(title, "961");
            mark.color = Pearl;
            Place(mark.rectTransform, 0, 52, 401, 180);
            Label(title, "MIDNIGHT", 0, 237, 84, Pearl, FontStyle.BoldAndItalic);
            Label(title, "L  E  B  A  N  O  N", 6, 338, 36, Gold, FontStyle.Bold);
            Label(title, "JOUNIEH     /     SOUTHBOUND", 6, 443, 23, Pearl, FontStyle.Bold);
            Label(details, "DEVICE CHECK", 4, 46, 45, Gold, FontStyle.Bold);
            readout = Label(details, "", 6, 136, 30, Pearl, FontStyle.Normal);
            readout.lineSpacing = 1.35f;
            readout.rectTransform.sizeDelta = new Vector2(590, 370);
            details.gameObject.SetActive(false);

            var face = Create<Image>(panel, "Device check");
            Place(face.rectTransform, 6, 514, 360, 90);
            face.color = Gold;
            face.raycastTarget = true;
            CheckButton = face.gameObject.AddComponent<Button>();
            CheckButton.targetGraphic = face;
            CheckButton.onClick.AddListener(Toggle);
            caption = Label(face.rectTransform, "DEVICE CHECK    +", 0, 0, 27, Ink, FontStyle.Bold);
            caption.alignment = TextAnchor.MiddleCenter;
            caption.rectTransform.sizeDelta = face.rectTransform.sizeDelta;
            Layout();

            var events = new GameObject("Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(transform, false);
            events.GetComponent<InputSystemUIInputModule>().deselectOnBackgroundClick = false;
            events.GetComponent<EventSystem>().firstSelectedGameObject = CheckButton.gameObject;
        }

        private void Toggle()
        {
            if (session.Suspended) return;
            session.ToggleDiagnostics();
            details.gameObject.SetActive(session.DiagnosticsOpen);
            title.gameObject.SetActive(!session.DiagnosticsOpen);
            caption.text = session.DiagnosticsOpen ? "BACK TO TITLE    -" : "DEVICE CHECK    +";
            if (session.DiagnosticsOpen) RefreshStats();
        }

        private void Update()
        {
            if (!canvas || session == null) return;
            Layout();
            if (session.Suspended || !session.DiagnosticsOpen)
            {
                elapsed = 0;
                frames = 0;
                return;
            }

            var screen = Touchscreen.current;
            int contacts = 0;
            if (screen != null)
                foreach (var touch in screen.touches)
                    if (touch.press.isPressed) contacts++;
            session.ObserveTouches(contacts);
            frames++;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= 0.5f) RefreshStats();
        }

        private void RefreshStats()
        {
            var fps = elapsed > 0 ? Mathf.RoundToInt(frames / elapsed).ToString() : "...";
            var pipeline = GraphicsSettings.currentRenderPipeline;
            var renderer = pipeline ? pipeline.name : "Built-in";
            readout.text = $"{Screen.width} x {Screen.height}  /  {SystemInfo.graphicsDeviceType}\n" +
                $"Safe area   {lastArea.width:0} x {lastArea.height:0}\n" +
                $"Render   {renderer}\nFrames   {fps} fps   /   {session.TargetFps} target\n" +
                $"Peak touches   {session.PeakTouches}\nResumes   {session.Resumes}";
            frames = 0;
            elapsed = 0;
        }

        private void Layout()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size.x <= 0 || size.y <= 0) return;
            var safe = Screen.safeArea;
            if (safe.width <= 0 || safe.height <= 0) safe = new Rect(0, 0, size.x, size.y);
            if (lastSize == size && lastArea == safe) return;
            lastSize = size;
            lastArea = safe;
            var scale = Mathf.Min(safe.width / 1600f, safe.height / 820f);
            panel.localScale = new Vector3(scale, scale, 1);
            panel.anchoredPosition = new Vector2(safe.xMin + 78 * scale, safe.center.y - size.y + 326 * scale);
        }

        private static RectTransform Block(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            Place(rect, 0, 0, 600, 652);
            return rect;
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        private static T Create<T>(Transform parent, string name) where T : Graphic
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            node.transform.SetParent(parent, false);
            var graphic = node.AddComponent<T>();
            graphic.raycastTarget = false;
            return graphic;
        }

        private Text Label(Transform parent, string value, float x, float y, int size, Color color, FontStyle style)
        {
            var label = Create<Text>(parent, value.Length > 0 ? value : "Device readings");
            label.font = font;
            label.fontSize = size;
            label.fontStyle = style;
            label.color = color;
            label.text = value;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            Place(label.rectTransform, x, y, 540, size * 1.5f);
            return label;
        }

        private void OnDestroy()
        {
            if (canvas) Destroy(canvas.gameObject);
        }
    }
}
