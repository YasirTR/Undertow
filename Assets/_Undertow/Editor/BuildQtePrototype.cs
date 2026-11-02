using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Endings;

namespace Undertow.EditorTools
{
    public static class BuildQtePrototype
    {
        const string Folder = "Assets/_Undertow/Scenes/Game/";
        [MenuItem("Undertow/Endings/Create QTE prototype")]
        public static void Create()
        {
            var names = new[] { "QtePrototype", "EndingHospital", "EndingDeath" };
            foreach (var name in names)
                if (System.IO.File.Exists(Folder + name + ".unity")) throw new InvalidOperationException("Existing scene: " + name);
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            foreach (var name in names)
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var camera = new GameObject("Main Camera").AddComponent<Camera>();
                camera.tag = "MainCamera";
                camera.backgroundColor = name == "EndingHospital" ? new Color(.86f,.9f,.92f) : new Color(.08f,.07f,.09f);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.gameObject.AddComponent<AudioListener>();
                if (name == "QtePrototype") new GameObject("QTE").AddComponent<PrototypeQte>();
                else
                {
                    var ending = new GameObject("Ending").AddComponent<PrototypeEndingScreen>();
                    ending.title = name == "EndingHospital" ? "Hastane — QTE başarılı" : "Boş sandalye — QTE başarısız";
                    ending.description = name == "EndingHospital" ? "Karakter hastane odasında gözlerini açar." : "O sabah aynanın karşısına kimse geçmedi.";
                }
                EditorSceneManager.SaveScene(scene, Folder + name + ".unity");
            }
            var scenes = EditorBuildSettings.scenes.ToList();
            foreach (var name in names) scenes.Add(new EditorBuildSettingsScene(Folder + name + ".unity", true));
            EditorBuildSettings.scenes = scenes.ToArray();
            EditorSceneManager.OpenScene(Folder + "QtePrototype.unity");
            Debug.Log("QTE_PROTOTYPE_CREATED");
        }
    }
}
