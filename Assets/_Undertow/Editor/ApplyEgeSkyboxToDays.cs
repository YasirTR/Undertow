using System;
using System.IO;
using System.Linq;
using System.Text;
using Undertow.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class ApplyEgeSkyboxToDays
    {
        const string Request = "Temp/UndertowEgeSkyboxDays.request";
        const string Key = "Undertow.EgeSkyboxDays";
        const string MaterialPath = "Assets/_Undertow/Art/Skybox/UndertowOvercast.mat";
        const string Output = "Artifacts/EgeSkyboxDays";
        static int day, frame;
        static double started;
        static StringBuilder report;
        static string DayPath(int n) => "Assets/_Undertow/Scenes/Sandbox/Yasir/day " + n + ".unity";
        static ApplyEgeSkyboxToDays()
        {
            if (File.Exists(Request)) EditorApplication.delayCall += Apply;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key, false))
                {
                    Application.runInBackground = true; day = 1; frame = Time.frameCount;
                    started = EditorApplication.timeSinceStartup; report = new StringBuilder(); EditorApplication.update += Tick;
                }
                if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(Key, false))
                {
                    EditorApplication.update -= Tick; Application.runInBackground = SessionState.GetBool(Key + "Background", false);
                    SessionState.SetBool(Key, false); SessionState.SetBool(Key + "Restore", true);
                }
                if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Key + "Restore", false))
                {
                    SessionState.SetBool(Key + "Restore", false);
                    EditorApplication.delayCall += () => EditorSceneManager.OpenScene(SessionState.GetString(Key + "Original", DayPath(1)), OpenSceneMode.Single);
                }
            };
        }
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        static string EnvironmentState() => RenderSettings.ambientMode + "|" + RenderSettings.ambientLight + "|" + RenderSettings.ambientSkyColor + "|" + RenderSettings.ambientEquatorColor + "|" + RenderSettings.ambientGroundColor + "|" + RenderSettings.ambientIntensity + "|" + RenderSettings.reflectionIntensity + "|" + RenderSettings.fog + "|" + RenderSettings.fogColor + "|" + RenderSettings.fogMode + "|" + RenderSettings.fogDensity;
        static void Capture(string path, bool sky)
        {
            var obj = new GameObject("TemporarySkyboxReviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = obj.AddComponent<Camera>(); camera.enabled = false; camera.clearFlags = CameraClearFlags.Skybox; camera.fieldOfView = 75; camera.farClipPlane = 300;
            camera.transform.position = sky ? new Vector3(0, 18, 3) : new Vector3(-2, 2.2f, 4);
            camera.transform.LookAt(sky ? new Vector3(-25, 33, -34) : new Vector3(-2, 8, -8));
            var texture = new RenderTexture(960, 540, 24); var pixels = new Texture2D(960, 540, TextureFormat.RGB24, false); var oldActive = RenderTexture.active;
            try
            {
                camera.targetTexture = texture; camera.Render(); RenderTexture.active = texture;
                pixels.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); pixels.Apply(); File.WriteAllBytes(path, pixels.EncodeToPNG());
            }
            finally { camera.targetTexture = null; RenderTexture.active = oldActive; texture.Release(); UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(pixels); UnityEngine.Object.DestroyImmediate(obj); }
        }
        static void Apply()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Apply; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(Request); Directory.CreateDirectory(Output + "/Before");
            try
            {
                var sky = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
                Require(sky != null && sky.mainTexture != null && sky.shader.isSupported && !ShaderUtil.ShaderHasError(sky.shader), "Skybox asset/shader import failed.");
                SessionState.SetString(Key + "Original", SceneManager.GetActiveScene().path);
                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    var scene = SceneManager.GetSceneAt(i); if (!scene.isDirty) continue;
                    Require(Enumerable.Range(1, 4).Any(n => scene.path == DayPath(n)), "Unrelated dirty scene preserved; save it first.");
                    EditorSceneManager.SaveScene(scene);
                }
                var setup = new StringBuilder();
                for (int n = 1; n <= 4; n++)
                {
                    var scene = EditorSceneManager.OpenScene(DayPath(n), OpenSceneMode.Single);
                    EditorSceneManager.SaveScene(scene, Output + "/Before/day " + n + ".unity", true);
                    var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                    var protectedState = all.SelectMany(t => t.GetComponents<Component>()).Where(c => c != null && !(c is Camera)).ToDictionary(c => c, c => EditorJsonUtility.ToJson(c));
                    string environment = EnvironmentState(); RenderSettings.skybox = sky;
                    foreach (var camera in all.Select(t => t.GetComponent<Camera>()).Where(c => c != null && c.CompareTag("MainCamera")))
                    { Undo.RecordObject(camera, "Use imported skybox background"); camera.clearFlags = CameraClearFlags.Skybox; }
                    Require(EnvironmentState() == environment, "Lighting/fog changed during skybox assignment.");
                    foreach (var pair in protectedState) Require(pair.Key != null && EditorJsonUtility.ToJson(pair.Key) == pair.Value, "Scene component changed: " + pair.Key);
                    EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                    Require(AssetDatabase.GetDependencies(scene.path).Contains(MaterialPath), "Scene skybox dependency not saved.");
                    Capture(Output + "/Day" + n + "_Street.png", false); Capture(Output + "/Day" + n + "_Sky.png", true);
                    setup.AppendLine("PASS day " + n + ": skybox=" + MaterialPath + "; protected components=" + protectedState.Count + "; ambient/fog/reflection settings unchanged.");
                }
                File.WriteAllText(Output + "/Apply.txt", setup.ToString());
                EditorSceneManager.OpenScene(DayPath(1), OpenSceneMode.Single);
                SessionState.SetBool(Key + "Background", Application.runInBackground); SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode();
            }
            catch (Exception error) { File.WriteAllText(Output + "/Apply.txt", "FAIL: " + error); Debug.LogException(error); }
        }
        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - started > 60) throw new TimeoutException("Skybox day checks timed out.");
                if (Time.frameCount - frame < 30) return;
                var sky = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
                Require(SceneManager.GetActiveScene().path == DayPath(day), "Unexpected scene during skybox test.");
                Require(RenderSettings.skybox == sky && sky.mainTexture != null && sky.shader.isSupported && !ShaderUtil.ShaderHasError(sky.shader), "Runtime skybox invalid.");
                Require(Camera.main != null && Camera.main.clearFlags == CameraClearFlags.Skybox, "Main gameplay camera does not draw skybox.");
                var presentation = UnityEngine.Object.FindFirstObjectByType<PhasePresentation>();
                Require(presentation != null, "Presentation missing.");
                var originalStage = presentation.Stage; presentation.SetStage(VisualStage.Search); presentation.Evaluate(100);
                Require(RenderSettings.skybox == sky, "Effect stage overrides skybox.");
                presentation.SetStage(originalStage); presentation.Evaluate(100);
                var buildings = SceneManager.GetActiveScene().GetRootGameObjects().Single(g => g.name == "Day_Buildings");
                Require(buildings.transform.childCount == 49, "Building layout changed.");
                report.AppendLine("PASS day " + day + ": camera/texture/shader; skybox survives phase change; buildings=49; frame=" + Time.frameCount);
                if (day == 4) { File.WriteAllText(Output + "/PlayChecks.txt", report.ToString()); EditorApplication.ExitPlaymode(); return; }
                day++; frame = Time.frameCount; SceneManager.LoadScene(DayPath(day), LoadSceneMode.Single);
            }
            catch (Exception error) { File.WriteAllText(Output + "/PlayChecks.txt", report + "\nFAIL: " + error); Debug.LogException(error); EditorApplication.ExitPlaymode(); }
        }
    }
}
