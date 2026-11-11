using System;
using System.IO;
using System.Linq;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.Progression;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class DayOneDoorLockSetup
{
    const string Path = "Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
    const string Output = "Artifacts/DayOneDoorLock", Key = "Undertow.DayOneDoorLock";
    static int frame, stage;
    static double deadline;
    static InteractionTarget door, package;
    static PrototypeDayProgression progression;
    static T[] All<T>() where T : Component => SceneManager.GetActiveScene().GetRootGameObjects()
        .SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
    static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    static DayOneDoorLockSetup()
    {
        EditorApplication.update += Poll;
        EditorApplication.playModeStateChanged += State;
    }
    static void Poll()
    {
        try
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating)
            {
                foreach (string action in new[] { "apply", "test" })
                {
                    string trigger = "Temp/DayOneDoorLock." + action;
                    if (!File.Exists(trigger)) continue;
                    File.Delete(trigger); Directory.CreateDirectory(Output);
                    Require(Enumerable.Range(0, SceneManager.sceneCount).All(i => !SceneManager.GetSceneAt(i).isDirty), "Unsaved scene preserved; save before setup/test.");
                    if (action == "apply") Apply(); else BeginTest();
                    break;
                }
            }
            if (EditorApplication.isPlaying && SessionState.GetBool(Key, false)) Tick();
        }
        catch (Exception e)
        {
            Directory.CreateDirectory(Output); File.WriteAllText(Output + "/Error.txt", e.ToString()); Debug.LogException(e);
            if (SessionState.GetBool(Key, false) && EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        }
    }
    static void Apply()
    {
        string initial = SceneManager.GetActiveScene().path;
        File.Copy(Path, Output + "/Before.unity", true);
        try
        {
            var scene = EditorSceneManager.OpenScene(Path, OpenSceneMode.Single);
            var use = All<DrugUseOnInteraction>().Single(u => u.gameObject.activeInHierarchy);
            var bedroom = All<InteractionTarget>().Single(t => t.gameObject.activeInHierarchy && t.stableId == "home.bedroom.door");
            Require(bedroom.canLock, "Bedroom door must support locking");
            var serialized = new SerializedObject(use);
            serialized.FindProperty("requiredLockedDoor").objectReferenceValue = bedroom;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            foreach (var interactor in All<PlayerInteractor>()) interactor.onlyInteractionKey = false;
            EditorSceneManager.MarkSceneDirty(scene); Require(EditorSceneManager.SaveScene(scene), "Save failed");
            File.WriteAllText(Output + "/Apply.txt", "PASS Day1 consumption requires home.bedroom.door closed+locked; F prompt enabled; existing canLock preserved.");
        }
        finally { if (!string.IsNullOrEmpty(initial)) EditorSceneManager.OpenScene(initial, OpenSceneMode.Single); }
    }
    static void BeginTest()
    {
        SessionState.SetString(Key + "Return", SceneManager.GetActiveScene().path);
        SessionState.SetBool(Key + "Background", Application.runInBackground);
        SessionState.SetBool(Key, true); Application.runInBackground = true;
        EditorSceneManager.OpenScene(Path, OpenSceneMode.Single); EditorApplication.EnterPlaymode();
    }
    static void State(PlayModeStateChange change)
    {
        if (!SessionState.GetBool(Key, false)) return;
        if (change == PlayModeStateChange.EnteredPlayMode)
        { stage = 0; frame = Time.frameCount; deadline = EditorApplication.timeSinceStartup + 90; }
        if (change == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Key, false); Application.runInBackground = SessionState.GetBool(Key + "Background", false);
            EditorSceneManager.OpenScene(SessionState.GetString(Key + "Return", Path), OpenSceneMode.Single);
        }
    }
    static void Tick()
    {
        Require(EditorApplication.timeSinceStartup < deadline, "Test timed out");
        if (Time.frameCount - frame < 25) return;
        MenuController.Instance?.Resume();
        if (stage == 0 && All<DayOneIntro>().Any(intro => intro.IsPlaying)) return;
        if (stage == 0)
        {
            door = All<InteractionTarget>().Single(t => t.gameObject.activeInHierarchy && t.stableId == "home.bedroom.door");
            package = All<InteractionTarget>().Single(t => t.gameObject.activeInHierarchy && t.stableId == "home.drug.use");
            progression = All<PrototypeDayProgression>().Single(p => p.isActiveAndEnabled);
            Require(All<PlayerInteractor>().All(p => !p.onlyInteractionKey), "F prompt hidden");
            foreach (var cc in All<CharacterController>()) cc.enabled = false;
            door.SetAvailable(true); door.Tick(2);
            if (door.IsOpen) { door.TryInteract(false, out _); door.Tick(2); }
            door.SetLocked(false);
            Require(door.TryInteract(false, out _), "Open request failed");
            Require(!package.TryInteract(false, out _) && !progression.DrugConsumed, "Consumed with moving door");
            door.Tick(2); Require(door.IsOpen, "Door not open");
            Require(!package.TryInteract(false, out _) && !progression.DrugConsumed, "Consumed with open door");
            door.SetAvailable(true); Require(door.TryInteract(false, out _), "Close request failed"); door.Tick(2);
            Require(!door.IsOpen && !door.IsMoving && !door.locked, "Door not closed/unlocked");
            Require(!package.TryInteract(false, out _) && !progression.DrugConsumed, "Consumed with unlocked door");
            // Even an externally raised Used signal cannot bypass the progression guard.
            package.completed.Invoke(package.stableId, "Used"); Require(!progression.DrugConsumed, "Forged event bypassed lock");
            door.SetAvailable(true); Require(door.TryInteract(true, out _) && door.locked, "F did not lock");
            Require(package.available, "Lock did not enable use");
            Require(door.TryInteract(true, out _) && !door.locked && !package.available, "Unlock did not revoke use");
            File.WriteAllText(Output + "/PlayChecks.txt", "PASS moving/open/closed-unlocked rejected; direct Used event rejected; F lock enables use; F unlock revokes it; F prompt visible.\n");
            var player = All<PlayerInteractor>().First(p => p.view != null);
            foreach (var driver in All<BlockoutFirstPerson>()) driver.enabled = false;
            var renderers = door.GetComponentsInChildren<Renderer>().Where(r => (r.gameObject.hideFlags & HideFlags.DontSave) == 0).ToArray();
            var bounds = renderers[0].bounds; foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            Vector3 direction = player.view.transform.position - bounds.center; direction.y = 0; direction.Normalize();
            player.view.transform.position = bounds.center + direction * 2.4f;
            player.view.transform.LookAt(bounds.center); player.view.fieldOfView = 65;
            frame = Time.frameCount; stage = 1; return;
        }
        if (stage == 1)
        {
            door.SetAvailable(true);
            var view = All<PlayerInteractor>().First(p => p.view != null).view;
            var rt = new RenderTexture(1280, 800, 24); var texture = new Texture2D(1280, 800, TextureFormat.RGB24, false);
            var oldTarget = view.targetTexture; var oldActive = RenderTexture.active;
            try
            {
                view.targetTexture = rt; view.Render(); RenderTexture.active = rt;
                texture.ReadPixels(new Rect(0, 0, 1280, 800), 0, 0); texture.Apply();
                File.WriteAllBytes(Output + "/DoorGlow.png", texture.EncodeToPNG());
            }
            finally { view.targetTexture = oldTarget; RenderTexture.active = oldActive; UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(texture); }
            Require(door.TryInteract(true, out _) && package.available, "Relock failed");
            Require(package.TryInteract(false, out _) && progression.DrugConsumed, "Locked-door consumption failed");
            Require(!package.gameObject.activeSelf && !package.TryInteract(false, out _), "Repeat consumption accepted");
            Require(All<Transform>().Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) == 0, "Missing script");
            File.AppendAllText(Output + "/PlayChecks.txt", "PASS locked-door consumption once; package disabled; no missing scripts; frames=" + Time.frameCount + ".\n");
            EditorApplication.ExitPlaymode(); stage = 2;
        }
    }
}
