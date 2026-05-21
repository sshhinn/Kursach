#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using TMPro;
using SaltEmpire.UI;
using SaltEmpire.Gameplay;

namespace SaltEmpire.UIEditor
{
    /// <summary>
    /// Меню Unity «Salt Empire» — автоматическая генерация UI-канвасов игры.
    /// Каждый пункт создаёт готовый GameObject в текущей сцене со всеми
    /// необходимыми компонентами, виджетами и связями.
    /// </summary>
    public static class SaltEmpireUISetup
    {
        // -------- public menu items --------

        [MenuItem("Salt Empire/Build Complete Demo Scene", priority = 1)]
        public static void BuildCompleteDemo()
        {
            EnsureEventSystem();
            EnsurePlayerStats();

            var menu = CreateMainMenuCanvas();
            menu.transform.position = new Vector3(0f, 1.6f, 2f);

            var hud = CreateHUDCanvas();
            hud.transform.position = new Vector3(-0.5f, 1.2f, 0.5f);
            hud.transform.localEulerAngles = new Vector3(0f, -30f, 0f);

            Selection.activeGameObject = menu;
            Debug.Log("[SaltEmpire] Demo scene built. Главное меню и HUD добавлены в сцену.");
        }

        [MenuItem("Salt Empire/Create Main Menu Canvas", priority = 20)]
        public static GameObject CreateMainMenuCanvasMenu() => CreateMainMenuCanvas();

        [MenuItem("Salt Empire/Create HUD Canvas", priority = 21)]
        public static GameObject CreateHUDCanvasMenu() => CreateHUDCanvas();

        [MenuItem("Salt Empire/Setup XR EventSystem", priority = 40)]
        public static void SetupEventSystemMenu() => EnsureEventSystem();

        // -------- main builders --------

        public static GameObject CreateMainMenuCanvas()
        {
            var canvasGO = CreateWorldCanvas("MainMenuCanvas", new Vector2(1600, 1000), 0.001f);

            // главная панель
            var mainPanel = CreatePanel(canvasGO.transform, "MainPanel",
                                        new Color(0.08f, 0.08f, 0.10f, 0.92f));

            CreateTitle(mainPanel.transform, "СОЛЯНАЯ ИМПЕРИЯ",
                        new Vector2(0, 350), new Vector2(1200, 160), 72);

            var startBtn    = CreateButton(mainPanel.transform, "StartButton",    "Начать игру", new Vector2(0,  120));
            var settingsBtn = CreateButton(mainPanel.transform, "SettingsButton", "Настройки",   new Vector2(0,    0));
            var quitBtn     = CreateButton(mainPanel.transform, "QuitButton",     "Выход",       new Vector2(0, -120));

            // панель настроек
            var settingsPanel = CreatePanel(canvasGO.transform, "SettingsPanel",
                                            new Color(0.08f, 0.08f, 0.10f, 0.92f));
            CreateTitle(settingsPanel.transform, "Настройки",
                        new Vector2(0, 350), new Vector2(800, 120), 56);
            CreateLabel(settingsPanel.transform, "Громкость",
                        new Vector2(0, 150), new Vector2(800, 70), 36);
            var volumeSlider = CreateSlider(settingsPanel.transform, "VolumeSlider", new Vector2(0, 60));
            var backBtn      = CreateButton(settingsPanel.transform, "BackButton",   "Назад", new Vector2(0, -150));
            settingsPanel.SetActive(false);

            // контроллеры + связи
            var menuCtrl = canvasGO.AddComponent<MainMenuController>();
            SetField(menuCtrl, "mainPanel",     mainPanel);
            SetField(menuCtrl, "settingsPanel", settingsPanel);

            AddPersistentClick(startBtn,    menuCtrl, "StartGame");
            AddPersistentClick(settingsBtn, menuCtrl, "OpenSettings");
            AddPersistentClick(quitBtn,     menuCtrl, "QuitGame");
            AddPersistentClick(backBtn,     menuCtrl, "CloseSettings");

            // контроллер настроек (на той же панели)
            var settingsCtrl = settingsPanel.AddComponent<SettingsController>();
            SetField(settingsCtrl, "volumeSlider", volumeSlider);

            Undo.RegisterCreatedObjectUndo(canvasGO, "Create Main Menu Canvas");
            return canvasGO;
        }

        public static GameObject CreateHUDCanvas()
        {
            var canvasGO = CreateWorldCanvas("HUDCanvas", new Vector2(600, 320), 0.0005f);
            var panel = CreatePanel(canvasGO.transform, "HUDPanel",
                                    new Color(0.05f, 0.05f, 0.08f, 0.85f));

            // ---- здоровье ----
            CreateLabel(panel.transform, "Здоровье",
                        new Vector2(-200, 100), new Vector2(180, 50), 26);
            var healthBar = CreateSlider(panel.transform, "HealthBar", new Vector2(80, 100),
                                         new Vector2(320, 30), Color.red);

            // ---- счётчик монстров ----
            var monstersGO = CreateLabel(panel.transform, "Монстров убито: 0",
                                         new Vector2(0, 20), new Vector2(560, 60), 30);
            var monstersTmp = monstersGO.GetComponent<TextMeshProUGUI>();

            // ---- счётчик соли ----
            var saltGO = CreateLabel(panel.transform, "Соль: 0/50 кг",
                                     new Vector2(0, -80), new Vector2(560, 60), 32);
            var saltTmp = saltGO.GetComponent<TextMeshProUGUI>();

            var hudCtrl = canvasGO.AddComponent<HUDController>();
            SetField(hudCtrl, "healthBar",          healthBar);
            SetField(hudCtrl, "monsterCounterText", monstersTmp);
            SetField(hudCtrl, "saltCounterText",    saltTmp);

            Undo.RegisterCreatedObjectUndo(canvasGO, "Create HUD Canvas");
            return canvasGO;
        }

        // -------- canvas / event system helpers --------

        private static GameObject CreateWorldCanvas(string name, Vector2 sizeInPixels, float worldScale)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            var rt = (RectTransform)go.transform;
            rt.sizeDelta = sizeInPixels;
            rt.localScale = Vector3.one * worldScale;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 2f;

            // Tracked Device Graphic Raycaster (XR) — через рефлексию, чтобы скрипт
            // компилировался даже если пакет XR Interaction Toolkit не установлен.
            var rcType = System.Type.GetType(
                "UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster, Unity.XR.Interaction.Toolkit");
            if (rcType != null)
            {
                go.AddComponent(rcType);
            }
            else
            {
                Debug.LogWarning("[SaltEmpire] XR Interaction Toolkit не найден — добавлен обычный GraphicRaycaster. " +
                                 "Установите пакет com.unity.xr.interaction.toolkit и замените компонент вручную.");
                go.AddComponent<GraphicRaycaster>();
            }
            return go;
        }

        private static void EnsureEventSystem()
        {
            var existing = Object.FindObjectOfType<EventSystem>();
            if (existing == null)
            {
                var go = new GameObject("EventSystem");
                existing = go.AddComponent<EventSystem>();
            }

            var xrType = System.Type.GetType(
                "UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule, Unity.XR.Interaction.Toolkit");
            if (xrType == null)
            {
                if (existing.GetComponent<StandaloneInputModule>() == null)
                    existing.gameObject.AddComponent<StandaloneInputModule>();
                Debug.LogWarning("[SaltEmpire] XR Interaction Toolkit не найден — на EventSystem остался StandaloneInputModule.");
                return;
            }

            if (existing.GetComponent(xrType) != null) return;

            var legacy = existing.GetComponent<StandaloneInputModule>();
            if (legacy != null) Object.DestroyImmediate(legacy);
            existing.gameObject.AddComponent(xrType);
        }

        private static void EnsurePlayerStats()
        {
            if (Object.FindObjectOfType<PlayerStats>() != null) return;
            var go = new GameObject("Player (Stats)");
            go.AddComponent<PlayerStats>();
        }

        // -------- UI primitive builders --------

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static GameObject CreateTitle(Transform parent, string text,
                                              Vector2 anchoredPos, Vector2 size, int fontSize)
        {
            return CreateLabel(parent, text, anchoredPos, size, fontSize, TextAlignmentOptions.Center, true);
        }

        private static GameObject CreateLabel(Transform parent, string text,
                                              Vector2 anchoredPos, Vector2 size, int fontSize,
                                              TextAlignmentOptions align = TextAlignmentOptions.Midline,
                                              bool bold = false)
        {
            var go = new GameObject(text, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = Color.white;
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            return go;
        }

        private static Button CreateButton(Transform parent, string name, string label,
                                           Vector2 anchoredPos, Vector2? size = null)
        {
            var actualSize = size ?? new Vector2(420, 90);

            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
                                    typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = actualSize;

            var img = go.GetComponent<Image>();
            img.color = new Color(0.20f, 0.36f, 0.55f, 1f);

            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.normalColor      = new Color(0.20f, 0.36f, 0.55f, 1f);
            colors.highlightedColor = new Color(0.28f, 0.48f, 0.72f, 1f);
            colors.pressedColor     = new Color(0.14f, 0.26f, 0.42f, 1f);
            colors.selectedColor    = new Color(0.28f, 0.48f, 0.72f, 1f);
            colors.disabledColor    = new Color(0.30f, 0.30f, 0.30f, 0.6f);
            button.colors = colors;

            // подпись
            var textGO = new GameObject("Label", typeof(RectTransform));
            textGO.transform.SetParent(go.transform, false);
            var textRT = (RectTransform)textGO.transform;
            textRT.anchorMin = Vector2.zero;
            textRT.anchorMax = Vector2.one;
            textRT.offsetMin = Vector2.zero;
            textRT.offsetMax = Vector2.zero;

            var tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 36;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            return button;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 anchoredPos,
                                           Vector2? size = null, Color? fillColor = null)
        {
            var actualSize = size ?? new Vector2(640, 40);

            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = actualSize;

            // Background
            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            var bgRT = (RectTransform)bg.transform;
            bgRT.anchorMin = new Vector2(0, 0.25f);
            bgRT.anchorMax = new Vector2(1, 0.75f);
            bgRT.offsetMin = Vector2.zero;
            bgRT.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.18f, 0.18f, 0.20f, 1f);

            // Fill area
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRT = (RectTransform)fillArea.transform;
            faRT.anchorMin = new Vector2(0, 0.25f);
            faRT.anchorMax = new Vector2(1, 0.75f);
            faRT.offsetMin = new Vector2(10, 0);
            faRT.offsetMax = new Vector2(-10, 0);

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fillRT = (RectTransform)fill.transform;
            fillRT.anchorMin = Vector2.zero;
            fillRT.anchorMax = new Vector2(1, 1);
            fillRT.offsetMin = Vector2.zero;
            fillRT.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = fillColor ?? new Color(0.32f, 0.62f, 0.90f, 1f);

            // Handle
            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRT = (RectTransform)handleArea.transform;
            haRT.anchorMin = new Vector2(0, 0);
            haRT.anchorMax = new Vector2(1, 1);
            haRT.offsetMin = new Vector2(10, 0);
            haRT.offsetMax = new Vector2(-10, 0);

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            var handleRT = (RectTransform)handle.transform;
            handleRT.sizeDelta = new Vector2(24, 0);
            handle.GetComponent<Image>().color = Color.white;

            var slider = go.GetComponent<Slider>();
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.fillRect = fillRT;
            slider.handleRect = handleRT;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.75f;
            return slider;
        }

        // -------- helpers: serialized fields + UnityEvents --------

        /// <summary>Записывает значение в [SerializeField]-приватное поле через SerializedObject.</summary>
        private static void SetField(Object target, string fieldName, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                Debug.LogWarning($"[SaltEmpire] Не найдено поле '{fieldName}' на {target.GetType().Name}");
                return;
            }
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Подключает метод контроллера к Button.onClick как persistent listener.</summary>
        private static void AddPersistentClick(Button button, MonoBehaviour target, string methodName)
        {
            if (button == null || target == null) return;
            var action = (UnityEngine.Events.UnityAction)System.Delegate.CreateDelegate(
                typeof(UnityEngine.Events.UnityAction), target, methodName);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, action);
        }
    }
}
#endif
