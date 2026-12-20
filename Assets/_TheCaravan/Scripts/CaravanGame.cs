using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public partial class CaravanGame : MonoBehaviour
{
    [Serializable]
    public class Illustration
    {
        public Texture2D texture;
        public Rect visible; // Normalized bounds of all imported slices together.
    }

    [SerializeField] private Illustration[] artwork;
    private readonly Dictionary<string, Illustration> illustrations = new Dictionary<string, Illustration>(StringComparer.Ordinal);
    private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    private RectTransform frame, page;
    private Font bodyFont, displayFont;
    private CaravanModel model;
    private Image saveNotice;
    private float pendingSeconds;
    private CaravanAudio sound;
    private string view, bookReturn = "counter";

    private void Awake()
    {
        foreach (var item in artwork) illustrations.Add(item.texture.name, item);
        bodyFont = Resources.Load<Font>("CaravanType/GentiumBookPlus-Regular");
        displayFont = Resources.Load<Font>("CaravanType/Almendra-Regular");
        var audioObject = new GameObject("Caravan audio");
        audioObject.transform.SetParent(transform, false);
        sound = audioObject.AddComponent<CaravanAudio>();
        var canvasObject = new GameObject("Caravan canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        frame = new GameObject("Illustrated stage", typeof(RectTransform)).GetComponent<RectTransform>();
        frame.SetParent(canvasObject.transform, false);
        frame.sizeDelta = scaler.referenceResolution;
        if (EventSystem.current == null)
            new GameObject("Desktop input", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(transform);
        Show("title");
    }

    private void Update()
    {
        if (model != null) UpdateSaveStatus();
        if (view == "brew" || view == "counter") UpdateStation();
    }

    private void UpdateSaveStatus()
    {
        model.RetrySave(Time.unscaledDeltaTime);
        if (!model.SavePending)
        {
            pendingSeconds = 0;
            if (saveNotice) Destroy(saveNotice.gameObject);
            return;
        }
        pendingSeconds += Time.unscaledDeltaTime;
        if (pendingSeconds < 1 || saveNotice) return;
        saveNotice = Panel(466, 28, 316, 71, StationPlum);
        var message = Label("Saving delayed. Keep the game open while we retry.",
            474, 31, 300, 65, 23, StationPaper, TextAnchor.MiddleCenter);
        message.transform.SetParent(saveNotice.transform, true);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) model?.Save();
    }

    private void OnApplicationQuit() => model?.Save();

    private void OnDestroy()
    {
        foreach (var sprite in sprites.Values) Destroy(sprite);
    }

    private void OpenBook()
    {
        bookReturn = view;
        sound.Play(CaravanCue.BookOpen);
        Show("book");
    }

    private void Show(string destination)
    {
        if (page != null)
        {
            page.gameObject.SetActive(false);
            Destroy(page.gameObject);
        }
        if (view != destination) sound.SetView(destination);
        view = destination;
        page = new GameObject(destination, typeof(RectTransform)).GetComponent<RectTransform>();
        page.SetParent(frame, false);
        page.anchorMin = Vector2.zero;
        page.anchorMax = Vector2.one;
        page.sizeDelta = Vector2.zero;
        switch (view)
        {
            case "title": Title(); break;
            case "credits": Credits(); break;
            case "arrival": Arrival(); break;
            case "bank": Bank(); break;
            case "book": Journal(); break;
            case "summary": Summary(); break;
            case "people": People(); break;
            case "news": Newspaper(); break;
            case "ending": EndingPage(); break;
            case "counter": Counter(); break;
            case "brew": BreweryWithLesson(); break;
            default: throw new ArgumentException("Unknown Caravan screen " + view);
        }
    }

    private RectTransform Place(string itemName, float x, float y, float w, float h)
    {
        var rect = new GameObject(itemName, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(page, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    private Image Panel(float x, float y, float w, float h, Color color)
    {
        var img = Place("Panel", x, y, w, h).gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private Image Art(string key, float x, float y, float w, float h, bool preserve = true)
        => IllustrationImage(key, x, y, w, h, preserve, false);

    private Image Cut(string key, float x, float y, float w, float h)
        => IllustrationImage(key, x, y, w, h, true, true);

    private Image IllustrationImage(string key, float x, float y, float w, float h, bool preserve, bool crop)
    {
        var img = Panel(x, y, w, h, Color.white);
        img.name = key;
        string cacheKey = (crop ? "crop/" : "full/") + key;
        if (!sprites.TryGetValue(cacheKey, out var sprite))
        {
            if (!illustrations.TryGetValue(key, out var item))
            {
                Debug.LogError("Missing illustration: " + key);
                img.enabled = false;
                return img;
            }
            var uv = crop ? item.visible : new Rect(0, 0, 1, 1);
            var tex = item.texture;
            var pixels = Rect.MinMaxRect(Mathf.Clamp(Mathf.Floor(uv.xMin * tex.width), 0, tex.width - 1),
                Mathf.Clamp(Mathf.Floor(uv.yMin * tex.height), 0, tex.height - 1),
                Mathf.Clamp(Mathf.Ceil(uv.xMax * tex.width), 1, tex.width),
                Mathf.Clamp(Mathf.Ceil(uv.yMax * tex.height), 1, tex.height));
            sprite = Sprite.Create(tex, pixels, new Vector2(.5f,.5f), 100, 0, SpriteMeshType.FullRect);
            sprites.Add(cacheKey, sprite);
        }
        img.sprite = sprite;
        img.preserveAspect = preserve;
        return img;
    }

    private Text Label(string value, float x, float y, float w, float h, int size, Color color, TextAnchor align = TextAnchor.MiddleLeft)
    {
        var label = Place("Text", x, y, w, h).gameObject.AddComponent<Text>();
        label.font = bodyFont;
        label.fontSize = size;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.resizeTextForBestFit = true;
        label.resizeTextMaxSize = size;
        label.resizeTextMinSize = Mathf.RoundToInt(size * .75f);
        label.color = color;
        label.alignment = align;
        label.text = value;
        label.supportRichText = false;
        label.raycastTarget = false;
        return label;
    }

    private Button Hitbox(string accessibleName, float x, float y, float w, float h, Action click, CaravanCue cue)
    {
        var img = Panel(x,y,w,h,Color.clear);
        img.gameObject.name = accessibleName;
        img.raycastTarget = true;
        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(() =>
        {
            sound.Play(cue);
            click();
        });
        return btn;
    }

    private Button Hotspot(string accessibleName, float x, float y, float w, float h, Action click,
        Image animatedArt = null, CaravanCue cue = CaravanCue.Click)
    {
        var btn = Hitbox(accessibleName, x, y, w, h, click, cue);
        var hover = btn.gameObject.AddComponent<CaravanHover>();
        if (animatedArt)
        {
            hover.Configure(btn, animatedArt, CaravanHover.Style.Ingredient, sound.Hover);
        }
        else
        {
            // Some buttons are already painted into a complete scene illustration.
            var mark = Panel(x + w * .25f, y + h * .85f, w * .5f, 3f, new Color(1f,.87f,.58f,.94f));
            mark.name = "Gilded underline";
            var rect = mark.rectTransform;
            rect.SetParent(btn.transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .15f);
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            hover.Configure(btn, mark, CaravanHover.Style.Underline, sound.Hover);
        }
        return btn;
    }

    private Button Button(string title, float x, float y, float w, float h, Action click, int size = 28,
        CaravanCue cue = CaravanCue.Click)
    {
        var btn = Hitbox(title, x, y, w, h, click, cue);
        var plate = Panel(x, y, w, h, new Color(.235f,.156f,.29f,.98f));
        plate.name = "Button face";
        plate.rectTransform.SetParent(btn.transform, false);
        plate.rectTransform.anchorMin = Vector2.zero;
        plate.rectTransform.anchorMax = Vector2.one;
        plate.rectTransform.pivot = new Vector2(.5f,.5f);
        plate.rectTransform.sizeDelta = Vector2.zero;
        plate.rectTransform.anchoredPosition = Vector2.zero;
        btn.targetGraphic = plate;
        var colors = btn.colors;
        colors.highlightedColor = new Color(1.25f,1.24f,1.18f);
        colors.pressedColor = new Color(.74f,.86f,.9f);
        colors.disabledColor = new Color(.68f,.61f,.66f,.7f);
        btn.colors = colors;
        var edge = plate.gameObject.AddComponent<Outline>();
        edge.effectColor = new Color(.74f,.62f,.74f,.9f);
        edge.effectDistance = new Vector2(1.6f,-1.6f);
        var text = Label(title,x+7,y,w-14,h,size,new Color(1f,.95f,.83f),TextAnchor.MiddleCenter);
        text.font = displayFont;
        text.rectTransform.SetParent(plate.transform, true);
        btn.gameObject.AddComponent<CaravanHover>().Configure(btn, plate, CaravanHover.Style.Button, sound.Hover);
        return btn;
    }
}
