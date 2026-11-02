using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Endings;
namespace Undertow.EditorTools
{
    [InitializeOnLoad] public static class QtePlayChecks
    {
        static QtePlayChecks() { if (System.IO.File.Exists("Artifacts/QtePlay.running")) EditorApplication.update += Tick; }
        static int phase;
        static bool resolved;
        public static void Start()
        {
            phase = 0; resolved = false; System.IO.File.WriteAllText("Artifacts/QtePlay.running", "running");
            EditorSceneManager.OpenScene("Assets/_Undertow/Scenes/Game/QtePrototype.unity");
            EditorApplication.update += Tick;
            EditorApplication.isPlaying = true;
        }
        static void Tick()
        {
            try
            {
                if (!EditorApplication.isPlaying) return;
                if (phase == 0)
                {
                    var qte = UnityEngine.Object.FindFirstObjectByType<PrototypeQte>();
                    if (!qte) return;
                    qte.Resolved += success => { if (!success) throw new Exception("Success event incorrect"); resolved = true; };
                    qte.Resolve(true);
                    phase = 1;
                }
                else if (phase == 1 && SceneManager.GetActiveScene().name == "EndingHospital")
                {
                    if (!resolved) throw new Exception("Success callback missing");
                    phase = 2; resolved = false;
                    SceneManager.LoadScene("QtePrototype");
                }
                else if (phase == 2 && SceneManager.GetActiveScene().name == "QtePrototype")
                {
                    var qte = UnityEngine.Object.FindFirstObjectByType<PrototypeQte>();
                    if (!qte) return;
                    qte.Resolved += success => { if (success) throw new Exception("Failure event incorrect"); resolved = true; };
                    qte.Resolve(false);
                    phase = 3;
                }
                else if (phase == 3 && SceneManager.GetActiveScene().name == "EndingDeath")
                {
                    if (!resolved) throw new Exception("Failure callback missing");
                    Debug.Log("QTE_PLAY_CHECKS_PASS");
                    EditorApplication.update -= Tick; System.IO.File.Delete("Artifacts/QtePlay.running");
                    EditorApplication.Exit(0);
                }
            }
            catch(Exception e)
            {
                Debug.LogException(e);
                EditorApplication.update -= Tick; System.IO.File.Delete("Artifacts/QtePlay.running");
                EditorApplication.Exit(1);
            }
        }
    }
}
