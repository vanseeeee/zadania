using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the Vodolazhskyi_2027 project: imports assets, generates the UI scenes,
/// builds a Windows player and exports a Unity package.
/// Menu: Tools/Build Competition Project.
/// </summary>
public static class ProjectBuilder
{
    private const string MainMenuScene = "Assets/Scenes/UI/MainMenu.unity";
    private const string GameScene = "Assets/Scenes/Game/Game.unity";
    private const string BuildPath = "Build/Vodolazhskyi_2027.exe";

    private static Font uiFont;
    private static AudioClip musicClip;
    private static AudioClip clickClip;
    private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

    private static readonly Color TextColor = new Color(1f, 0.97f, 0.9f);
    private static readonly Color PanelTint = Color.white;
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);

    [MenuItem("Tools/Build Competition Project")]
    public static void BuildAll()
    {
        ConfigureImporters();
        AssetDatabase.Refresh();
        LoadAssets();

        BuildMainMenuScene();
        BuildGameScene();

        ConfigurePlayer();
        BuildWindowsPlayer();
        ExportPackage();

        Debug.Log("PROJECT BUILD COMPLETE");
    }

    // ------------------------------------------------------------------ import

    private static void ConfigureImporters()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Sprites", "Assets/Art/Textures" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.spriteBorder = GetBorder(Path.GetFileNameWithoutExtension(path));
            importer.SaveAndReimport();
        }

        foreach (var guid in AssetDatabase.FindAssets("t:Font", new[] { "Assets/Art/Fonts" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TrueTypeFontImporter;
            if (importer == null) continue;
            importer.fontTextureCase = FontTextureCase.Dynamic;
            importer.SaveAndReimport();
        }
    }

    private static Vector4 GetBorder(string name)
    {
        switch (name)
        {
            case "PanelBrown": return new Vector4(64, 64, 64, 64);
            case "PanelBrownLight": return new Vector4(96, 96, 96, 96);
            case "PanelLight":
            case "PanelOrange":
            case "PanelSlot":
            case "ButtonBlue":
            case "ButtonBlueWide":
            case "ButtonPause": return new Vector4(26, 26, 26, 26);
            case "SlotWhite":
            case "SlotWhiteSoft": return new Vector4(22, 22, 22, 22);
            case "PanelDark": return new Vector4(46, 46, 46, 46);
            case "BarGreen":
            case "BarOrange":
            case "BarRed":
            case "BarBlue":
            case "BarGrey":
            case "BarBrown":
            case "BarOrangeRound": return new Vector4(40, 0, 40, 0);
            default: return Vector4.zero;
        }
    }

    private static void LoadAssets()
    {
        sprites.Clear();
        foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Art/Sprites" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) sprites[Path.GetFileNameWithoutExtension(path)] = sprite;
        }

        uiFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/CarterOne.ttf");
        if (uiFont == null)
        {
            Debug.LogError("CarterOne font was not imported as Font!");
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        musicClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/Ambient.wav");
        clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Sfx02.wav");
    }

    private static Sprite S(string name)
    {
        return sprites.TryGetValue(name, out var sprite) ? sprite : null;
    }

    // ------------------------------------------------------------------ helpers

    private static RectTransform R(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        return rt;
    }

    private static RectTransform Full(string name, Transform parent)
    {
        return R(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    private static RectTransform RP(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = Center;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    private static RectTransform RA(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    private static Image Img(RectTransform rt, string spriteName, Color color)
    {
        var image = rt.gameObject.AddComponent<Image>();
        var sprite = string.IsNullOrEmpty(spriteName) ? null : S(spriteName);
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        if (sprite != null && sprite.border.sqrMagnitude > 0f) image.type = Image.Type.Sliced;
        return image;
    }

    private static Text Txt(RectTransform rt, string text, int size, Color color, TextAnchor align, bool shadow = true)
    {
        var label = rt.gameObject.AddComponent<Text>();
        label.font = uiFont;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = align;
        label.raycastTarget = false;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        if (shadow)
        {
            var effect = rt.gameObject.AddComponent<Shadow>();
            effect.effectColor = new Color(0f, 0f, 0f, 0.6f);
            effect.effectDistance = new Vector2(2f, -2f);
        }
        return label;
    }

    private static Text TxtKey(RectTransform rt, string key, int size, Color color, TextAnchor align, bool shadow = true)
    {
        var label = Txt(rt, Localization.Get(key), size, color, align, shadow);
        label.gameObject.AddComponent<LocalizedText>().Key = key;
        return label;
    }

    private static Button BtnA(Transform parent, string name, string label, Vector2 anchor, Vector2 position,
        Vector2 size, string sprite, int fontSize, string hint)
    {
        var rt = RP(name, parent, anchor, position, size);
        var image = Img(rt, sprite, Color.white);
        image.raycastTarget = true;

        var button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.86f, 0.92f, 1f);
        colors.pressedColor = new Color(0.68f, 0.74f, 0.86f);
        colors.selectedColor = Color.white;
        button.colors = colors;

        var labelRt = Full("Label", rt);
        bool localized = !string.IsNullOrEmpty(label) && label.StartsWith("@");
        Txt(labelRt, localized ? Localization.Get(label.Substring(1)) : label, fontSize, TextColor, TextAnchor.MiddleCenter);
        if (localized) labelRt.gameObject.AddComponent<LocalizedText>().Key = label.Substring(1);

        if (!string.IsNullOrEmpty(hint))
        {
            var tooltip = rt.gameObject.AddComponent<TooltipTrigger>();
            if (hint.StartsWith("@")) tooltip.HintKey = hint.Substring(1);
            else tooltip.Hint = hint;
        }
        return button;
    }

    private static Button Btn(Transform parent, string name, string label, Vector2 position, Vector2 size,
        string sprite, int fontSize, string hint)
    {
        return BtnA(parent, name, label, Center, position, size, sprite, fontSize, hint);
    }

    private static void OnClick(Button button, UnityAction action)
    {
        if (button != null && action != null)
            UnityEventTools.AddPersistentListener(button.onClick, action);
    }

    private static Image Decor(Transform parent, string sprite, Vector2 position, float size, Color? tint = null)
    {
        var rt = RP("Decor_" + sprite, parent, Center, position, new Vector2(size, size));
        var image = Img(rt, sprite, tint ?? Color.white);
        image.preserveAspect = true;
        return image;
    }

    private static Canvas CreateCanvas()
    {
        var cameraGo = new GameObject("Main Camera", typeof(Camera));
        var camera = cameraGo.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.08f, 0.05f);
        camera.orthographic = true;
        camera.orthographicSize = 5.4f;
        cameraGo.tag = "MainCamera";

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        var audio = canvasGo.AddComponent<UiAudio>();
        audio.Music = musicClip;
        audio.Click = clickClip;
        return canvas;
    }

    private static void AddTooltipLayer(Canvas canvas)
    {
        var layer = Full("TooltipLayer", canvas.transform);
        var panel = RP("TooltipPanel", layer, Center, Vector2.zero, new Vector2(460f, 58f));
        Img(panel, "PanelDark", Color.white);
        var labelRt = R("TooltipText", panel, new Vector2(0.06f, 0.1f), new Vector2(0.94f, 0.9f), Vector2.zero, Vector2.zero);
        var label = Txt(labelRt, "Hint", 20, new Color(0.95f, 0.92f, 0.85f), TextAnchor.MiddleCenter);

        var tooltip = layer.gameObject.AddComponent<TooltipUI>();
        tooltip.Panel = panel;
        tooltip.Label = label;
        tooltip.Canvas = canvas;
    }

    private static void SaveScene(Scene scene, string path)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);
    }

    // ------------------------------------------------------------------ main menu

    private static void BuildMainMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var canvas = CreateCanvas();

        var root = Full("MainMenuRoot", canvas.transform);
        var controller = root.gameObject.AddComponent<MenuController>();
        var settingsController = root.gameObject.AddComponent<SettingsController>();

        var background = Full("MenuBackground", root);
        Img(background, "MenuBackground", Color.white);

        var content = Full("MenuContent", root);

        var logo = RP("Logo", content, Center, new Vector2(0f, 330f), new Vector2(250f, 250f));
        Img(logo, "Background", Color.white).preserveAspect = true;

        var title = RP("Title", content, Center, new Vector2(0f, 160f), new Vector2(1000f, 100f));
        Txt(title, "SURVIVAL", 76, TextColor, TextAnchor.MiddleCenter);

        var subtitle = RP("Subtitle", content, Center, new Vector2(0f, 96f), new Vector2(1000f, 46f));
        Txt(subtitle, "ENGINE", 30, new Color(0.86f, 0.76f, 0.55f), TextAnchor.MiddleCenter);

        var buttons = Full("MainButtons", content);

        var play = Btn(buttons, "ButtonPlay", "@menu.play", new Vector2(0f, -30f), new Vector2(430f, 86f),
            "ButtonBlue", 36, "@menu.play.hint");
        var load = Btn(buttons, "ButtonLoad", "@menu.load", new Vector2(0f, -140f), new Vector2(430f, 86f),
            "ButtonBlue", 36, "@menu.load.hint");
        var settings = Btn(buttons, "ButtonSettings", "@menu.settings", new Vector2(0f, -250f), new Vector2(430f, 86f),
            "ButtonBlue", 36, "@menu.settings.hint");
        var exit = Btn(buttons, "ButtonExit", "@menu.exit", new Vector2(0f, -360f), new Vector2(430f, 86f),
            "ButtonBlue", 36, "@menu.exit.hint");

        var version = RP("VersionLabel", content, new Vector2(1f, 0f), new Vector2(-160f, 26f), new Vector2(300f, 36f));
        Txt(version, "Vodolazhskyi_2027", 18, new Color(1f, 1f, 1f, 0.65f), TextAnchor.MiddleRight);

        var overlays = Full("MenuOverlays", root);
        var settingsPanel = BuildSettingsPanel(overlays, controller, settingsController);
        var mapPanel = BuildMapSettingsPanel(overlays, controller);

        controller.SettingsPanel = settingsPanel.gameObject;
        controller.MapPanel = mapPanel.gameObject;
        controller.MainButtons = buttons.gameObject;

        OnClick(play, controller.Play);
        OnClick(load, controller.LoadLastGame);
        OnClick(settings, controller.OpenSettings);
        OnClick(exit, controller.Exit);

        AddTooltipLayer(canvas);
        SaveScene(scene, MainMenuScene);
    }

    private static void AddVignette(Transform parent)
    {
        var top = R("VignetteTop", parent, new Vector2(0f, 0.72f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        Img(top, null, new Color(0f, 0f, 0f, 0.35f));
        var bottom = R("VignetteBottom", parent, new Vector2(0f, 0f), new Vector2(1f, 0.3f), Vector2.zero, Vector2.zero);
        Img(bottom, null, new Color(0f, 0f, 0f, 0.35f));
    }

    private static RectTransform BuildSettingsPanel(Transform parent, MenuController menu, SettingsController settings)
    {
        var panel = RP("SettingsPanel", parent, Center, Vector2.zero, new Vector2(1020f, 820f));
        Img(panel, "PanelBrown", PanelTint).raycastTarget = true;
        panel.gameObject.SetActive(false);

        var title = RP("Title", panel, Center, new Vector2(0f, 350f), new Vector2(900f, 70f));
        TxtKey(title, "settings.title", 46, TextColor, TextAnchor.MiddleCenter);

        settings.SoundSlider = MakeSlider(panel, "SoundSlider", "settings.sound", new Vector2(0f, 250f), 0f, 1f, 0.8f, "0.00");
        settings.MusicSlider = MakeSlider(panel, "MusicSlider", "settings.music", new Vector2(0f, 180f), 0f, 1f, 0.6f, "0.00");
        settings.ResolutionDropdown = MakeDropdown(panel, "ResolutionDropdown", "settings.resolution", new Vector2(0f, 105f),
            new[] { "1920 x 1080", "1600 x 900", "1280 x 720", "2560 x 1440", "3840 x 2160" });
        settings.SensitivitySlider = MakeSlider(panel, "SensitivitySlider", "settings.sensitivity", new Vector2(0f, 30f), 0.1f, 5f, 1.5f, "0.00");

        var controlsRow = RP("ControlsRow", panel, Center, new Vector2(0f, -45f), new Vector2(840f, 56f));
        var keysLabel = RA("Label", controlsRow, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(20f, 0f), new Vector2(270f, 44f));
        TxtKey(keysLabel, "settings.controls", 24, TextColor, TextAnchor.MiddleLeft);
        string[] keys = { "W", "A", "S", "D" };
        for (int i = 0; i < keys.Length; i++)
        {
            var key = BtnA(controlsRow, "Keybind" + keys[i], keys[i], new Vector2(1f, 0.5f),
                new Vector2(-403f + i * 90f, 0f), new Vector2(72f, 56f), "ButtonBlue", 26, "@keybind.hint");
            var tip = key.GetComponent<TooltipTrigger>();
            if (tip != null) tip.HintArg = keys[i];
            var keybind = key.gameObject.AddComponent<KeybindButton>();
            keybind.Key = (KeyCode)System.Enum.Parse(typeof(KeyCode), keys[i]);
        }

        settings.LanguageDropdown = MakeDropdown(panel, "LanguageDropdown", "settings.language", new Vector2(0f, -130f),
            new[] { "English", "Русский" });

        var close = Btn(panel, "ButtonCloseSettings", "@settings.close", new Vector2(0f, -290f), new Vector2(300f, 70f),
            "ButtonBlue", 30, "@settings.close.hint");
        OnClick(close, menu.CloseSettings);
        return panel;
    }

    private static RectTransform BuildMapSettingsPanel(Transform parent, MenuController menu)
    {
        var panel = RP("MapSettingsPanel", parent, Center, Vector2.zero, new Vector2(980f, 900f));
        Img(panel, "PanelBrown", PanelTint).raycastTarget = true;
        panel.gameObject.SetActive(false);

        var title = RP("Title", panel, Center, new Vector2(0f, 385f), new Vector2(900f, 64f));
        TxtKey(title, "map.title", 42, TextColor, TextAnchor.MiddleCenter);

        MakeSlider(panel, "VoronoiPointsSlider", "map.voronoi", new Vector2(0f, 305f), 3f, 60f, 24f, "0");
        MakeSlider(panel, "MapSizeSlider", "map.size", new Vector2(0f, 245f), 64f, 512f, 256f, "0");
        MakeSlider(panel, "BiomeZonesSlider", "map.biomes", new Vector2(0f, 185f), 2f, 12f, 6f, "0");
        MakeSlider(panel, "PlacementAttemptsSlider", "map.attempts", new Vector2(0f, 125f), 1f, 20f, 8f, "0");
        MakeToggle(panel, "ShowStepsToggle", "map.steps", new Vector2(0f, 56f));

        MakeSlider(panel, "MaxHealthSlider", "map.maxhealth", new Vector2(0f, -10f), 10f, 200f, 100f, "0");
        MakeSlider(panel, "MaxFoodSlider", "map.maxfood", new Vector2(0f, -70f), 10f, 200f, 100f, "0");
        MakeSlider(panel, "MaxHungerSlider", "map.maxhunger", new Vector2(0f, -130f), 10f, 200f, 100f, "0");
        MakeSlider(panel, "ResourceDamageSlider", "map.damage", new Vector2(0f, -190f), 1f, 50f, 10f, "0");

        var play = Btn(panel, "ButtonStartGame", "@common.play", new Vector2(-140f, -330f), new Vector2(300f, 76f),
            "ButtonBlue", 32, "@map.play.hint");
        var back = Btn(panel, "ButtonBack", "@common.back", new Vector2(190f, -330f), new Vector2(300f, 76f),
            "ButtonBlue", 32, "@map.back.hint");

        OnClick(play, menu.StartGame);
        OnClick(back, menu.CloseMap);
        return panel;
    }

    // ------------------------------------------------------------------ game

    private static void BuildGameScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var canvas = CreateCanvas();

        var root = Full("GameRoot", canvas.transform);
        var controller = root.gameObject.AddComponent<GameController>();

        var background = Full("GameBackground", root);
        Img(background, "GameBackground", Color.white);

        var craft = Full("CraftRoot", root);
        var craftController = BuildCraft(craft);
        craft.gameObject.SetActive(false);

        var hud = Full("HudRoot", root);
        BuildHud(hud, controller, craftController);

        var overlays = Full("OverlayRoot", root);
        controller.PausePanel = BuildPause(overlays, controller).gameObject;
        controller.GameOverPanel = BuildGameOver(overlays, controller).gameObject;
        controller.CraftRoot = craft.gameObject;

        root.gameObject.AddComponent<GameOverHotkey>().Controller = controller;

        AddTooltipLayer(canvas);
        SaveScene(scene, GameScene);
    }

    private static void BuildHud(Transform hud, GameController controller, CraftController craft)
    {
        // Clock
        var clock = RP("ClockWidget", hud, TopLeft, new Vector2(150f, -140f), new Vector2(170f, 170f));
        Img(clock, "GaugeEmpty", Color.white).preserveAspect = true;
        var day = RP("DayLabel", clock, Center, new Vector2(0f, 24f), new Vector2(150f, 40f));
        TxtKey(day, "hud.day1", 28, TextColor, TextAnchor.MiddleCenter);
        var time = RP("TimeLabel", clock, Center, new Vector2(0f, -22f), new Vector2(150f, 34f));
        Txt(time, "6:00", 22, TextColor, TextAnchor.MiddleCenter);

        // Player stats
        var stats = RP("StatsWidget", hud, TopRight, new Vector2(-400f, -170f), new Vector2(560f, 150f));
        MakeStatRow(stats, "Health", new Vector2(-140f, 40f), "IconHeart", "BarRed", 100);
        MakeStatRow(stats, "Sanity", new Vector2(140f, 40f), "IconFace", "BarOrange", 100);
        MakeStatRow(stats, "Food", new Vector2(-140f, -28f), "IconApple", "BarGreen", 100);
        MakeStatRow(stats, "Water", new Vector2(140f, -28f), "IconWater", "BarBlue", 100);

        // Pause button
        var pause = RP("ButtonPause", hud, TopRight, new Vector2(-70f, -70f), new Vector2(84f, 84f));
        var pauseBg = Img(pause, "ButtonBlue", Color.white);
        pauseBg.raycastTarget = true;
        var pauseButton = pause.gameObject.AddComponent<Button>();
        pauseButton.targetGraphic = pauseBg;
        var pauseColors = pauseButton.colors;
        pauseColors.normalColor = Color.white;
        pauseColors.highlightedColor = new Color(0.86f, 0.92f, 1f);
        pauseColors.pressedColor = new Color(0.68f, 0.74f, 0.86f);
        pauseButton.colors = pauseColors;
        for (int i = 0; i < 2; i++)
        {
            var bar = RP("PauseBar" + (i + 1), pause, Center, new Vector2(-9f + i * 18f, 0f), new Vector2(10f, 32f));
            Img(bar, "SlotWhite", new Color(0.97f, 0.93f, 0.82f));
        }
        pause.gameObject.AddComponent<TooltipTrigger>().HintKey = "pause.button.hint";
        OnClick(pauseButton, controller.TogglePause);

        // Inventory
        var inventory = RP("InventoryBar", hud, new Vector2(0.5f, 0f), new Vector2(0f, 64f), new Vector2(1520f, 118f));
        Img(inventory, "PanelBrown", PanelTint);
        for (int i = 0; i < 10; i++)
        {
            var slot = RP("Slot" + (i + 1), inventory, Center, new Vector2(-585f + i * 130f, 0f), new Vector2(104f, 104f));
            Img(slot, "PanelSlot", Color.white);
            var inner = RP("SlotInner", slot, Center, Vector2.zero, new Vector2(92f, 92f));
            Img(inner, "SlotWhite", new Color(1f, 1f, 1f, 0.25f));
        }

        var hotbar = RP("Hotbar", hud, new Vector2(0.5f, 0f), new Vector2(-300f, 190f), new Vector2(660f, 104f));
        Img(hotbar, "PanelBrown", PanelTint);
        for (int i = 0; i < 6; i++)
        {
            var slot = RP("HotbarSlot" + (i + 1), hotbar, Center, new Vector2(-272f + i * 108f, 0f), new Vector2(92f, 92f));
            Img(slot, "PanelSlot", Color.white);
            var inner = RP("SlotInner", slot, Center, Vector2.zero, new Vector2(80f, 80f));
            Img(inner, "SlotWhite", new Color(1f, 1f, 1f, 0.25f));
        }

        // Anvil
        var anvil = RP("ButtonAnvil", hud, new Vector2(0f, 0f), new Vector2(90f, 96f), new Vector2(112f, 112f));
        var anvilBg = Img(anvil, "GaugeEmpty", Color.white);
        anvilBg.preserveAspect = true;
        anvilBg.raycastTarget = true;
        var anvilButton = anvil.gameObject.AddComponent<Button>();
        anvilButton.targetGraphic = anvilBg;
        var anvilIcon = RP("Icon", anvil, Center, Vector2.zero, new Vector2(64f, 64f));
        Img(anvilIcon, "Icon05", Color.white).preserveAspect = true;
        anvil.gameObject.AddComponent<TooltipTrigger>().HintKey = "hud.anvil.hint";
        OnClick(anvilButton, controller.ToggleCraft);

        // Craft category buttons (bottom right)
        var categories = RP("CraftCategories", craft.transform, new Vector2(1f, 0f), new Vector2(-210f, 310f), new Vector2(320f, 226f));
        Img(categories, "PanelBrown", PanelTint);
        string[] categoryIcons = { "Icon147", "Icon110", "Icon140", "Icon89", "Icon113", "Icon162" };
        string[] categoryKeys = { "section.tools", "section.weapons", "section.food", "section.buildings", "section.misc", "section.clothing" };
        for (int i = 0; i < 6; i++)
        {
            float x = (i % 3 - 1) * 96f;
            float y = (i / 3 == 0 ? 1f : -1f) * 52f;
            var button = Btn(categories, "Category" + i, "", new Vector2(x, y), new Vector2(82f, 82f),
                "PanelOrange", 1, "@" + categoryKeys[i]);
            var icon = RP("Icon", button.transform, Center, Vector2.zero, new Vector2(64f, 64f));
            Img(icon, categoryIcons[i], Color.white).preserveAspect = true;
            if (craft != null)
            {
                var section = button.gameObject.AddComponent<SectionButton>();
                section.Controller = craft;
                section.Index = i;
            }
        }
    }

    private static void MakeStatRow(Transform parent, string name, Vector2 position, string icon, string fill, int value)
    {
        var row = RP(name + "Stat", parent, Center, position, new Vector2(260f, 44f));

        var iconRt = RA("Icon", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(18f, 0f), new Vector2(40f, 40f));
        Img(iconRt, icon, Color.white).preserveAspect = true;

        var frame = RA("BarFrame", row, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(30f, 0f), new Vector2(-70f, 34f));
        Img(frame, "BarGrey", new Color(1f, 1f, 1f, 0.85f));

        var fillRt = RA("BarFill", frame, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(-8f, -10f));
        Img(fillRt, fill, Color.white);

        var valueRt = RA("Value", frame, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero);
        Txt(valueRt, value.ToString(), 20, TextColor, TextAnchor.MiddleCenter);
    }

    private static CraftController BuildCraft(Transform craftRoot)
    {
        var controller = craftRoot.gameObject.AddComponent<CraftController>();

        var sectionPanel = RP("SectionPanel", craftRoot, Center, new Vector2(-180f, -40f), new Vector2(540f, 540f));
        Img(sectionPanel, "PanelBrown", PanelTint).raycastTarget = true;
        var holder = Full("SectionHolder", sectionPanel);

        var detailContainer = RP("DetailContainer", craftRoot, Center, new Vector2(-720f, -40f), new Vector2(400f, 350f));

        var sections = new List<GameObject>();
        var details = new List<GameObject>();

        BuildSection(holder, detailContainer, 0, "section.tools", ToolsItems(), sections, details, controller);
        BuildSection(holder, detailContainer, 1, "section.weapons", WeaponItems(), sections, details, controller);
        BuildSection(holder, detailContainer, 2, "section.food", FoodItems(), sections, details, controller);
        BuildSection(holder, detailContainer, 3, "section.buildings", BuildingItems(), sections, details, controller);
        BuildSection(holder, detailContainer, 4, "section.misc", MiscItems(), sections, details, controller);
        BuildSection(holder, detailContainer, 5, "section.clothing", ClothingItems(), sections, details, controller);

        controller.Sections = sections.ToArray();
        controller.DetailPanels = details.ToArray();
        return controller;
    }

    private class ItemDef
    {
        public string Name;
        public string Description;
        public string Icon;
        public string Ingredient1;
        public int Count1;
        public string Ingredient2;
        public int Count2;
    }

    private static List<ItemDef> ToolsItems()
    {
        return new List<ItemDef>
        {
            Item("Axe", "Chop trees faster.", "Icon147", "Icon08", 3, "Icon81", 2),
            Item("Pickaxe", "Mine stone and ore.", "Icon123", "Icon08", 3, "Icon81", 2),
            Item("Hammer", "Build and repair structures.", "Icon175", "Icon08", 4, "Icon138", 1),
            Item("Shovel", "Dig the ground.", "Icon141", "Icon08", 3, "Icon138", 1),
            Item("Knife", "Skin animals and cut food.", "Icon119", "Icon190", 2, "Icon81", 1),
            Item("Fishing Rod", "Use to fish in the water.", "Icon173", "Icon08", 2, "Icon116", 3),
            Item("Torch", "Lights up the night.", "Icon43", "Icon190", 1, "Icon63", 1),
            Item("Waterskin", "Stores fresh water.", "Icon169", "Icon126", 2, "Icon97", 1),
            Item("Spear", "Long range melee weapon.", "Icon115", "Icon08", 2, "Icon190", 1),
            Item("Sickle", "Harvest grass and plants.", "Icon139", "Icon190", 1, "Icon81", 1),
            Item("Saw", "Cuts planks from logs.", "Icon139", "Icon08", 2, "Icon81", 1),
            Item("Stick", "A simple wooden stick.", "Icon190", "Icon08", 1, "Icon08", 1)
        };
    }

    private static List<ItemDef> WeaponItems()
    {
        return new List<ItemDef>
        {
            Item("Sword", "A reliable melee weapon.", "Icon110", "Icon138", 2, "Icon08", 2),
            Item("Bow", "Shoot arrows from a distance.", "Icon193", "Icon08", 3, "Icon97", 2),
            Item("Arrows", "Ammo for the bow.", "Icon84", "Icon190", 2, "Icon81", 1),
            Item("Club", "Heavy melee weapon.", "Icon186", "Icon08", 2, "Icon190", 1),
            Item("Slingshot", "Ranged weapon for small stones.", "Icon191", "Icon190", 1, "Icon97", 1)
        };
    }

    private static List<ItemDef> FoodItems()
    {
        return new List<ItemDef>
        {
            Item("Apple", "Restores a little hunger.", "Icon124", "Icon124", 1, "Icon116", 1),
            Item("Bread", "A filling meal.", "Icon48", "Icon43", 2, "Icon116", 1),
            Item("Raw Meat", "Cook it before eating.", "Icon140", "Icon140", 1, "Icon63", 1),
            Item("Fish", "Fresh catch from the river.", "Icon118", "Icon118", 1, "Icon116", 1),
            Item("Cooked Fish", "Restores hunger and sanity.", "Icon185", "Icon118", 1, "Icon63", 1),
            Item("Berries", "Sweet forest snack.", "Icon188", "Icon188", 1, "Icon116", 1),
            Item("Mushroom", "Some of them are poisonous.", "Icon80", "Icon80", 1, "Icon116", 1),
            Item("Carrot", "A crunchy vegetable.", "Icon73", "Icon73", 1, "Icon116", 1),
            Item("Egg", "Can be cooked or eaten raw.", "Icon184", "Icon184", 1, "Icon63", 1)
        };
    }

    private static List<ItemDef> BuildingItems()
    {
        return new List<ItemDef>
        {
            Item("Wood Wall", "A basic wooden wall.", "Icon46", "Icon08", 4, "Icon190", 2),
            Item("Stone Wall", "A sturdy stone wall.", "Icon135", "Icon81", 4, "Icon08", 2),
            Item("Floor", "A wooden floor tile.", "Icon101", "Icon08", 3, "Icon190", 1),
            Item("Campfire", "Makes fire available for crafting.", "Icon49", "Icon08", 3, "Icon63", 2),
            Item("Workbench", "Unlocks advanced crafting.", "Icon88", "Icon08", 6, "Icon81", 2),
            Item("Chest", "Stores your items.", "Icon167", "Icon08", 5, "Icon138", 1),
            Item("Bed", "Sleep through the night.", "Icon144", "Icon08", 5, "Icon126", 2),
            Item("Fence", "Keeps animals away.", "Icon143", "Icon08", 3, "Icon190", 2),
            Item("Ladder", "Climb to higher places.", "Icon27", "Icon08", 4, "Icon190", 1),
            Item("Table", "A flat wooden table.", "Icon176", "Icon08", 4, "Icon190", 2),
            Item("Barrel", "Stores water and food.", "Icon10", "Icon08", 4, "Icon138", 1),
            Item("Trap", "Catches small animals.", "Icon71", "Icon08", 3, "Icon97", 2),
            Item("House", "A safe place to rest.", "Icon89", "Icon08", 12, "Icon81", 6)
        };
    }

    private static List<ItemDef> MiscItems()
    {
        return new List<ItemDef>
        {
            Item("Backpack", "Increases inventory space.", "Icon113", "Icon126", 3, "Icon97", 2),
            Item("Rope", "Useful for crafting.", "Icon97", "Icon116", 4, "Icon116", 2),
            Item("Skin", "Leather from animals.", "Icon126", "Icon126", 1, "Icon119", 1),
            Item("Nails", "Needed for building.", "Icon112", "Icon138", 1, "Icon138", 1),
            Item("Bone", "A leftover from an animal.", "Icon38", "Icon38", 1, "Icon81", 1),
            Item("Coal", "Fuel for the fire.", "Icon63", "Icon63", 1, "Icon81", 1)
        };
    }

    private static List<ItemDef> ClothingItems()
    {
        return new List<ItemDef>
        {
            Item("Hat", "Protects from the sun.", "Icon162", "Icon126", 2, "Icon116", 2),
            Item("Shirt", "Basic cloth protection.", "Icon149", "Icon126", 3, "Icon97", 1),
            Item("Pants", "Basic cloth protection.", "Icon68", "Icon126", 3, "Icon97", 1),
            Item("Boots", "Walk faster and safer.", "Icon129", "Icon126", 2, "Icon97", 1),
            Item("Gloves", "Work with sharp tools.", "Icon145", "Icon126", 1, "Icon97", 1),
            Item("Hood", "Warm headwear.", "Icon163", "Icon126", 2, "Icon116", 2),
            Item("Armor", "Extra protection in combat.", "Icon61", "Icon126", 4, "Icon138", 2)
        };
    }

    private static ItemDef Item(string name, string description, string icon, string ing1, int count1, string ing2, int count2)
    {
        return new ItemDef
        {
            Name = name, Description = description, Icon = icon,
            Ingredient1 = ing1, Count1 = count1, Ingredient2 = ing2, Count2 = count2
        };
    }

    private static void BuildSection(RectTransform holder, RectTransform detailContainer, int index, string titleKey,
        List<ItemDef> items, List<GameObject> sections, List<GameObject> details, CraftController controller)
    {
        string id = titleKey.StartsWith("section.") ? titleKey.Substring("section.".Length) : titleKey;
        var section = Full("Section_" + id, holder);
        Img(section, "PanelBrown", PanelTint);
        var sectionTitle = RP("SectionTitle", section, Center, new Vector2(0f, 230f), new Vector2(480f, 48f));
        TxtKey(sectionTitle, titleKey, 30, TextColor, TextAnchor.MiddleCenter);
        if (index != 0) section.gameObject.SetActive(false);
        sections.Add(section.gameObject);

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            float col = i % 4;
            float row = i / 4;
            var slot = RP("Item_" + item.Name.Replace(" ", ""), section, Center,
                new Vector2(-172f + col * 114f, 150f - row * 108f), new Vector2(96f, 96f));
            var slotBg = Img(slot, "PanelOrange", Color.white);
            slotBg.raycastTarget = true;

            var button = slot.gameObject.AddComponent<Button>();
            button.targetGraphic = slotBg;

            var icon = RP("Icon", slot, Center, Vector2.zero, new Vector2(76f, 76f));
            Img(icon, item.Icon, Color.white).preserveAspect = true;

            slot.gameObject.AddComponent<TooltipTrigger>().HintKey = "item." + Localization.Slug(item.Name) + ".name";

            var detail = BuildDetailPanel(detailContainer, item, controller);
            details.Add(detail.gameObject);

            var itemButton = slot.gameObject.AddComponent<CraftItemButton>();
            itemButton.Controller = controller;
            itemButton.DetailPanel = detail.gameObject;
        }
    }

    private static RectTransform BuildDetailPanel(RectTransform parent, ItemDef item, CraftController controller)
    {
        var panel = Full("Detail_" + item.Name.Replace(" ", ""), parent);
        Img(panel, "PanelBrownLight", PanelTint).raycastTarget = true;
        panel.gameObject.SetActive(false);

        var title = RP("ItemName", panel, Center, new Vector2(30f, 130f), new Vector2(300f, 48f));
        TxtKey(title, "item." + Localization.Slug(item.Name) + ".name", 28, TextColor, TextAnchor.MiddleCenter);

        var icon = RP("ItemIcon", panel, Center, new Vector2(-118f, 40f), new Vector2(120f, 120f));
        Img(icon, item.Icon, Color.white).preserveAspect = true;

        var description = RP("Description", panel, Center, new Vector2(70f, 40f), new Vector2(200f, 100f));
        TxtKey(description, "item." + Localization.Slug(item.Name) + ".desc", 18, TextColor, TextAnchor.MiddleLeft);

        var ingredients = RP("Ingredients", panel, Center, new Vector2(0f, -72f), new Vector2(360f, 80f));
        MakeIngredient(ingredients, "Ingredient1", new Vector2(-70f, 0f), item.Ingredient1, item.Count1);
        MakeIngredient(ingredients, "Ingredient2", new Vector2(80f, 0f), item.Ingredient2, item.Count2);

        var craft = Btn(panel, "ButtonCraft", "@common.craft", new Vector2(0f, -135f), new Vector2(220f, 58f),
            "ButtonBlue", 26, "@craft.hint");
        OnClick(craft, controller.Craft);
        return panel;
    }

    private static void MakeIngredient(Transform parent, string name, Vector2 position, string icon, int count)
    {
        var slot = RP(name, parent, Center, position, new Vector2(72f, 72f));
        Img(slot, "PanelSlot", Color.white);
        var iconRt = RP("Icon", slot, Center, new Vector2(0f, 4f), new Vector2(56f, 56f));
        Img(iconRt, icon, Color.white).preserveAspect = true;
        var countRt = RP("Count", slot, new Vector2(1f, 0f), new Vector2(-4f, 4f), new Vector2(34f, 26f));
        Txt(countRt, "x" + count, 18, TextColor, TextAnchor.LowerRight);
    }

    private static RectTransform BuildPause(Transform parent, GameController controller)
    {
        var panel = Full("PausePanel", parent);
        var dim = Img(panel, null, new Color(0f, 0f, 0f, 0.75f));
        dim.raycastTarget = true;
        panel.gameObject.SetActive(false);

        var title = RP("Title", panel, Center, new Vector2(0f, 240f), new Vector2(900f, 100f));
        TxtKey(title, "pause.title", 64, TextColor, TextAnchor.MiddleCenter);

        var audio = Btn(panel, "ButtonAudio", "@pause.audio", new Vector2(0f, 130f), new Vector2(260f, 66f),
            "ButtonBlue", 28, "@pause.audio.hint");
        var resume = Btn(panel, "ButtonResume", "@pause.resume", new Vector2(0f, 20f), new Vector2(320f, 70f),
            "ButtonBlue", 28, "@pause.resume.hint");
        var save = Btn(panel, "ButtonSave", "@pause.save", new Vector2(0f, -70f), new Vector2(320f, 70f),
            "ButtonBlue", 28, "@pause.save.hint");
        var load = Btn(panel, "ButtonLoadLast", "@pause.load", new Vector2(0f, -160f), new Vector2(320f, 70f),
            "ButtonBlue", 28, "@pause.load.hint");
        var newGame = Btn(panel, "ButtonNewGame", "@pause.new", new Vector2(0f, -250f), new Vector2(320f, 70f),
            "ButtonBlue", 28, "@pause.new.hint");

        OnClick(audio, controller.ToggleAudio);
        OnClick(resume, controller.Resume);
        OnClick(save, controller.SaveGame);
        OnClick(load, controller.LoadGame);
        OnClick(newGame, controller.NewGame);
        return panel;
    }

    private static RectTransform BuildGameOver(Transform parent, GameController controller)
    {
        var panel = Full("GameOverPanel", parent);
        var dim = Img(panel, null, new Color(0f, 0f, 0f, 0.5f));
        dim.raycastTarget = true;
        panel.gameObject.SetActive(false);

        var title = RP("Title", panel, Center, new Vector2(0f, 180f), new Vector2(1200f, 110f));
        TxtKey(title, "over.title", 58, TextColor, TextAnchor.MiddleCenter);

        var load = Btn(panel, "ButtonLoadLast", "@over.load", new Vector2(0f, 10f), new Vector2(340f, 74f),
            "ButtonBlue", 30, "@over.load.hint");
        var newGame = Btn(panel, "ButtonNewGame", "@over.new", new Vector2(0f, -100f), new Vector2(340f, 74f),
            "ButtonBlue", 30, "@over.new.hint");
        var menu = Btn(panel, "ButtonMenu", "@over.menu", new Vector2(0f, -210f), new Vector2(340f, 74f),
            "ButtonBlue", 30, "@over.menu.hint");

        OnClick(load, controller.LoadGame);
        OnClick(newGame, controller.NewGame);
        OnClick(menu, controller.QuitToMenu);
        return panel;
    }

    // ------------------------------------------------------------------ settings widgets

    private static Slider MakeSlider(Transform parent, string name, string labelKey, Vector2 position, float min, float max, float value, string format = "0.00")
    {
        var row = RP(name, parent, Center, position, new Vector2(840f, 56f));

        var labelRt = RA("Label", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(20f, 0f), new Vector2(270f, 44f));
        TxtKey(labelRt, labelKey, 24, TextColor, TextAnchor.MiddleLeft);

        var valueRt = RA("Value", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-480f, 0f), new Vector2(70f, 40f));
        var valueText = Txt(valueRt, "", 22, TextColor, TextAnchor.MiddleRight);

        var sliderRt = RA("Slider", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-10f, 0f), new Vector2(460f, 40f));
        var slider = sliderRt.gameObject.AddComponent<Slider>();

        var background = RA("Background", sliderRt, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(0f, 20f));
        Img(background, "BarGrey", new Color(1f, 1f, 1f, 0.9f));

        var fillArea = RA("Fill Area", sliderRt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(-16f, -20f));
        var fill = RA("Fill", fillArea, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f),
            Vector2.zero, new Vector2(0f, 0f));
        Img(fill, "BarOrange", Color.white);

        var handleArea = RA("Handle Slide Area", sliderRt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(-20f, 0f));
        var handle = RA("Handle", handleArea, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(34f, 34f));
        var handleImage = Img(handle, "SliderKnob", Color.white);
        handleImage.type = Image.Type.Simple;
        handleImage.preserveAspect = true;
        handleImage.raycastTarget = true;

        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = format == "0";
        slider.value = value;

        var readout = sliderRt.gameObject.AddComponent<SliderReadout>();
        readout.Label = valueText;
        readout.Format = format;
        return slider;
    }

    private static Dropdown MakeDropdown(Transform parent, string name, string labelKey, Vector2 position, string[] options)
    {
        var row = RP(name, parent, Center, position, new Vector2(840f, 56f));

        var labelRt = RA("Label", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(20f, 0f), new Vector2(330f, 44f));
        TxtKey(labelRt, labelKey, 24, TextColor, TextAnchor.MiddleLeft);

        var root = RA("Dropdown", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-10f, 0f), new Vector2(460f, 48f));
        var rootImage = Img(root, "ButtonBlue", Color.white);
        rootImage.raycastTarget = true;
        var dropdown = root.gameObject.AddComponent<Dropdown>();

        var caption = RA("Label", root, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            new Vector2(12f, 0f), new Vector2(-60f, 0f));
        var captionText = Txt(caption, options.Length > 0 ? options[0] : "", 24, TextColor, TextAnchor.MiddleCenter);

        var arrow = RA("Arrow", root, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-18f, 0f), new Vector2(22f, 22f));
        Img(arrow, "ChevronUp", Color.white).preserveAspect = true;

        var template = RA("Template", root, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 1f),
            new Vector2(0f, 0f), new Vector2(0f, 240f));
        Img(template, "PanelBrownLight", Color.white);
        var scroll = template.gameObject.AddComponent<ScrollRect>();
        template.gameObject.SetActive(false);

        var viewport = Full("Viewport", template);
        Img(viewport, "PanelBrownLight", new Color(1f, 1f, 1f, 0.98f));
        viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;

        var content = RA("Content", viewport, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            Vector2.zero, new Vector2(0f, 48f));

        var item = RA("Item", content, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
            Vector2.zero, new Vector2(0f, 48f));
        var itemBackground = Full("Item Background", item);
        var itemBackgroundImage = Img(itemBackground, "PanelOrange", new Color(1f, 1f, 1f, 0.35f));
        itemBackgroundImage.raycastTarget = true;
        var checkmark = RA("Item Checkmark", item, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-18f, 0f), new Vector2(18f, 18f));
        var checkmarkImage = Img(checkmark, "CheckGreen", Color.white);
        checkmarkImage.type = Image.Type.Simple;
        checkmarkImage.preserveAspect = true;
        checkmarkImage.raycastTarget = false;
        var itemLabel = Full("Item Label", item);
        var itemText = Txt(itemLabel, "Option", 22, TextColor, TextAnchor.MiddleLeft);
        itemText.raycastTarget = false;
        itemText.rectTransform.offsetMin = new Vector2(20f, 0f);
        itemText.rectTransform.offsetMax = new Vector2(-40f, 0f);

        var toggle = item.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = itemBackgroundImage;
        toggle.graphic = checkmarkImage;
        toggle.isOn = false;

        scroll.content = content;
        scroll.viewport = viewport;
        scroll.horizontal = false;
        scroll.vertical = true;

        dropdown.template = template;
        dropdown.captionText = captionText;
        dropdown.itemText = itemText;
        dropdown.options.Clear();
        foreach (var option in options) dropdown.options.Add(new Dropdown.OptionData(option));
        dropdown.value = 0;
        dropdown.RefreshShownValue();
        return dropdown;
    }

    private static Toggle MakeToggle(Transform parent, string name, string labelKey, Vector2 position)
    {
        var row = RP(name, parent, Center, position, new Vector2(840f, 56f));

        var labelRt = RA("Label", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(20f, 0f), new Vector2(340f, 44f));
        TxtKey(labelRt, labelKey, 24, TextColor, TextAnchor.MiddleLeft);

        var box = RA("Box", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-10f, 0f), new Vector2(48f, 48f));
        var boxImage = Img(box, "SlotWhite", new Color(0.66f, 0.35f, 0.11f, 1f));
        boxImage.raycastTarget = true;

        var check = RA("Checkmark", box, Center, Center, Center, Vector2.zero, new Vector2(34f, 34f));
        var checkImage = Img(check, "CheckGreen", Color.white);
        checkImage.type = Image.Type.Simple;
        checkImage.preserveAspect = true;

        var toggle = box.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = boxImage;
        toggle.graphic = checkImage;
        toggle.isOn = true;
        return toggle;
    }

    // ------------------------------------------------------------------ build

    private static void ConfigurePlayer()
    {
        PlayerSettings.companyName = "Vodolazhskyi";
        PlayerSettings.productName = "Vodolazhskyi_2027";
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuScene, true),
            new EditorBuildSettingsScene(GameScene, true)
        };
    }

    private static void BuildWindowsPlayer()
    {
        Directory.CreateDirectory("Build");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { MainMenuScene, GameScene },
            locationPathName = BuildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });

        Debug.Log("BUILD RESULT: " + report.summary.result + " / " + report.summary.totalErrors + " errors");
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Player build failed: " + report.summary.result);
    }

    private static void ExportPackage()
    {
        string packagePath = "Vodolazhskyi_2027.unitypackage";
        AssetDatabase.ExportPackage(new[] { "Assets" }, packagePath,
            ExportPackageOptions.Recurse | ExportPackageOptions.IncludeDependencies);
        Debug.Log("PACKAGE EXPORTED: " + Path.GetFullPath(packagePath));
    }
}
