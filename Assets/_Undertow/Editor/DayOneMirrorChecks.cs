using System;
using System.IO;
using System.Linq;
using System.Text;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.Progression;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class DayOneMirrorChecks
    {
        const string Request = "Temp/UndertowDayOneToTwo.request";
        const string Key = "Undertow.DayOneToTwo";
        const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
        const string NextPath = "Assets/_Undertow/Scenes/Sandbox/Yasir/day 2.unity";
        const string Report = "Artifacts/DayOneProps/DayOneToTwo.txt";
        static int frame, step, variant, loads;
        static double started, pauseStarted;
        static float lastBlack;
        static StringBuilder result;
        static DayOneMirrorChecks()
        {
            if (File.Exists(Request)) EditorApplication.delayCall += Start;
            SceneManager.sceneLoaded += (scene, mode) =>
            {
                if (SessionState.GetBool(Key, false) && scene.path == NextPath) loads++;
            };
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key, false))
                {
                    Application.runInBackground = true;
                    frame = Time.frameCount; step = variant = loads = 0; started = EditorApplication.timeSinceStartup;
                    result = new StringBuilder(); EditorApplication.update += Tick;
                }
                if (state == PlayModeStateChange.ExitingPlayMode)
                {
                    EditorApplication.update -= Tick;
                    if (SessionState.GetBool(Key, false)) Application.runInBackground = SessionState.GetBool(Key + "Background", false);
                    SessionState.SetBool(Key, false);
                }
            };
        }
        static void Start()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Start; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(Request);
            if (SceneManager.GetActiveScene().path != ScenePath) throw new InvalidOperationException("Open day 1 first.");
            var scene = SceneManager.GetActiveScene();
            Directory.CreateDirectory("Artifacts/DayOneProps");
            EditorSceneManager.SaveScene(scene, "Artifacts/DayOneProps/BeforeDayTwoLink.unity", true);
            var conditions = UnityEngine.Object.FindFirstObjectByType<GddInteractionConditionsPrototype>();
            var so = new SerializedObject(conditions); var rules = so.FindProperty("rules");
            bool linked = false;
            for (int i = 0; i < rules.arraySize; i++)
            {
                var rule = rules.GetArrayElementAtIndex(i);
                var target = rule.FindPropertyRelative("target").objectReferenceValue as InteractionTarget;
                if (target == null || target.stableId != "home.mirror") continue;
                rule.FindPropertyRelative("nextScenePath").stringValue = NextPath; linked = true;
            }
            Require(linked, "Day-one mirror rule missing."); so.ApplyModifiedProperties();
            var buildScenes = EditorBuildSettings.scenes.ToList();
            foreach (var path in new[] { ScenePath, NextPath })
            {
                Require(AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null, "Scene asset missing: " + path);
                var entry = buildScenes.FirstOrDefault(s => s.path == path);
                if (entry == null) buildScenes.Add(new EditorBuildSettingsScene(path, true)); else entry.enabled = true;
            }
            EditorBuildSettings.scenes = buildScenes.ToArray();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            SessionState.SetBool(Key + "Background", Application.runInBackground);
            SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode();
        }
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static void SetRuntimeNextPath(GddInteractionConditionsPrototype conditions, string path)
        {
            var so = new SerializedObject(conditions); var rules = so.FindProperty("rules");
            for (int i = 0; i < rules.arraySize; i++)
            {
                var rule = rules.GetArrayElementAtIndex(i);
                if ((rule.FindPropertyRelative("target").objectReferenceValue as InteractionTarget)?.stableId == "home.mirror")
                    rule.FindPropertyRelative("nextScenePath").stringValue = path;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - started > 55) throw new TimeoutException("Day-one to day-two check timed out.");
                if (Time.frameCount - frame < 15) return;
                if (step == 5)
                {
                    Require(SceneManager.GetActiveScene().path == NextPath && loads == 1 && lastBlack >= .999f, "Day two did not load once after full black.");
                    var flow = UnityEngine.Object.FindFirstObjectByType<DayTwoFlow>();
                    Require(flow != null && flow.enabled && flow.interactor != null && flow.firstPersonCamera.enabled, "Day-two flow/camera references failed.");
                    if (flow.CurrentStep == DayTwoFlow.Step.Waking) return;
                    Require(flow.CurrentStep == DayTwoFlow.Step.Mirror && flow.mirror.available && flow.player.GetComponent<Undertow.Player.BlockoutFirstPerson>().enabled, "Day-two wake did not restore FPS/mirror gate.");
                    result.AppendLine("PASS day1 -> day2: single scene load at black=" + lastBlack + "; step=" + flow.CurrentStep + "; frames=" + Time.frameCount);
                    File.WriteAllText(Report, result.ToString()); EditorApplication.ExitPlaymode(); return;
                }
                if (SceneManager.GetActiveScene().path == NextPath) { frame = Time.frameCount; step = 5; return; }
                var targets = UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                var mirror = targets.Single(t => t.stableId == "home.mirror");
                var progression = UnityEngine.Object.FindFirstObjectByType<PrototypeDayProgression>();
                var conditions = UnityEngine.Object.FindFirstObjectByType<GddInteractionConditionsPrototype>();
                var player = UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>();
                player.GetComponent<Undertow.Player.BlockoutFirstPerson>().enabled = false;
                foreach (var t in targets.Where(DayOneInteractionSetup.Blocked)) Require(!t.available && !t.TryInteract(false, out _), "Storage became usable.");
                var fade = UnityEngine.Object.FindObjectsByType<CanvasGroup>(FindObjectsSortMode.None).FirstOrDefault(g => g.name == "GddDayFade");
                if (fade != null) lastBlack = fade.alpha;
                if (step == 0)
                {
                    MenuController.Instance?.Resume();
                    Require(!mirror.available && !mirror.TryInteract(false, out _), "Mirror usable before consumption.");
                    if (variant == 0) SetRuntimeNextPath(conditions, "");
                    var powder = targets.Single(t => t.stableId == "home.drug.use");
                    player.transform.position = new Vector3(powder.transform.position.x, .05f, powder.transform.position.z - 1.6f);
                    Require(powder.TryInteract(false, out _) && progression.DrugConsumed, "Powder consumption failed.");
                    frame = Time.frameCount; step = 1; return;
                }
                if (step == 1)
                {
                    var planar = UnityEngine.Object.FindFirstObjectByType<PlanarMirror>(); var point = planar.surface.bounds.center;
                    player.view.transform.position = point + planar.transform.forward * 1.2f + Vector3.up * .12f;
                    player.view.transform.LookAt(point); Physics.SyncTransforms();
                    Require(mirror.available && player.FindTarget() == mirror && mirror.TryInteract(false, out _), "Visible mirror interaction failed.");
                    Require(!mirror.TryInteract(false, out _), "Mirror transition triggered twice.");
                    frame = Time.frameCount; step = 2; return;
                }
                if (step == 2 && variant == 0)
                {
                    if (progression.CurrentDay == 1) return;
                    Require(progression.CurrentDay == 2 && loads == 0, "Empty next path broke legacy day counter.");
                    result.AppendLine("PASS empty-path regression: same-scene day=2; no scene load; storage stays blocked.");
                    variant = 1; step = 0; frame = Time.frameCount; lastBlack = 0;
                    SceneManager.LoadScene(ScenePath, LoadSceneMode.Single); return;
                }
                if (step == 2 && variant == 1)
                {
                    if (fade == null || fade.alpha < .999f) return;
                    Require(MenuController.Instance != null, "Pause controller missing.");
                    MenuController.Instance.Pause(); pauseStarted = EditorApplication.timeSinceStartup; step = 3; return;
                }
                if (step == 3)
                {
                    if (EditorApplication.timeSinceStartup - pauseStarted < .5) return;
                    Require(loads == 0 && fade != null && fade.alpha >= .999f, "Scene loaded while paused at black.");
                    result.AppendLine("PASS pause: next scene not loaded during black hold.");
                    MenuController.Instance.Resume(); step = 4;
                }
            }
            catch (Exception error)
            {
                MenuController.Instance?.Resume(); File.WriteAllText(Report, result + "\nFAIL step=" + step + ": " + error);
                Debug.LogException(error); EditorApplication.ExitPlaymode();
            }
        }
    }
}
