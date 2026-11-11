using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Undertow.UI
{
    [DefaultExecutionOrder(-200)]
    public sealed class MenuController : MonoBehaviour
    {
        public enum Page { Hidden, Home, Pause, Settings, Sound, Display, Credits }
        public static MenuController Instance { get; private set; }
        public static bool BlocksGameplay => Instance != null && (Instance.CurrentPage != Page.Hidden || Instance.loading);
        public bool gameplay;
        public string mainScene = "Assets/_Undertow/Scenes/Game/MainMenu.unity";
        public string gameScene = "Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity";
        public GameObject backdrop, pauseShade;
        public GameObject homePanel, pausePanel, settingsPanel, soundPanel, displayPanel, creditsPanel;
        public Slider masterSlider, musicSlider, effectsSlider, visualSlider;
        public Text masterValue, musicValue, effectsValue, visualValue, resolutionValue, fullscreenValue, status;
        public Page CurrentPage { get; private set; }
        private bool loading, fullscreen;
        private Page settingsReturnPage = Page.Settings;
        private int resolutionIndex;
        private readonly List<Vector2Int> resolutions = new List<Vector2Int>();

        private void Awake()
        {
            Instance = this;
            ConfigurePauseSettings();
            CurrentPage = gameplay ? Page.Hidden : Page.Home;
            MenuSettings.Apply();
        }
        private void Start()
        {
            InitializeDisplay();
            RefreshSliders();
            Show(gameplay ? Page.Hidden : Page.Home);
            if (!gameplay && PlayerPrefs.HasKey(MenuSettings.Prefix + "Width")) ApplyDisplay(false);
        }
        private void ConfigurePauseSettings()
        {
            if (pausePanel == null) return;
            bool hasSettings = false;
            foreach (var button in pausePanel.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            {
                // Older authored menus link their pause shortcut directly to Display.
                // Keep every other menu button and every unrelated callback intact.
                var label = button.GetComponentInChildren<UnityEngine.UI.Text>(true);
                bool displayShortcut = label != null && label.text.IndexOf("Görüntü", StringComparison.OrdinalIgnoreCase) >= 0;
                bool directDisplay = HasDisplayCallback(button);
                for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                    if (button.onClick.GetPersistentTarget(i) == this && button.onClick.GetPersistentMethodName(i) == nameof(OpenSettings)) hasSettings = true;
                if (!displayShortcut && !directDisplay) continue;
                button.onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
                button.onClick.AddListener(OpenSettings);
                if (label != null) label.text = "Ayarlar";
                hasSettings = true;
            }
            if (hasSettings) return;
            var existing = pausePanel.GetComponentsInChildren<UnityEngine.UI.Button>(true);
            if (existing.Length == 0) return;
            var template = existing[0];
            foreach (var candidate in existing)
                if (((RectTransform)candidate.transform).anchoredPosition.y < ((RectTransform)template.transform).anchoredPosition.y) template = candidate;
            var settings = Instantiate(template, template.transform.parent, false);
            settings.name = "Settings";
            ((RectTransform)settings.transform).anchoredPosition += Vector2.down * 80f;
            settings.onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
            settings.onClick.AddListener(OpenSettings);
            var text = settings.GetComponentInChildren<UnityEngine.UI.Text>(true);
            if (text != null) text.text = "Ayarlar";
        }
        private bool HasDisplayCallback(UnityEngine.UI.Button button)
        {
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                if (button.onClick.GetPersistentTarget(i) == this && button.onClick.GetPersistentMethodName(i) == nameof(OpenDisplay)) return true;
            return false;
        }
        private void Update()
        {
            if (!loading && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Back();
        }
        public void Show(Page page)
        {
            CurrentPage = page;
            homePanel.SetActive(page == Page.Home);
            pausePanel.SetActive(page == Page.Pause);
            settingsPanel.SetActive(page == Page.Settings);
            soundPanel.SetActive(page == Page.Sound);
            displayPanel.SetActive(page == Page.Display);
            creditsPanel.SetActive(page == Page.Credits);
            backdrop.SetActive(!gameplay && page != Page.Hidden);
            pauseShade.SetActive(gameplay && page != Page.Hidden);
            bool paused = gameplay && page != Page.Hidden;
            Time.timeScale = paused ? 0f : 1f;
            AudioListener.pause = paused;
            Cursor.lockState = page == Page.Hidden ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = page != Page.Hidden;
            status.text = "";
            var panel = page switch { Page.Home=>homePanel, Page.Pause=>pausePanel, Page.Settings=>settingsPanel,
                Page.Sound=>soundPanel, Page.Display=>displayPanel, Page.Credits=>creditsPanel, _=>null };
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                if (panel != null) EventSystem.current.SetSelectedGameObject(panel.GetComponentInChildren<Selectable>()?.gameObject);
            }
        }
        public void OpenSettings() { RefreshSliders(); Show(Page.Settings); }
        public void OpenSound() => OpenSettingsPanel(Page.Sound);
        public void OpenDisplay() => OpenSettingsPanel(Page.Display);

        private void OpenSettingsPanel(Page page)
        {
            settingsReturnPage = CurrentPage == Page.Home ? Page.Home : Page.Settings;
            RefreshSliders();
            Show(page);
        }
        public void OpenCredits() => Show(Page.Credits);
        public void Pause() { if (gameplay && !loading) Show(Page.Pause); }
        public void Resume() { if (gameplay && !loading) Show(Page.Hidden); }
        public void Back()
        {
            MenuSettings.Save();
            switch (CurrentPage)
            {
                case Page.Hidden: Pause(); break;
                case Page.Pause: Resume(); break;
                case Page.Sound: case Page.Display: Show(settingsReturnPage); break;
                case Page.Settings: case Page.Credits: Show(gameplay ? Page.Pause : Page.Home); break;
            }
        }
        public void Play() => Load(gameScene);
        public void MainMenu() => Load(mainScene);
        private void Load(string path)
        {
            if (loading) return;
            if (!Application.CanStreamedLevelBeLoaded(path)) { status.text = "Sahne açılamadı."; return; }
            loading = true; Time.timeScale = 1f; AudioListener.pause = false; MenuSettings.Save();
            status.text = "Yükleniyor…";
            StartCoroutine(LoadScene(path));
        }
        private IEnumerator LoadScene(string path)
        {
            yield return null;
            var operation = SceneManager.LoadSceneAsync(path);
            while (!operation.isDone) yield return null;
        }
        public void Quit()
        {
            MenuSettings.Save();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        private void OnApplicationFocus(bool focused) { if (!focused && gameplay && CurrentPage == Page.Hidden) Pause(); }
        private void OnApplicationQuit() => MenuSettings.Save();
        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null; Time.timeScale = 1f; AudioListener.pause = false;
        }
        public void SetMaster(float value) { MenuSettings.Set("Master",value); masterValue.text = Percent(value); }
        public void SetMusic(float value) { MenuSettings.Set("Music",value); musicValue.text = Percent(value); }
        public void SetEffects(float value) { MenuSettings.Set("Effects",value); effectsValue.text = Percent(value); }
        public void SetVisual(float value) { MenuSettings.Set("VisualEffects",value); visualValue.text = Percent(value); }
        private static string Percent(float value) => Mathf.RoundToInt(value*100) + "%";
        public void RefreshSliders()
        {
            masterSlider.SetValueWithoutNotify(MenuSettings.Master); masterValue.text=Percent(MenuSettings.Master);
            musicSlider.SetValueWithoutNotify(MenuSettings.Music); musicValue.text=Percent(MenuSettings.Music);
            effectsSlider.SetValueWithoutNotify(MenuSettings.Effects); effectsValue.text=Percent(MenuSettings.Effects);
            visualSlider.SetValueWithoutNotify(MenuSettings.VisualEffects); visualValue.text=Percent(MenuSettings.VisualEffects);
        }
        private void InitializeDisplay()
        {
            resolutions.Clear();
            foreach (var resolution in Screen.resolutions)
            {
                var size=new Vector2Int(resolution.width,resolution.height);
                if(size.x>=800 && size.y>=600 && !resolutions.Contains(size)) resolutions.Add(size);
            }
            var current=new Vector2Int(Mathf.Max(800,Screen.width),Mathf.Max(600,Screen.height));
            if(!resolutions.Contains(current)) resolutions.Add(current);
            resolutions.Sort((a,b)=>a.x==b.x ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
            var saved=new Vector2Int(PlayerPrefs.GetInt(MenuSettings.Prefix+"Width",current.x),PlayerPrefs.GetInt(MenuSettings.Prefix+"Height",current.y));
            resolutionIndex=Mathf.Max(0,resolutions.IndexOf(resolutions.Contains(saved) ? saved : current));
            fullscreen=PlayerPrefs.GetInt(MenuSettings.Prefix+"Fullscreen",Screen.fullScreen ? 1 : 0)==1;
            UpdateDisplayText();
        }
        public void PreviousResolution() { resolutionIndex=(resolutionIndex-1+resolutions.Count)%resolutions.Count; UpdateDisplayText(); }
        public void NextResolution() { resolutionIndex=(resolutionIndex+1)%resolutions.Count; UpdateDisplayText(); }
        public void ToggleFullscreen() { fullscreen=!fullscreen; UpdateDisplayText(); }
        private void UpdateDisplayText()
        {
            var size=resolutions[resolutionIndex]; resolutionValue.text=size.x+" × "+size.y;
            fullscreenValue.text=fullscreen ? "Tam ekran" : "Pencere";
        }
        public void ApplyDisplay() => ApplyDisplay(true);
        private void ApplyDisplay(bool save)
        {
            var size=resolutions[resolutionIndex];
            Screen.SetResolution(size.x,size.y,fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
            if(save)
            {
                PlayerPrefs.SetInt(MenuSettings.Prefix+"Width",size.x); PlayerPrefs.SetInt(MenuSettings.Prefix+"Height",size.y);
                PlayerPrefs.SetInt(MenuSettings.Prefix+"Fullscreen",fullscreen ? 1 : 0); MenuSettings.Save();
                status.text="Görüntü ayarları uygulandı.";
            }
        }
    }
}
