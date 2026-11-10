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
    public static class DayBuildingLayout
    {
        const string Output = "Artifacts/DayBuildings";
        static readonly string[] Models = {
            "Assets/_Undertow/Models/bina/Untitled.fbx",
            "Assets/_Undertow/Models/bina/PSX Apartment/PSX Apartment.fbx",
            "Assets/_Undertow/Models/bina/concete building/concete building.fbx",
            "Assets/_Undertow/Models/bina/Build/PlaceHolderBulding.fbx",
            "Assets/_Undertow/Models/bina/binaa/source/Untitled.fbx"
        };
        static DayBuildingLayout()
        {
            if (File.Exists("Temp/UndertowDayBuildingsAudit.request")) EditorApplication.delayCall += Audit;
            if (File.Exists("Temp/UndertowDayBuildingsPrepare.request")) EditorApplication.delayCall += Prepare;
            if (File.Exists("Temp/UndertowDayBuildingsApply.request")) EditorApplication.delayCall += Apply;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(TestKey, false))
                {
                    Application.runInBackground = true; testDay = 1; testFrame = Time.frameCount;
                    testStarted = EditorApplication.timeSinceStartup; playReport = new StringBuilder(); EditorApplication.update += Tick;
                }
                if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(TestKey, false))
                {
                    EditorApplication.update -= Tick; Application.runInBackground = SessionState.GetBool(TestKey + "Background", false);
                    SessionState.SetBool(TestKey, false); SessionState.SetBool(TestKey + "Restore", true);
                }
                if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(TestKey + "Restore", false))
                {
                    SessionState.SetBool(TestKey + "Restore", false);
                    EditorApplication.delayCall += () => EditorSceneManager.OpenScene(SessionState.GetString(TestKey + "Original", DayPath(1)), OpenSceneMode.Single);
                }
            };
        }
        static string FullName(Transform t) => t.parent == null ? t.name : FullName(t.parent) + "/" + t.name;
        static Bounds BoundsOf(GameObject obj)
        {
            var renderers = obj.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) throw new InvalidOperationException("No renderers: " + obj.name);
            var bounds = renderers[0].bounds;
            foreach (var r in renderers.Skip(1)) bounds.Encapsulate(r.bounds);
            return bounds;
        }
        static void Render(Camera camera, string path)
        {
            var texture = new RenderTexture(960, 720, 24); var pixels = new Texture2D(960, 720, TextureFormat.RGB24, false);
            var oldTarget = camera.targetTexture; var oldActive = RenderTexture.active;
            try
            {
                camera.targetTexture = texture; camera.Render(); RenderTexture.active = texture;
                pixels.ReadPixels(new Rect(0, 0, 960, 720), 0, 0); pixels.Apply(); File.WriteAllBytes(path, pixels.EncodeToPNG());
            }
            finally { camera.targetTexture = oldTarget; RenderTexture.active = oldActive; texture.Release(); UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(pixels); }
        }
        const string PrefabFolder = "Assets/_Undertow/Prefabs/DayBuildings";
        static readonly string[] VariantNames = { "PSX_Apartment", "Concrete_1", "Panel_Apartment", "Concrete_4", "Balcony_Apartment", "Concrete_5" };
        static void Prepare()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Prepare; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayBuildingsPrepare.request"); Directory.CreateDirectory(Output);
            try
            {
                if (!AssetDatabase.IsValidFolder(PrefabFolder)) AssetDatabase.CreateFolder("Assets/_Undertow/Prefabs", "DayBuildings");
                if (!AssetDatabase.IsValidFolder("Assets/_Undertow/Art/DayBuildings")) AssetDatabase.CreateFolder("Assets/_Undertow/Art", "DayBuildings");
                var wallPath = "Assets/_Undertow/Art/DayBuildings/BalconyWall.mat";
                var wall = AssetDatabase.LoadAssetAtPath<Material>(wallPath);
                if (wall == null)
                {
                    wall = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "BalconyWall" };
                    wall.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Undertow/Models/bina/binaa/textures/1(10).png"));
                    wall.SetColor("_BaseColor", Color.white); wall.SetFloat("_Smoothness", 0); AssetDatabase.CreateAsset(wall, wallPath);
                }
                int[] sources = { 1, 2, 3, 2, 4, 2 };
                string[] pieces = { "", "building 1", "", "building 4", "", "building 5" };
                var report = new StringBuilder();
                for (int i = 0; i < VariantNames.Length; i++)
                {
                    var root = new GameObject(VariantNames[i]);
                    var model = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Models[sources[i]]));
                    model.name = "Visual"; model.transform.SetParent(root.transform, true);
                    try
                    {
                        if (model.GetComponentsInChildren<MonoBehaviour>(true).Length != 0) throw new InvalidOperationException("Unexpected script in source model.");
                        foreach (var c in model.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
                        if (!string.IsNullOrEmpty(pieces[i]))
                        {
                            foreach (Transform child in model.transform.Cast<Transform>().ToArray())
                                if (child.name != pieces[i]) UnityEngine.Object.DestroyImmediate(child.gameObject);
                        }
                        model.transform.rotation = Quaternion.Euler(0, i == 0 || i == 2 ? 90 : 180, 0) * model.transform.rotation;
                        foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                        {
                            if (sources[i] == 4)
                            {
                                var materials = renderer.sharedMaterials;
                                for (int slot = 0; slot < materials.Length; slot++)
                                    if (materials[slot] != null && materials[slot].name == "lambert5") materials[slot] = wall;
                                renderer.sharedMaterials = materials;
                            }
                            if (renderer.sharedMaterials.Any(m => m == null || m.mainTexture == null || m.shader.name != "Universal Render Pipeline/Lit"))
                                throw new InvalidOperationException("Missing/unsupported material in " + VariantNames[i]);
                        }
                        var bounds = BoundsOf(root); model.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                        var saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/" + VariantNames[i] + ".prefab");
                        if (saved == null) throw new InvalidOperationException("Prefab save failed.");
                        var meshes = model.GetComponentsInChildren<MeshFilter>(true).Select(m => m.sharedMesh).Where(m => m != null);
                        report.AppendLine(VariantNames[i] + "; source=" + Models[sources[i]] + "; piece=" + pieces[i] + "; bounds=" + BoundsOf(root) + "; vertices=" + meshes.Sum(m => m.vertexCount) + "; triangles=" + meshes.Sum(m => Enumerable.Range(0, m.subMeshCount).Sum(s => (long)m.GetIndexCount(s) / 3)));
                        var cameraGo = new GameObject("TemporaryPrefabReviewCamera") { hideFlags = HideFlags.HideAndDontSave };
                        var lightGo = new GameObject("TemporaryPrefabReviewLight") { hideFlags = HideFlags.HideAndDontSave };
                        var oldAmbient = RenderSettings.ambientLight;
                        root.transform.position = new Vector3(1000, 0, 1000);
                        try
                        {
                            var camera = cameraGo.AddComponent<Camera>(); camera.enabled = false; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.11f, .13f, .16f); camera.orthographic = true; camera.farClipPlane = 2000;
                            var light = lightGo.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.1f; light.transform.rotation = Quaternion.Euler(45, 170, 0);
                            RenderSettings.ambientLight = new Color(.5f, .5f, .5f);
                            bounds = BoundsOf(root); float radius = bounds.size.magnitude;
                            camera.orthographicSize = Mathf.Max(bounds.size.y, bounds.size.x) * .65f;
                            camera.transform.position = bounds.center + new Vector3(.5f, .3f, 1).normalized * radius * 1.6f;
                            camera.transform.LookAt(bounds.center); Render(camera, Output + "/Prepared_" + VariantNames[i] + ".png");
                        }
                        finally { RenderSettings.ambientLight = oldAmbient; UnityEngine.Object.DestroyImmediate(cameraGo); UnityEngine.Object.DestroyImmediate(lightGo); }
                    }
                    finally { UnityEngine.Object.DestroyImmediate(root); }
                }
                AssetDatabase.SaveAssets(); File.WriteAllText(Output + "/Prepared.txt", report.ToString());
            }
            catch (Exception error) { File.WriteAllText(Output + "/Prepared.txt", "FAIL: " + error); Debug.LogException(error); }
        }
        const string TestKey = "Undertow.DayBuildings";
        static int testDay, testFrame;
        static double testStarted;
        static StringBuilder playReport;
        static string DayPath(int n) => "Assets/_Undertow/Scenes/Sandbox/Yasir/day " + n + ".unity";
        static bool Protected(Component c) => c is Collider || c is Rigidbody || c is MonoBehaviour || c is Light || c is Camera || c is Animator || c is AudioSource;
        static void SceneView(Scene scene, string prefix)
        {
            var obj = new GameObject("TemporaryStreetReviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var camera = obj.AddComponent<Camera>(); camera.enabled = false; camera.clearFlags = CameraClearFlags.Skybox; camera.fieldOfView = 70; camera.farClipPlane = 400;
                camera.transform.position = new Vector3(0, 2.1f, 4); camera.transform.LookAt(new Vector3(-1.5f, 4, -5));
                Render(camera, prefix + "_Street.png");
                camera.transform.position = new Vector3(20, 28, 31); camera.transform.LookAt(new Vector3(-3, 0, 0)); camera.fieldOfView = 58;
                Render(camera, prefix + "_Overview.png");
            }
            finally { UnityEngine.Object.DestroyImmediate(obj); }
        }
        [MenuItem("Undertow/Buildings/Apply reviewed building visuals to four days")]
        static void Apply()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Apply; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayBuildingsApply.request"); Directory.CreateDirectory(Output + "/Before");
            var report = new StringBuilder();
            try
            {
                string original = SceneManager.GetActiveScene().path; SessionState.SetString(TestKey + "Original", original);
                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    var open = SceneManager.GetSceneAt(i); if (!open.isDirty) continue;
                    if (!Enumerable.Range(1, 4).Any(n => open.path == DayPath(n))) throw new InvalidOperationException("Unrelated dirty scene preserved; save it first.");
                    EditorSceneManager.SaveScene(open);
                }
                for (int n = 1; n <= 4; n++)
                {
                    var scene = EditorSceneManager.OpenScene(DayPath(n), OpenSceneMode.Single);
                    if (!File.Exists(Output + "/Before/day " + n + ".unity")) EditorSceneManager.SaveScene(scene, Output + "/Before/day " + n + ".unity", true);
                    var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                    if (all.Any(t => t.name == "Day_Buildings")) throw new InvalidOperationException("Day already has this building layout; preserve it for review.");
                    var before = all.SelectMany(t => t.GetComponents<Component>()).Where(c => c != null && Protected(c)).ToDictionary(c => c, c => EditorJsonUtility.ToJson(c));
                    var oldGroup = all.Single(t => t.name == "Binalar");
                    var slots = oldGroup.Cast<Transform>().Where(t => t.GetComponentsInChildren<Renderer>(true).Length > 0).OrderBy(t => BoundsOf(t.gameObject).center.z).ThenBy(t => BoundsOf(t.gameObject).center.x).ToArray();
                    if (slots.Length < 10) throw new InvalidOperationException("Building slots missing.");
                    SceneView(scene, Output + "/Day" + n + "_Before");
                    var group = new GameObject("Day_Buildings"); Undo.RegisterCreatedObjectUndo(group, "Replace exterior building visuals");
                    long triangles = 0;
                    for (int i = 0; i < slots.Length; i++)
                    {
                        int variant = i % VariantNames.Length;
                        var oldBounds = BoundsOf(slots[i].gameObject);
                        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + VariantNames[variant] + ".prefab");
                        if (prefab == null) throw new InvalidOperationException("Prepare/review building prefabs first.");
                        var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                        Undo.RegisterCreatedObjectUndo(model, "Place exterior building visual"); model.name = "StreetBuilding_" + i.ToString("D2") + "_" + VariantNames[variant];
                        model.transform.SetParent(group.transform, false); var native = BoundsOf(model);
                        model.transform.localScale = new Vector3((oldBounds.size.x - .04f) / native.size.x, new[] { 8.2f, 7.5f, 12f, 7f, 9.2f, 7.8f }[variant] / native.size.y, (oldBounds.size.z - .04f) / native.size.z);
                        model.transform.rotation = Quaternion.Euler(0, oldBounds.center.z > 0 ? 180 : 0, 0);
                        model.transform.position = new Vector3(oldBounds.center.x, Mathf.Max(0, oldBounds.min.y), oldBounds.center.z);
                        var placed = BoundsOf(model);
                        if (placed.min.x < oldBounds.min.x - .01f || placed.max.x > oldBounds.max.x + .01f || placed.min.z < oldBounds.min.z - .01f || placed.max.z > oldBounds.max.z + .01f)
                            throw new InvalidOperationException("New building leaves old footprint: " + model.name);
                        if (model.GetComponentsInChildren<Collider>(true).Length != 0 || model.GetComponentsInChildren<MonoBehaviour>(true).Length != 0)
                            throw new InvalidOperationException("Visual prefab contains gameplay components.");
                        foreach (var mesh in model.GetComponentsInChildren<MeshFilter>().Select(m => m.sharedMesh).Where(m => m != null))
                            triangles += Enumerable.Range(0, mesh.subMeshCount).Sum(s => (long)mesh.GetIndexCount(s) / 3);
                        foreach (var renderer in slots[i].GetComponentsInChildren<Renderer>(true)) { Undo.RecordObject(renderer, "Hide replaced building mesh only"); renderer.enabled = false; }
                    }
                    foreach (var pair in before)
                        if (pair.Key == null || EditorJsonUtility.ToJson(pair.Key) != pair.Value) throw new InvalidOperationException("Protected gameplay/light component changed: " + pair.Key);
                    EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                    SessionState.SetInt(TestKey + "Count" + n, slots.Length);
                    report.AppendLine("PASS day " + n + ": buildings=" + slots.Length + "; variants=6; triangles=" + triangles + "; protected components=" + before.Count + "; old collider/gameplay/light/camera references unchanged; all new footprints within original slots.");
                    SceneView(scene, Output + "/Day" + n + "_After");
                }
                File.WriteAllText(Output + "/Apply.txt", report.ToString());
                EditorSceneManager.OpenScene(DayPath(1), OpenSceneMode.Single);
                SessionState.SetBool(TestKey + "Background", Application.runInBackground); SessionState.SetBool(TestKey, true); EditorApplication.EnterPlaymode();
            }
            catch (Exception error) { File.WriteAllText(Output + "/Apply.txt", report + "\nFAIL: " + error); Debug.LogException(error); }
        }
        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - testStarted > 60) throw new TimeoutException("Building Play checks timed out.");
                if (Time.frameCount - testFrame < 25) return;
                var scene = SceneManager.GetActiveScene();
                if (scene.path != DayPath(testDay)) throw new InvalidOperationException("Unexpected day scene.");
                var root = scene.GetRootGameObjects().Single(g => g.name == "Day_Buildings");
                var old = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Single(t => t.name == "Binalar");
                if (root.transform.childCount != SessionState.GetInt(TestKey + "Count" + testDay, 0)) throw new InvalidOperationException("Runtime building count mismatch.");
                if (root.GetComponentsInChildren<Collider>(true).Length != 0 || root.GetComponentsInChildren<MonoBehaviour>(true).Length != 0) throw new InvalidOperationException("Buildings add gameplay behavior.");
                if (old.GetComponentsInChildren<Renderer>(true).Any(r => r.enabled)) throw new InvalidOperationException("Old building meshes reappeared.");
                foreach (var renderer in root.GetComponentsInChildren<Renderer>())
                    if (renderer.sharedMaterials.Any(m => m == null || !m.shader.isSupported || m.mainTexture == null)) throw new InvalidOperationException("Missing building material/texture.");
                if (scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) != 0) throw new InvalidOperationException("Missing scene script.");
                playReport.AppendLine("PASS day " + testDay + ": runtime buildings=" + root.transform.childCount + "; textured supported shaders; old meshes hidden; no added colliders/scripts; frames=" + Time.frameCount);
                if (testDay == 4)
                {
                    File.WriteAllText(Output + "/PlayChecks.txt", playReport.ToString()); EditorApplication.ExitPlaymode(); return;
                }
                testDay++; testFrame = Time.frameCount; SceneManager.LoadScene(DayPath(testDay), LoadSceneMode.Single);
            }
            catch (Exception error) { File.WriteAllText(Output + "/PlayChecks.txt", playReport + "\nFAIL: " + error); Debug.LogException(error); EditorApplication.ExitPlaymode(); }
        }
        static void Audit()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Audit; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowDayBuildingsAudit.request"); Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            var cameraObject = new GameObject("TemporaryBuildingAuditCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = cameraObject.AddComponent<Camera>(); camera.enabled = false; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.11f, .13f, .16f); camera.orthographic = true; camera.farClipPlane = 3000;
            var lightObject = new GameObject("TemporaryBuildingAuditLight") { hideFlags = HideFlags.HideAndDontSave };
            var light = lightObject.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(40, -30, 0);
            Color oldAmbient = RenderSettings.ambientLight;
            try
            {
                RenderSettings.ambientLight = new Color(.5f, .5f, .5f);
                for (int index = 0; index < Models.Length; index++)
                {
                    var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Models[index]);
                    if (asset == null) { report.AppendLine("MISSING " + Models[index]); continue; }
                    var model = UnityEngine.Object.Instantiate(asset); model.hideFlags = HideFlags.HideAndDontSave;
                    model.transform.position = new Vector3(1000, 0, 1000);
                    try
                    {
                        var bounds = BoundsOf(model);
                        var meshes = model.GetComponentsInChildren<MeshFilter>(true).Where(m => m.sharedMesh != null).ToArray();
                        report.AppendLine("MODEL " + index + " " + Models[index] + "; rotation=" + model.transform.eulerAngles + "; bounds=" + bounds + "; vertices=" + meshes.Sum(m => m.sharedMesh.vertexCount) + "; triangles=" + meshes.Sum(m => (long)m.sharedMesh.GetIndexCount(0) / 3));
                        foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                        {
                            report.AppendLine("  Mesh " + FullName(renderer.transform) + "; bounds=" + renderer.bounds);
                            foreach (var material in renderer.sharedMaterials)
                                report.AppendLine("    Mat " + material?.name + "; shader=" + material?.shader.name + "; texture=" + (material != null && material.mainTexture != null ? AssetDatabase.GetAssetPath(material.mainTexture) : "NONE"));
                        }
                        float radius = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
                        camera.orthographicSize = radius * .7f; camera.transform.position = bounds.center + new Vector3(.8f, .5f, -1).normalized * radius * 2;
                        camera.transform.LookAt(bounds.center); Render(camera, Output + "/Model" + index + ".png");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(model); }
                }
                var scene = SceneManager.GetActiveScene(); report.AppendLine("SCENE " + scene.path);
                var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                foreach (var t in all.Where(t => t.name == "Binalar" || t.name.Contains("Building") || t.name.Contains("Skyline") || t.name.Contains("Facade") || t.name == "01_Exterior" || t.name == "North_NewBuildingFronts"))
                {
                    if (t.GetComponentsInChildren<Renderer>(true).Length == 0) continue;
                    report.AppendLine("EXISTING " + FullName(t) + "; pos=" + t.position + "; rot=" + t.eulerAngles + "; bounds=" + BoundsOf(t.gameObject));
                    foreach (Transform child in t)
                        if (child.GetComponentsInChildren<Renderer>(true).Length > 0) report.AppendLine("  CHILD " + FullName(child) + "; bounds=" + BoundsOf(child.gameObject));
                }
                File.WriteAllText(Output + "/Audit.txt", report.ToString());
            }
            catch (Exception error) { File.WriteAllText(Output + "/Audit.txt", report + "\nFAIL: " + error); Debug.LogException(error); }
            finally { RenderSettings.ambientLight = oldAmbient; UnityEngine.Object.DestroyImmediate(cameraObject); UnityEngine.Object.DestroyImmediate(lightObject); }
        }
    }
}



