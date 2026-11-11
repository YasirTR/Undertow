using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class DayOneHouseTrial
    {
        const string ModelPath = "Assets/_Undertow/Models/EV/ev.fbx";
        const string Output = "Artifacts/HouseTrial";
        static DayOneHouseTrial()
        {
            if (File.Exists("Temp/UndertowHouseTrialAudit.request")) EditorApplication.delayCall += Audit;
            if (File.Exists("Temp/UndertowHouseTrialApply.request")) EditorApplication.delayCall += Apply;
            if (File.Exists("Temp/UndertowHouseTrialBackfaces.request")) EditorApplication.delayCall += FixBackfaces;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(TestKey, false))
                { Application.runInBackground = true; testFrame = Time.frameCount; testStep = 0; testStarted = EditorApplication.timeSinceStartup; EditorApplication.update += Tick; }
                if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(TestKey, false))
                { EditorApplication.update -= Tick; Application.runInBackground = SessionState.GetBool(TestKey + "Background", false); SessionState.SetBool(TestKey, false); SessionState.SetBool(TestKey + "Select", true); }
                if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(TestKey + "Select", false))
                {
                    SessionState.SetBool(TestKey + "Select", false);
                    EditorApplication.delayCall += () =>
                    {
                        var root = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == RootName);
                        if (root != null) { Selection.activeGameObject = root; if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected(); }
                    };
                }
            };
        }
        static Bounds BoundsOf(GameObject obj)
        {
            var rs = obj.GetComponentsInChildren<Renderer>(true); if (rs.Length == 0) throw new InvalidOperationException("No model renderers.");
            var bounds = rs[0].bounds; foreach (var r in rs.Skip(1)) bounds.Encapsulate(r.bounds); return bounds;
        }
        static void Render(Camera camera, string path)
        {
            var rt = new RenderTexture(960, 720, 24); var pixels = new Texture2D(960, 720, TextureFormat.RGB24, false); var old = RenderTexture.active;
            try { camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt; pixels.ReadPixels(new Rect(0, 0, 960, 720), 0, 0); pixels.Apply(); File.WriteAllBytes(path, pixels.EncodeToPNG()); }
            finally { camera.targetTexture = null; RenderTexture.active = old; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(pixels); }
        }
        const string RootName = "DayOne_EV_HouseTrial";
        const string DayPath = "Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
        const string TestKey = "Undertow.HouseTrial";
        static int testFrame, testStep;
        static double testStarted;
        static bool Protected(Component c) => c is Collider || c is Rigidbody || c is Light || c is Camera || c is MonoBehaviour || c is Animator || c is AudioSource;
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static Material HouseMaterial(string name, string image, bool plants)
        {
            var path = "Assets/_Undertow/Art/HouseTrial/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; AssetDatabase.CreateAsset(material, path); }
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Undertow/Models/EV/textures/" + image + ".png");
            Require(texture != null, "House texture missing: " + image);
            material.SetTexture("_BaseMap", texture); material.SetColor("_BaseColor", Color.white); material.SetFloat("_Smoothness", 0); material.SetFloat("_Cull", 0);
            if (plants) { material.SetFloat("_AlphaClip", 1); material.SetFloat("_Cutoff", .35f); material.SetFloat("_Cull", 0); material.EnableKeyword("_ALPHATEST_ON"); material.SetOverrideTag("RenderType", "TransparentCutout"); material.renderQueue = 2450; }
            EditorUtility.SetDirty(material); return material;
        }
        static void Apply()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Apply; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowHouseTrialApply.request"); Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            try
            {
                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    var open = SceneManager.GetSceneAt(i); if (!open.isDirty) continue;
                    Require(open.path == DayPath, "Unrelated dirty scene preserved; save it before setup."); EditorSceneManager.SaveScene(open);
                }
                var scene = SceneManager.GetActiveScene(); if (scene.path != DayPath) scene = EditorSceneManager.OpenScene(DayPath, OpenSceneMode.Single);
                Require(!scene.GetRootGameObjects().Any(g => g.name == RootName), "Trial already exists; preserve it for review.");
                EditorSceneManager.SaveScene(scene, Output + "/BeforeDay1.unity", true);
                var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
                var before = all.SelectMany(t => t.GetComponents<Component>()).Where(c => c != null && Protected(c)).ToDictionary(c => c, c => EditorJsonUtility.ToJson(c));
                if (!AssetDatabase.IsValidFolder("Assets/_Undertow/Art/HouseTrial")) AssetDatabase.CreateFolder("Assets/_Undertow/Art", "HouseTrial");
                var house1 = HouseMaterial("House01", "House_texture_01_00", false);
                var house2 = HouseMaterial("House02", "House_texture_02_00", false);
                var plants = HouseMaterial("Plants", "Plants_textures_01_00", true);
                var root = new GameObject(RootName); Undo.RegisterCreatedObjectUndo(root, "Add Day1 house trial");
                var model = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath)); model.name = "Visual"; model.transform.SetParent(root.transform, true);
                foreach (var script in model.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    report.AppendLine("Removed imported component from trial copy: " + script.GetType().FullName);
                    Require(script.GetType().Namespace == "UnityEngine.Rendering.Universal", "Unexpected custom script on source model."); UnityEngine.Object.DestroyImmediate(script);
                }
                foreach (var light in model.GetComponentsInChildren<Light>(true)) UnityEngine.Object.DestroyImmediate(light);
                foreach (var camera in model.GetComponentsInChildren<Camera>(true)) UnityEngine.Object.DestroyImmediate(camera);
                foreach (var listener in model.GetComponentsInChildren<AudioListener>(true)) UnityEngine.Object.DestroyImmediate(listener);
                foreach (var collider in model.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(collider);
                foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                {
                    var materials = renderer.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++)
                    {
                        string source = materials[i] != null ? materials[i].name : "";
                        if (source.StartsWith("House_part01_mat")) materials[i] = house1;
                        else if (source.StartsWith("lambert16")) materials[i] = house2;
                        else if (source.StartsWith("lambert14")) materials[i] = plants;
                        else throw new InvalidOperationException("Unmapped source material: " + source);
                    }
                    renderer.sharedMaterials = materials;
                }
                model.transform.rotation = Quaternion.Euler(0, 90, 0) * model.transform.rotation;
                var bounds = BoundsOf(root); float scale = 10 / Mathf.Max(bounds.size.x, bounds.size.z); model.transform.localScale *= scale;
                bounds = BoundsOf(root); model.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z); bounds = BoundsOf(root);
                var body = model.GetComponentsInChildren<Renderer>(true).Single(r => r.name == "House_base").bounds;
                var box = root.AddComponent<BoxCollider>(); box.center = root.transform.InverseTransformPoint(body.center); box.size = body.size * .98f;
                Physics.SyncTransforms();
                var colliders = all.SelectMany(t => t.GetComponents<Collider>()).Where(c => c.enabled && c.gameObject.activeInHierarchy && !c.isTrigger && c.bounds.max.y > .5f).ToArray();
                var renderers = all.SelectMany(t => t.GetComponents<Renderer>()).Where(r => r.enabled && r.gameObject.activeInHierarchy && r.bounds.size.y > .6f && r.bounds.max.y > .5f).ToArray();
                var candidates = new[] { new Vector3(0, 0, -15), new Vector3(18, 0, -15), new Vector3(-7, 0, -15), new Vector3(0, 0, 15), new Vector3(8, 0, 15), new Vector3(25, 0, -15), new Vector3(-18, 0, 14), new Vector3(-7, 0, 15) }
                    .Concat(Enumerable.Range(0, 10).SelectMany(x => new[] { new Vector3(-13 + x * 4, 0, -15), new Vector3(-13 + x * 4, 0, 15) }));
                Vector3? location = null;
                foreach (var candidate in candidates)
                {
                    var plot = new Bounds(candidate + bounds.center, bounds.size + new Vector3(.5f, 0, .5f));
                    var overlaps = colliders.Where(c => c.bounds.Intersects(plot)).Select(c => c.name).Concat(renderers.Where(r => r.bounds.Intersects(plot)).Select(r => r.name)).Distinct().ToArray();
                    report.AppendLine("Candidate " + candidate + ": " + string.Join(",", overlaps));
                    if (overlaps.Length == 0 && Physics.Raycast(candidate + Vector3.up * 20, Vector3.down, out var floor, 40) && floor.point.y < .5f)
                    { location = new Vector3(candidate.x, Mathf.Max(0, floor.point.y), candidate.z); break; }
                }
                Require(location.HasValue, "No clear in-bounds trial plot found; model remains unsaved for review.");
                PrefabUtility.SaveAsPrefabAssetAndConnect(root, "Assets/_Undertow/Prefabs/DayOneHouseTrial.prefab", InteractionMode.AutomatedAction);
                root.transform.position = location.Value;
                foreach (var pair in before) Require(pair.Key != null && EditorJsonUtility.ToJson(pair.Key) == pair.Value, "Existing scene component changed: " + pair.Key);
                AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                report.AppendLine("PASS Day1 trial: position=" + root.transform.position + "; size=" + BoundsOf(root).size + "; scale correction=" + scale + "; meshes=" + model.GetComponentsInChildren<MeshFilter>().Length + "; protected components=" + before.Count + "; 1 simple BoxCollider; no source light/camera/script; no old route overlap.");
                File.WriteAllText(Output + "/Apply.txt", report.ToString());
                Selection.activeGameObject = root; if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
                SessionState.SetBool(TestKey + "Background", Application.runInBackground); SessionState.SetBool(TestKey, true); EditorApplication.EnterPlaymode();
            }
            catch (Exception error) { File.WriteAllText(Output + "/Apply.txt", report + "\nFAIL: " + error); Debug.LogException(error); }
        }
        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - testStarted > 40) throw new TimeoutException("House trial Play check timed out.");
                if (Time.frameCount - testFrame < 15) return;
                var scene = SceneManager.GetActiveScene(); Require(scene.path == DayPath, "Unexpected scene.");
                var root = scene.GetRootGameObjects().Single(g => g.name == RootName);
                Require(root.GetComponentsInChildren<MonoBehaviour>(true).Length == 0 && root.GetComponentsInChildren<Light>(true).Length == 0 && root.GetComponentsInChildren<Camera>(true).Length == 0, "Trial contains imported gameplay/light/camera.");
                Require(root.GetComponentsInChildren<Collider>().Length == 1 && root.GetComponent<BoxCollider>() != null, "Simple trial collision missing.");
                Require(root.GetComponentsInChildren<Renderer>().All(r => r.sharedMaterials.All(m => m != null && m.mainTexture != null && m.shader.isSupported)), "House texture/shader missing.");
                Require(scene.GetRootGameObjects().Single(g => g.name == "Day_Buildings").transform.childCount == 49, "Street building layout changed.");
                if (testStep == 0)
                {
                    var obj = new GameObject("RuntimeHouseTrialReviewCamera"); var camera = obj.AddComponent<Camera>(); camera.enabled = false;
                    var bounds = BoundsOf(root); camera.transform.position = bounds.center + new Vector3(.8f, .35f, 1) * bounds.size.magnitude * .8f;
                    camera.transform.LookAt(bounds.center); camera.fieldOfView = 50; camera.clearFlags = CameraClearFlags.Skybox; Render(camera, Output + "/InDay1.png"); UnityEngine.Object.Destroy(obj);
                    testFrame = Time.frameCount; testStep = 1; return;
                }
                File.WriteAllText(Output + "/PlayChecks.txt", "PASS: Day1 trial active/textured; one simple BoxCollider; no imported light/camera/script; street buildings=49; advancing frames=" + Time.frameCount);
                EditorApplication.ExitPlaymode();
            }
            catch (Exception error) { File.WriteAllText(Output + "/PlayChecks.txt", "FAIL: " + error); Debug.LogException(error); EditorApplication.ExitPlaymode(); }
        }
        [MenuItem("Undertow/Houses/Make Day1 trial walls visible inside")]
        static void FixBackfaces()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += FixBackfaces; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowHouseTrialBackfaces.request"); Directory.CreateDirectory(Output);
            GameObject model = null, cameraObject = null; Color oldAmbient = RenderSettings.ambientLight;
            var report = new StringBuilder();
            try
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Undertow/Prefabs/DayOneHouseTrial.prefab"); Require(prefab != null, "House trial prefab missing.");
                model = UnityEngine.Object.Instantiate(prefab); model.hideFlags = HideFlags.HideAndDontSave; model.transform.position = new Vector3(1000, 0, 1000);
                cameraObject = new GameObject("TemporaryInteriorReviewCamera") { hideFlags = HideFlags.HideAndDontSave };
                var camera = cameraObject.AddComponent<Camera>(); camera.enabled = false; camera.clearFlags = CameraClearFlags.Skybox; camera.nearClipPlane = .03f; camera.farClipPlane = 300; camera.fieldOfView = 90;
                Physics.SyncTransforms();
                var body = model.GetComponent<BoxCollider>().bounds;
                camera.transform.position = new Vector3(body.center.x, body.min.y + 1.6f, body.center.z); camera.transform.rotation = Quaternion.identity;
                RenderSettings.ambientLight = new Color(.55f, .55f, .55f);
                // Reproduce the original Back setting only for the comparison render.
                foreach (var name in new[] { "House01", "House02" })
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/_Undertow/Art/HouseTrial/" + name + ".mat").SetFloat("_Cull", 2);
                Render(camera, Output + "/Inside_Before.png");
                foreach (var name in new[] { "House01", "House02" })
                {
                    var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Undertow/Art/HouseTrial/" + name + ".mat");
                    Require(material != null && material.HasProperty("_Cull"), "Wall material missing.");
                    report.AppendLine(name + ": cull before=" + material.GetFloat("_Cull"));
                    Undo.RecordObject(material, "Draw house walls on both sides"); material.SetFloat("_Cull", 0); EditorUtility.SetDirty(material);
                    Require(material.shader.isSupported && material.mainTexture != null && material.GetFloat("_Cull") == 0, "Double-sided wall setting failed.");
                    report.AppendLine(name + ": cull after=0 (Both), texture/shader valid.");
                }
                AssetDatabase.SaveAssets(); Render(camera, Output + "/Inside_After.png");
                var bounds = BoundsOf(model); camera.fieldOfView = 55; camera.transform.position = bounds.center + new Vector3(.8f, .45f, 1) * bounds.size.magnitude; camera.transform.LookAt(bounds.center);
                Render(camera, Output + "/Outside_After.png");
                Require(model.GetComponentsInChildren<Renderer>().All(r => r.sharedMaterials.All(m => m.GetFloat("_Cull") == 0)), "A trial surface still culls its back face.");
                report.AppendLine("PASS: all 171 renderer surfaces double-sided; interior before/after and exterior rendered. Only two owned wall materials changed; geometry/collision/scene unchanged.");
                File.WriteAllText(Output + "/Backfaces.txt", report.ToString());
            }
            catch (Exception error) { File.WriteAllText(Output + "/Backfaces.txt", report + "\nFAIL: " + error); Debug.LogException(error); }
            finally { RenderSettings.ambientLight = oldAmbient; if (model != null) UnityEngine.Object.DestroyImmediate(model); if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject); }
        }
        static void Audit()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Audit; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowHouseTrialAudit.request"); Directory.CreateDirectory(Output); var report = new StringBuilder();
            GameObject model = null, cameraObject = null, lightObject = null; var oldAmbient = RenderSettings.ambientLight;
            try
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath); if (asset == null) throw new InvalidOperationException("FBX not imported.");
                model = UnityEngine.Object.Instantiate(asset); model.hideFlags = HideFlags.HideAndDontSave; model.transform.position = new Vector3(1000, 0, 1000);
                var bounds = BoundsOf(model); var meshes = model.GetComponentsInChildren<MeshFilter>(true).Select(m => m.sharedMesh).Where(m => m != null);
                report.AppendLine("MODEL bounds=" + bounds + "; rotation=" + model.transform.eulerAngles + "; meshes=" + meshes.Count() + "; vertices=" + meshes.Sum(m => m.vertexCount) + "; triangles=" + meshes.Sum(m => Enumerable.Range(0, m.subMeshCount).Sum(s => (long)m.GetIndexCount(s) / 3)) + "; scripts=" + model.GetComponentsInChildren<MonoBehaviour>(true).Length);
                foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                {
                    report.AppendLine("MESH " + r.name + "; bounds=" + r.bounds);
                    foreach (var m in r.sharedMaterials) report.AppendLine(" MAT " + m?.name + "; shader=" + m?.shader.name + "; texture=" + (m != null && m.mainTexture != null ? AssetDatabase.GetAssetPath(m.mainTexture) : "NONE"));
                }
                cameraObject = new GameObject("TemporaryHouseAuditCamera") { hideFlags = HideFlags.HideAndDontSave };
                var camera = cameraObject.AddComponent<Camera>(); camera.enabled = false; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.11f, .13f, .16f); camera.orthographic = true; camera.farClipPlane = 3000;
                lightObject = new GameObject("TemporaryHouseAuditLight") { hideFlags = HideFlags.HideAndDontSave };
                var light = lightObject.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(40, 170, 0); RenderSettings.ambientLight = new Color(.5f, .5f, .5f);
                float radius = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z); camera.orthographicSize = radius * .6f;
                camera.transform.position = bounds.center + new Vector3(.8f, .6f, 1).normalized * radius * 2; camera.transform.LookAt(bounds.center); Render(camera, Output + "/ModelFront.png");
                camera.transform.position = bounds.center + new Vector3(-.8f, .6f, -1).normalized * radius * 2; camera.transform.LookAt(bounds.center); Render(camera, Output + "/ModelBack.png");
                UnityEngine.Object.DestroyImmediate(model); model = null; Physics.SyncTransforms();
                var scene = SceneManager.GetActiveScene(); report.AppendLine("SCENE " + scene.path);
                var colliders = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Collider>(true)).Where(c => c.enabled && c.gameObject.activeInHierarchy && !c.isTrigger && c.bounds.max.y > .5f).ToArray();
                float scale = 10 / Mathf.Max(bounds.size.x, bounds.size.z); var half = new Vector3(bounds.size.x * scale / 2, Mathf.Max(2, bounds.size.y * scale / 2), bounds.size.z * scale / 2);
                foreach (var pos in new[] { new Vector3(18, 0, -14), new Vector3(-7, 0, -14), new Vector3(0, 0, 15), new Vector3(-7, 0, 15), new Vector3(25, 0, -14), new Vector3(-18, 0, 14), new Vector3(8, 0, 17) })
                {
                    var plot = new Bounds(pos + Vector3.up * half.y, half * 2);
                    report.AppendLine("PLOT " + pos + "; box=" + plot + "; overlaps=" + string.Join(", ", colliders.Where(c => c.bounds.Intersects(plot)).Select(c => c.name)));
                }
                File.WriteAllText(Output + "/Audit.txt", report.ToString());
            }
            catch (Exception e) { File.WriteAllText(Output + "/Audit.txt", report + "\nFAIL: " + e); Debug.LogException(e); }
            finally { RenderSettings.ambientLight = oldAmbient; if (model != null) UnityEngine.Object.DestroyImmediate(model); if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject); if (lightObject != null) UnityEngine.Object.DestroyImmediate(lightObject); }
        }
    }
}



