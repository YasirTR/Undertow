using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace Undertow.Endings
{
    public sealed class PrototypeEndingScreen : MonoBehaviour
    {
        public string title;
        public string description;
        public string menuScene = "Assets/_Undertow/Scenes/Game/MainMenu.unity";
        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && Application.CanStreamedLevelBeLoaded(menuScene))
                SceneManager.LoadScene(menuScene);
        }
        void OnGUI()
        {
            var rect = new Rect(Screen.width * .2f, Screen.height * .35f, Screen.width * .6f, 180f);
            var label = Undertow.UI.GameTypography.Style(GUI.skin.label);
            label.wordWrap = true;
            GUILayout.BeginArea(rect, GUI.skin.box);
            GUILayout.Label(title, label);
            GUILayout.Label(description, label);
            GUILayout.Label("Enter: Ana menü", label);
            GUILayout.EndArea();
        }
    }
}
