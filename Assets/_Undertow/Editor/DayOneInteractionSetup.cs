using System;
using System.IO;
using System.Linq;
using Undertow.Interaction;
using Undertow.Progression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    // Explicit, scene-local setup. Never runs without a request or menu selection.
    [InitializeOnLoad]
    public static class DayOneInteractionSetup
    {
        const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
        const string Request = "Temp/UndertowDayOneProps.request";
        const string TestKey = "Undertow.DayOneProps.Check";
        const string Report = "Artifacts/DayOneProps/Checks.txt";
        static int startFrame, step;
        static double started;
        static bool previousBackground;
        static DayOneInteractionSetup()
        {
            if (File.Exists(Request)) EditorApplication.delayCall += ApplyRequested;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(TestKey, false))
                {
                    startFrame = Time.frameCount; step = 0; started = EditorApplication.timeSinceStartup;
                    previousBackground = Application.runInBackground; Application.runInBackground = true;
                    EditorApplication.update += CheckPlay;
                }
                if (state == PlayModeStateChange.ExitingPlayMode)
                {
                    EditorApplication.update -= CheckPlay;
                    if (SessionState.GetBool(TestKey, false)) Application.runInBackground = previousBackground;
                    SessionState.SetBool(TestKey, false);
                }
            };
        }
        public static bool Blocked(InteractionTarget t) => t != null && t.stableId != null &&
            (t.stableId.StartsWith("home.drawer.") || t.stableId.StartsWith("home.wardrobe.") || t.stableId.StartsWith("home.search."));
        static void ApplyRequested()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += ApplyRequested; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(Request);
            try { Apply(); }
            catch (Exception e) { Directory.CreateDirectory("Artifacts/DayOneProps"); File.WriteAllText(Report, "FAIL setup: " + e); Debug.LogException(e); }
        }
        [MenuItem("Undertow/Progression/Set up day 1 powder and closed storage")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var other = SceneManager.GetSceneAt(i);
                if (other.path != ScenePath && other.isDirty) throw new InvalidOperationException("Other dirty scene preserved; save it before setup.");
            }
            var scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            SceneManager.SetActiveScene(scene);
            Directory.CreateDirectory("Artifacts/DayOneProps");
            if (!File.Exists("Artifacts/DayOneProps/Before.unity")) EditorSceneManager.SaveScene(scene, "Artifacts/DayOneProps/Before.unity", true);
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
            var targets = all.Select(t => t.GetComponent<InteractionTarget>()).Where(t => t != null).ToArray();
            var blocked = targets.Where(Blocked).ToArray();
            if (blocked.Length < 5) throw new InvalidOperationException("Storage targets not found.");
            foreach (var t in blocked)
            {
                Undo.RecordObject(t, "Disable day-one storage interactions"); t.available = false; t.enabled = false;
            }
            foreach (var conditions in all.Select(t => t.GetComponent<GddInteractionConditionsPrototype>()).Where(t => t != null))
            {
                var so = new SerializedObject(conditions); var rules = so.FindProperty("rules");
                for (int i = rules.arraySize - 1; i >= 0; i--)
                    if (Blocked(rules.GetArrayElementAtIndex(i).FindPropertyRelative("target").objectReferenceValue as InteractionTarget)) rules.DeleteArrayElementAtIndex(i);
                so.ApplyModifiedProperties();
            }
            var interactor = all.Select(t => t.GetComponent<PlayerInteractor>()).Single(p => p != null);
            Undo.RecordObject(interactor, "Keep day-one E-only interaction prompt"); interactor.onlyInteractionKey = true;
            var progression = all.Select(t => t.GetComponent<PrototypeDayProgression>()).Single(p => p != null);
            var cabinet = all.Single(t => t.name == "Dressed_DrawerCabinet");
            var cabinetBounds = BoundsOf(cabinet);
            var powder = all.Single(t => t.name == "pudrapaketi");
            var root = all.FirstOrDefault(t => t.name == "DayOne_PowderInteraction");
            if (root == null)
            {
                root = new GameObject("DayOne_PowderInteraction").transform;
                Undo.RegisterCreatedObjectUndo(root.gameObject, "Add day-one powder interaction root");
                root.position = powder.position; root.SetParent(powder.parent, true);
                Undo.SetTransformParent(powder, root, "Separate powder visual and interaction");
            }
            var bounds = BoundsOf(powder);
            Undo.RecordObject(root, "Place powder on cabinet");
            root.position += new Vector3(cabinetBounds.center.x + .1f - bounds.center.x,
                cabinetBounds.max.y + .015f - bounds.min.y, cabinetBounds.center.z - .1f - bounds.center.z);
            powder.gameObject.SetActive(true); root.gameObject.SetActive(true);
            bounds = BoundsOf(powder);
            var collider = root.GetComponent<BoxCollider>();
            if (collider == null) collider = Undo.AddComponent<BoxCollider>(root.gameObject);
            collider.center = root.InverseTransformPoint(bounds.center); collider.size = bounds.size + Vector3.one * .025f;
            var target = root.GetComponent<InteractionTarget>();
            if (target == null) target = Undo.AddComponent<InteractionTarget>(root.gameObject);
            var consumption = root.GetComponent<DrugUseOnInteraction>();
            if (consumption == null) consumption = Undo.AddComponent<DrugUseOnInteraction>(root.gameObject);
            foreach (var nested in powder.GetComponentsInChildren<InteractionTarget>(true)) Undo.DestroyObjectImmediate(nested);
            target.enabled = true;
            target.stableId = "home.drug.use"; target.displayName = "Pudra şekeri"; target.description = "";
            target.kind = InteractionKind.Action; target.available = true; target.visual = powder.gameObject;
            var drugSo = new SerializedObject(consumption);
            drugSo.FindProperty("progression").objectReferenceValue = progression;
            drugSo.FindProperty("target").objectReferenceValue = target;
            drugSo.FindProperty("requiredDay").intValue = 1; drugSo.ApplyModifiedProperties();
            EditorUtility.SetDirty(target); EditorUtility.SetDirty(collider);
            Require(all.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) == 0, "Missing scene scripts.");
            Require(bounds.min.y > cabinetBounds.max.y && bounds.max.x < cabinetBounds.max.x && bounds.min.x > cabinetBounds.min.x, "Powder is not above cabinet.");
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            File.WriteAllText(Report, "PASS setup: blocked=" + blocked.Length + "; powder=" + bounds + "; cabinet=" + cabinetBounds + "\n");
            Selection.activeGameObject = root.gameObject;
            SessionState.SetBool(TestKey, true); EditorApplication.EnterPlaymode();
        }
        static Bounds BoundsOf(Transform t)
        {
            var renderers = t.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) throw new InvalidOperationException("No renderers: " + t.name);
            var bounds = renderers[0].bounds;
            foreach (var r in renderers.Skip(1)) bounds.Encapsulate(r.bounds);
            return bounds;
        }
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static void CheckPlay()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - started > 40) throw new TimeoutException("Day-one Play check timed out.");
                if (Time.frameCount - startFrame < 15) return;
                var targets = UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (var t in targets.Where(Blocked))
                    Require(!t.available && !t.TryInteract(false, out _) && !t.TryInteract(true, out _) && !t.IsMoving, "Storage still usable: " + t.stableId);
                var package = targets.Single(t => t.stableId == "home.drug.use");
                var progression = UnityEngine.Object.FindFirstObjectByType<PrototypeDayProgression>();
                var mirror = targets.Single(t => t.stableId == "home.mirror");
                var interactor = UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>();
                var center = package.GetComponent<BoxCollider>().bounds.center;
                if (step == 0)
                {
                    Require(!progression.DrugConsumed, "Consumption occurred before package interaction.");
                    var controller = interactor.GetComponent<Undertow.Player.BlockoutFirstPerson>();
                    if (controller != null) controller.enabled = false;
                    interactor.transform.position = new Vector3(center.x, .05f, center.z - 1.6f);
                    interactor.view.transform.position = interactor.transform.position + Vector3.up * 1.62f;
                    interactor.view.transform.LookAt(center); Physics.SyncTransforms();
                    Require(interactor.FindTarget() == package, "Player ray cannot reach powder on cabinet.");
                    Require(package.GetComponentsInChildren<Renderer>().All(r => r.sharedMaterials.All(m => m != null && m.shader.isSupported)), "Unsupported powder material.");
                    if (Undertow.UI.MenuController.Instance != null) Undertow.UI.MenuController.Instance.Resume();
                    Cursor.lockState = CursorLockMode.Locked;
                    EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
                    startFrame = Time.frameCount; step = 1; return;
                }
                if (step == 1)
                {
                    interactor.view.transform.LookAt(center); Cursor.lockState = CursorLockMode.Locked;
                    ScreenCapture.CaptureScreenshot("Artifacts/DayOneProps/PowderE.png");
                    startFrame = Time.frameCount; step = 11; return;
                }
                if (step == 11)
                {
                    Require(package.TryInteract(false, out _) && progression.DrugConsumed && !package.gameObject.activeSelf, "Powder did not consume exactly once.");
                    package.gameObject.SetActive(true);
                    Require(!package.available && !package.TryInteract(false, out _), "Consumed powder can be reused.");
                    package.gameObject.SetActive(false);
                    startFrame = Time.frameCount; step = 2; return;
                }
                // Mirror consumption/fade progression is checked separately by DayOneMirrorChecks.
                File.AppendAllText(Report, "PASS Play: advancing frames=" + Time.frameCount + "; drawer/wardrobe E/F blocked before/after consumption; player ray reaches powder; one-use consumption. Mirror flow has a separate check.\n");
                EditorApplication.ExitPlaymode();
            }
            catch (Exception e)
            {
                File.AppendAllText(Report, "FAIL Play step=" + step + ": " + e + "\n");
                Debug.LogException(e); EditorApplication.ExitPlaymode();
            }
        }
    }
}




