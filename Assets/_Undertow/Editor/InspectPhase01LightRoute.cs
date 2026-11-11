using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Undertow.Interaction;

namespace Undertow.EditorTools
{
    public static class InspectPhase01LightRoute
    {
        [Serializable] public class Entry { public string name; public Vector3 position; public Vector3 min; public Vector3 max; }
        [Serializable] public class Report { public Entry[] objects; }
        [MenuItem("Undertow/Lighting/Inspect Phase01 route %#l")]
        public static void Inspect()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
            var entries = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(t=>t.gameObject.scene == scene && (t.GetComponent<Collider>() != null ||
                    t.GetComponent<Light>() != null || t.GetComponent<InteractionTarget>() != null ||
                    t.name.IndexOf("Player", StringComparison.OrdinalIgnoreCase) >= 0))
                .Select(t=>{ var c=t.GetComponent<Collider>(); return new Entry { name=t.name, position=t.position,
                    min=c == null ? t.position : c.bounds.min, max=c == null ? t.position : c.bounds.max }; }).ToArray();
            Directory.CreateDirectory("Artifacts");
            File.WriteAllText("Artifacts/Phase01LightRoute.json", JsonUtility.ToJson(new Report { objects=entries }, true));
            Debug.Log("UNDERTOW_LIGHT_ROUTE_LAYOUT_RECORDED count="+entries.Length);
        }
    }
}
