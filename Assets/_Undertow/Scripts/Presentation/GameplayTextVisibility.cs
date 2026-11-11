using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.Presentation
{
    /// <summary>Hides blockout explanation labels without touching authored menus or interaction keys.</summary>
    public static class GameplayTextVisibility
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            SceneManager.sceneLoaded -= HideBlockoutLabels;
            SceneManager.sceneLoaded += HideBlockoutLabels;
        }

        private static void HideBlockoutLabels(Scene scene, LoadSceneMode mode)
        {
            foreach (var root in scene.GetRootGameObjects())
                foreach (var text in root.GetComponentsInChildren<TextMesh>(true))
                {
                    if (!text.name.StartsWith("Label_", System.StringComparison.Ordinal)) continue;
                    var renderer = text.GetComponent<Renderer>();
                    if (renderer != null) renderer.enabled = false;
                }
        }
    }
}
