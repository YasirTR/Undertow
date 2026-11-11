using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Undertow.UI;

namespace Undertow.Endings
{
    public sealed class PrototypeQte : MonoBehaviour
    {
        public string successScene = "Assets/_Undertow/Scenes/Game/EndingHospital.unity";
        public string failureScene = "Assets/_Undertow/Scenes/Game/EndingDeath.unity";
        [Min(1)] public int requiredPresses = 8;
        [Min(0.1f)] public float durationSeconds = 6f;
        public Key key = Key.Space;
        public Key beginKey = Key.F8;
        public bool startOnEnable = true;
        public event Action<bool> Resolved;
        public int Presses { get; private set; }
        public float Remaining { get; private set; }
        public bool Running { get; private set; }
        public bool Finished { get; private set; }
        bool loading;

        void OnEnable() { if (startOnEnable) StartQte(); }
        public void StartQte()
        {
            Presses = 0;
            Remaining = Mathf.Max(0.1f, durationSeconds);
            Finished = false;
            loading = false;
            Running = true;
        }
        void Update()
        {
            if (!Running && !Finished && Keyboard.current != null && Keyboard.current[beginKey].wasPressedThisFrame) StartQte();
            if (!Running || Finished || MenuController.BlocksGameplay) return;
            Remaining = Mathf.Max(0f, Remaining - Time.unscaledDeltaTime);
            if (Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame)
            {
                Presses++;
                if (Presses >= Mathf.Max(1, requiredPresses)) { Resolve(true); return; }
            }
            if (Remaining <= 0f) Resolve(false);
        }
        public void Resolve(bool success)
        {
            if (Finished || !Running) return;
            Finished = true;
            Running = false;
            Resolved?.Invoke(success);
            var path = success ? successScene : failureScene;
            if (loading || !Application.CanStreamedLevelBeLoaded(path))
            {
                Debug.LogError("QTE result scene missing from Build Settings: " + path);
                return;
            }
            loading = true;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(path);
        }
        void OnGUI()
        {
            if (!Running && !Finished && !startOnEnable) { GUI.Box(new Rect(20,20,230,45), "QTE başlat: " + beginKey, Undertow.UI.GameTypography.Style(GUI.skin.box)); return; }
            if (!Running || Finished) return;
            var area = new Rect(Screen.width * .25f, Screen.height * .72f, Screen.width * .5f, 130f);
            var label = Undertow.UI.GameTypography.Style(GUI.skin.label);
            GUILayout.BeginArea(area, GUI.skin.box);
            GUILayout.Label("YARDIM İSTE — " + key + " tuşuna bas", label);
            GUILayout.Label("İlerleme: " + Presses + " / " + requiredPresses, label);
            GUILayout.Label("Kalan süre: " + Remaining.ToString("F1") + " sn", label);
            GUILayout.EndArea();
        }
    }
}
