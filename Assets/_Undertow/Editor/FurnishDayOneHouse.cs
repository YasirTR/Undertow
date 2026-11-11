using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using Undertow.Interaction;
using Undertow.UI;
using UnityEngine.Rendering.Universal;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class FurnishDayOneHouse
    {
        const string Output = "Artifacts/HouseInterior";
        const string DayPath = "Assets/_Undertow/Scenes/Sandbox/Yasir/day 1.unity";
        const string RootName = "DayOne_EV_HouseTrial";
        static FurnishDayOneHouse()
        {
            if (File.Exists("Temp/UndertowHouseInteriorAudit.request")) EditorApplication.delayCall += Audit;
            if (File.Exists("Temp/UndertowHouseInteriorApply.request")) EditorApplication.delayCall += Apply;
            if (File.Exists("Temp/UndertowHouseInteriorCheck.request")) EditorApplication.delayCall += StartChecks;
            if (File.Exists("Temp/UndertowHouseInteriorSteps.request")) EditorApplication.delayCall += FixEntry;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key, false))
                { File.WriteAllText(Output+"/WalkStarted.txt", "EnteredPlayMode "+DateTime.Now+" key=true"); Application.runInBackground = true; started = EditorApplication.timeSinceStartup; frame = Time.frameCount; waypoint = 0; actor = null; EditorApplication.update += Tick; }
                if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(Key, false))
                { EditorApplication.update -= Tick; Application.runInBackground = SessionState.GetBool(Key + "Background", false); SessionState.SetBool(Key, false); }
            };
        }
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static Bounds LocalBounds(Transform root, Renderer[] renderers)
        {
            bool first = true; var bounds = new Bounds();
            foreach (var r in renderers)
            {
                var b = r.bounds;
                foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 })
                {
                    var point = root.InverseTransformPoint(b.center + Vector3.Scale(b.extents, new Vector3(x, y, z)));
                    if (first) { bounds = new Bounds(point, Vector3.zero); first = false; } else bounds.Encapsulate(point);
                }
            }
            Require(!first, "No visible bounds."); return bounds;
        }
        static Scene OpenDay()
        {
            var active = SceneManager.GetActiveScene();
            if (active.path != DayPath) { Require(!active.isDirty, "Save unrelated dirty scene first."); active = EditorSceneManager.OpenScene(DayPath, OpenSceneMode.Single); }
            return active;
        }
        const string Key = "Undertow.HouseInterior";
        static float floorY, left, right, back, front, hallX, hallL, hallR;
        static Transform interior, house;
        static Material wall, bedroomWall, wood, trim, ceiling, metal, glass;
        static Transform[] sources;
        static CharacterController actor;
        static int waypoint, frame;
        static double started;
        static GameObject Box(string name, Vector3 center, Vector3 size, Material material, bool solid = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(interior, false); go.transform.localPosition = center; go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material; if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>()); return go;
        }
        static Material Mat(string name, Color color, float metallic = 0)
        {
            string path = "Assets/_Undertow/Art/HouseInterior/" + name + ".mat";
            var value = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (value == null) { value = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; AssetDatabase.CreateAsset(value, path); }
            value.SetColor("_BaseColor", color); value.SetFloat("_Smoothness", .12f); value.SetFloat("_Metallic", metallic); value.SetFloat("_Cull", 0); EditorUtility.SetDirty(value); return value;
        }
        // Rectangular wall cells leave actual door/window openings instead of hiding colliders behind them.
        static void Wall(string name, bool alongX, float plane, float min, float max, Material paint, params Rect[] holes)
        {
            float top = floorY + 2.1f;
            var xs = new[] { min, max }.Concat(holes.SelectMany(h => new[] { Mathf.Clamp(h.xMin, min, max), Mathf.Clamp(h.xMax, min, max) })).Distinct().OrderBy(v => v).ToArray();
            var ys = new[] { floorY, top }.Concat(holes.SelectMany(h => new[] { Mathf.Clamp(h.yMin, floorY, top), Mathf.Clamp(h.yMax, floorY, top) })).Distinct().OrderBy(v => v).ToArray();
            for (int x = 0; x < xs.Length - 1; x++) for (int y = 0; y < ys.Length - 1; y++)
            {
                var center = new Vector2((xs[x] + xs[x + 1]) / 2, (ys[y] + ys[y + 1]) / 2);
                if (holes.Any(h => h.Contains(center)) || xs[x + 1] - xs[x] < .01f || ys[y + 1] - ys[y] < .01f) continue;
                var position = alongX ? new Vector3(center.x, center.y, plane) : new Vector3(plane, center.y, center.x);
                var size = alongX ? new Vector3(xs[x + 1] - xs[x], ys[y + 1] - ys[y], .1f) : new Vector3(.1f, ys[y + 1] - ys[y], xs[x + 1] - xs[x]);
                Box(name + "_" + x + "_" + y, position, size, paint);
            }
            Box(name + "_Skirting", alongX ? new Vector3((min + max) / 2, floorY + .05f, plane) : new Vector3(plane, floorY + .05f, (min + max) / 2), alongX ? new Vector3(max - min, .1f, .13f) : new Vector3(.13f, .1f, max - min), trim, false);
        }
        static Rect[] WindowHoles(bool alongX, float plane)
        {
            return house.Find("Visual").GetComponentsInChildren<Renderer>(true).Where(r => r.name.StartsWith("House_window")).Select(r => LocalBounds(house, new[] { r }))
                .Where(b => Mathf.Abs((alongX ? b.center.z : b.center.x) - plane) < .5f)
                .Select(b => new Rect((alongX ? b.min.x : b.min.z) - .02f, b.min.y, (alongX ? b.size.x : b.size.z) + .04f, b.size.y)).ToArray();
        }
        static void Windows(string name, bool alongX, float plane, Rect[] holes)
        {
            foreach (var h in holes)
            {
                var center = alongX ? new Vector3(h.center.x, h.center.y, plane) : new Vector3(plane, h.center.y, h.center.x);
                Box(name + "_Glass", center, alongX ? new Vector3(h.width, h.height, .018f) : new Vector3(.018f, h.height, h.width), glass, false);
                foreach (int side in new[] { -1, 1 })
                {
                    Box(name + "_Jamb", center + (alongX ? Vector3.right : Vector3.forward) * (h.width * .5f * side), alongX ? new Vector3(.055f, h.height + .07f, .06f) : new Vector3(.06f, h.height + .07f, .055f), trim, false);
                    Box(name + "_Rail", center + Vector3.up * (h.height * .5f * side), alongX ? new Vector3(h.width + .1f, .055f, .06f) : new Vector3(.06f, .055f, h.width + .1f), trim, false);
                }
            }
        }
        static GameObject Furniture(string name, string[] names, Vector3 position, Vector3 maxSize, float yaw = 0, bool solid = true)
        {
            var wrapper = new GameObject(name); wrapper.transform.SetParent(interior, false); wrapper.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            var selected = names.Select(n => sources.FirstOrDefault(t => t.name == n)).Where(t => t != null).ToArray(); Require(selected.Length > 0, "Old furniture missing: " + name);
            Vector3 origin = selected[0].position;
            foreach (var source in selected)
            {
                var copy = UnityEngine.Object.Instantiate(source.gameObject); copy.name = "Decor_" + source.name; copy.transform.SetParent(wrapper.transform, false);
                copy.transform.localPosition = source.position - origin; copy.transform.localRotation = source.rotation; copy.transform.localScale = source.lossyScale;
                foreach (var script in copy.GetComponentsInChildren<MonoBehaviour>(true).Reverse()) UnityEngine.Object.DestroyImmediate(script);
                foreach (var component in copy.GetComponentsInChildren<Component>(true).Where(c => c is Collider || c is Rigidbody || c is Light || c is Camera || c is AudioSource || c is Animator || c is AudioListener).Reverse().ToArray()) UnityEngine.Object.DestroyImmediate(component);
            }
            var rs = wrapper.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray(); Require(rs.Length > 0, "Invisible furniture.");
            var bounds = LocalBounds(house, rs); float scale = Mathf.Min(maxSize.x / Mathf.Max(.001f, bounds.size.x), maxSize.y / Mathf.Max(.001f, bounds.size.y), maxSize.z / Mathf.Max(.001f, bounds.size.z));
            wrapper.transform.localScale = Vector3.one * scale; bounds = LocalBounds(house, rs);
            wrapper.transform.localPosition += new Vector3(position.x - bounds.center.x, position.y - bounds.min.y, position.z - bounds.center.z);
            bounds = LocalBounds(wrapper.transform, rs);
            if (solid) { var collider = wrapper.AddComponent<BoxCollider>(); collider.center = bounds.center; collider.size = bounds.size * .98f; }
            return wrapper;
        }
        static void Lamp(string name, Vector3 position, float intensity, float range)
        {
            Box(name + "_Fixture", position, new Vector3(.32f, .05f, .32f), metal, false);
            var go = new GameObject(name + "_Light"); go.transform.SetParent(interior, false); go.transform.localPosition = position + Vector3.down * .12f;
            var light = go.AddComponent<Light>(); light.type = LightType.Point; light.color = new Color(1, .82f, .64f); light.intensity = intensity; light.range = range; light.shadows = LightShadows.None;
        }
        static void Mark(string name, Vector3 point) { var go = new GameObject(name); go.transform.SetParent(interior, false); go.transform.localPosition = point; }
        static void Apply()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Apply; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowHouseInteriorApply.request"); Directory.CreateDirectory(Output);
            try
            {
                var scene = OpenDay(); house = scene.GetRootGameObjects().Single(g => g.name == RootName).transform;
                Require(house.Find("Interior") == null, "Interior already exists; preserve edits."); EditorSceneManager.SaveScene(scene, Output + "/BeforeDay1.unity", true);
                sources = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Where(t => t != house && !t.IsChildOf(house)).ToArray();
                var protectedState = sources.SelectMany(t => t.GetComponents<Component>()).Where(c => c != null).ToDictionary(c => c, c => EditorJsonUtility.ToJson(c));
                if (!AssetDatabase.IsValidFolder("Assets/_Undertow/Art/HouseInterior")) AssetDatabase.CreateFolder("Assets/_Undertow/Art", "HouseInterior");
                wall = Mat("Living_Paint", new Color(.64f, .62f, .55f)); bedroomWall = Mat("Bedroom_Paint", new Color(.39f, .48f, .48f)); wood = Mat("Wood_Floor", new Color(.29f, .18f, .105f)); trim = Mat("Wood_Trim", new Color(.16f, .10f, .065f)); ceiling = Mat("Ceiling", new Color(.74f, .72f, .65f)); metal = Mat("Kitchen_Metal", new Color(.34f, .36f, .35f), .65f); glass = Mat("Window_Glass", new Color(.12f, .20f, .24f), .4f);
                var go = new GameObject("Interior"); go.transform.SetParent(house, false); interior = go.transform; Undo.RegisterCreatedObjectUndo(go, "Furnish house trial");
                Undo.RecordObject(house.GetComponent<BoxCollider>(), "Replace solid trial collision with room walls"); house.GetComponent<BoxCollider>().enabled = false;
                var body = LocalBounds(house, new[] { house.Find("Visual").GetComponentsInChildren<Renderer>().Single(r => r.name == "House_base") });
                var veranda = LocalBounds(house, new[] { house.Find("Visual").GetComponentsInChildren<Renderer>().Single(r => r.name == "House_veranda.001") });
                var stairs = LocalBounds(house, new[] { house.Find("Visual").GetComponentsInChildren<Renderer>().Single(r => r.name == "House_stairs") });
                floorY = veranda.max.y + .02f; left = body.min.x + .5f; right = body.max.x - .4f; back = body.min.z + .55f; front = 2.12f;
                hallX = stairs.center.x; hallL = hallX - .7f; hallR = hallX + .7f;
                Box("Floor", new Vector3((left + right) / 2, floorY - .07f, (back + front) / 2), new Vector3(right - left, .14f, front - back), trim);
                for (float x = left + .15f; x < right; x += .3f) Box("Floor_Plank", new Vector3(x, floorY + .006f, (back + front) / 2), new Vector3(Mathf.Min(.29f, 2 * (right - x)), .012f, front - back), wood, false);
                Box("Ceiling", new Vector3((left + right) / 2, floorY + 2.14f, (back + front) / 2), new Vector3(right - left + .1f, .08f, front - back + .1f), ceiling);
                var frontWindows = WindowHoles(true, front); var rearWindows = WindowHoles(true, back); var sideWindows = WindowHoles(false, right);
                Wall("Inner_Front", true, front, left, right, wall, frontWindows.Concat(new[] { new Rect(hallX - .6f, floorY, 1.2f, 2.02f) }).ToArray());
                Wall("Inner_Back", true, back, left, right, wall, rearWindows); Wall("Inner_Left", false, left, back, front, wall); Wall("Inner_Right", false, right, back, front, bedroomWall, sideWindows);
                Windows("Front_Window", true, front - .035f, frontWindows); Windows("Rear_Window", true, back + .035f, rearWindows); Windows("Bedroom_Window", false, right - .035f, sideWindows);
                var roomDoor = new Rect(.25f, floorY, 1.2f, 2.02f);
                Wall("Living_Partition", false, hallL, back, front, wall, roomDoor); Wall("Bedroom_Partition", false, hallR, back, front, bedroomWall, roomDoor);
                Wall("Kitchen_Return", true, -.7f, left, left + 2.05f, wall);
                Box("Porch_Collision", new Vector3(hallX, floorY - .08f, front + .5f), new Vector3(1.5f, .12f, 1.15f), wood);
                for (int i = 0; i < 4; i++) Box("Entry_Step_" + i, new Vector3(hallX, floorY * (i + 1) / 8, front + 1.6f - i * .24f), new Vector3(1.4f, floorY * (i + 1) / 4, .32f), wood);
                Furniture("Living_Sofa", new[] { "Sofa" }, new Vector3(left + .62f, floorY + .015f, .65f), new Vector3(.95f, 1.05f, 1.9f));
                Furniture("Living_TVStand", new[] { "TV_Stand", "TV" }, new Vector3(hallL - .48f, floorY + .015f, -.05f), new Vector3(.6f, 1.3f, 1.25f));
                Furniture("Living_Rug", new[] { "LivingRoom_Rug" }, new Vector3((left + hallL) / 2, floorY + .025f, .4f), new Vector3(2.25f, .09f, 1.5f), 0, false);
                Box("Coffee_Table", new Vector3(left + 2.0f, floorY + .38f, .15f), new Vector3(.75f, .07f, .7f), trim, false);
                foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Box("Coffee_Table_Leg", new Vector3(left + 2 + x * .29f, floorY + .17f, .15f + z * .26f), new Vector3(.06f, .34f, .06f), trim, false);
                Furniture("Kitchen_Table", new[] { "Dressed_DiningTable" }, new Vector3(left + 1.4f, floorY + .015f, back + 1.35f), new Vector3(1.15f, .8f, .8f));
                Furniture("Kitchen_Chair", new[] { "Breakfast_MotherChair" }, new Vector3(left + .55f, floorY + .015f, back + 1.35f), new Vector3(.45f, .95f, .45f));
                Furniture("Kitchen_Chair_2", new[] { "Breakfast_PlayerEmptyChair" }, new Vector3(left + 1.4f, floorY + .015f, back + .5f), new Vector3(.45f, .95f, .45f), 90);
                Box("Kitchen_Lower_Cabinets", new Vector3(left + 3.4f, floorY + .43f, back + .32f), new Vector3(1.55f, .86f, .55f), trim);
                Box("Kitchen_Worktop", new Vector3(left + 3.4f, floorY + .89f, back + .32f), new Vector3(1.65f, .06f, .62f), metal, false);
                Box("Kitchen_Upper_Cabinets", new Vector3(left + 3.4f, floorY + 1.67f, back + .2f), new Vector3(1.55f, .55f, .34f), wall, false);
                Furniture("Bedroom_Bed", new[] { "Bed", "Bed_Pillow", "Bed_Blanket" }, new Vector3(right - .7f, floorY + .015f, back + 1.2f), new Vector3(1.22f, 1.0f, 2.05f));
                Furniture("Bedroom_Wardrobe", new[] { "Dressed_WardrobeBody", "Dressed_WardrobeDoor_0", "Dressed_WardrobeDoor_1" }, new Vector3(hallR + .55f, floorY + .015f, back + .36f), new Vector3(.9f, 1.9f, .6f));
                Furniture("Bedroom_Desk", new[] { "Dressed_StudyDesk" }, new Vector3(right - .8f, floorY + .015f, front - .4f), new Vector3(1.1f, .78f, .6f));
                Furniture("Bedroom_Chair", new[] { "Dressed_StudyChair" }, new Vector3(right - .8f, floorY + .015f, front - 1.1f), new Vector3(.48f, .95f, .48f));
                Furniture("Bedroom_Laptop", new[] { "Dressed_Laptop" }, new Vector3(right - .8f, floorY + .80f, front - .42f), new Vector3(.4f, .3f, .3f), 0, false);
                Furniture("Bedroom_Drawers", new[] { "Dressed_DrawerCabinet", "Dressed_Drawer_0", "Dressed_Drawer_1", "Dressed_Drawer_2" }, new Vector3(hallR + .55f, floorY + .015f, front - .4f), new Vector3(.9f, .85f, .5f));
                Lamp("Living", new Vector3((left + hallL) / 2, floorY + 2.02f, .45f), 2.2f, 4.2f); Lamp("Kitchen", new Vector3(left + 2.5f, floorY + 2.02f, back + 1.2f), 1.6f, 3.1f); Lamp("Bedroom", new Vector3((hallR + right) / 2, floorY + 2.02f, -.35f), 1.9f, 3.4f); Lamp("Hall", new Vector3(hallX, floorY + 2.02f, .7f), .65f, 2.2f);
                var points = new[] { new Vector3(hallX, .04f, front + 2.2f), new Vector3(hallX, floorY, front + .65f), new Vector3(hallX, floorY, 1.45f), new Vector3(hallX, floorY, .85f), new Vector3(hallL - .5f, floorY, .85f), new Vector3(left + 2.9f, floorY, .85f), new Vector3(left + 3.3f, floorY, -1.8f), new Vector3(left + 2.9f, floorY, .85f), new Vector3(hallX, floorY, .85f), new Vector3(hallR + .5f, floorY, .85f), new Vector3(hallR + .6f, floorY, -.3f) };
                for (int i = 0; i < points.Length; i++) Mark("Walk_" + i.ToString("D2"), points[i]);
                Require(go.GetComponentsInChildren<InteractionTarget>(true).Length == 0, "Decor copied story interaction IDs.");
                foreach (var pair in protectedState) Require(pair.Key != null && EditorJsonUtility.ToJson(pair.Key) == pair.Value, "Original scene changed: " + pair.Key);
                AssetDatabase.SaveAssets(); PrefabUtility.SaveAsPrefabAssetAndConnect(house.gameObject, "Assets/_Undertow/Prefabs/DayOneHouseFurnished.prefab", InteractionMode.AutomatedAction); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                File.WriteAllText(Output + "/Apply.txt", "PASS: living/kitchen/hall/bedroom; old visual furniture reused without interaction IDs; floor=" + floorY + "; interior=" + new Vector2(right - left, front - back) + "; original components protected=" + protectedState.Count);
                EditorApplication.delayCall += StartChecks;
            }
            catch (Exception error) { File.WriteAllText(Output + "/Apply.txt", "FAIL: " + error); Debug.LogException(error); }
        }
        static void Capture(string name, Vector3 position, Vector3 target)
        {
            var obj = new GameObject("TemporaryInteriorCamera"); var camera = obj.AddComponent<Camera>(); camera.enabled = false; camera.fieldOfView = 72; camera.nearClipPlane = .03f; camera.clearFlags = CameraClearFlags.Skybox;
            camera.transform.position = house.TransformPoint(position); camera.transform.LookAt(house.TransformPoint(target)); camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var rt = new RenderTexture(960, 720, 24); var pixels = new Texture2D(960, 720, TextureFormat.RGB24, false); var old = RenderTexture.active;
            try { camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt; pixels.ReadPixels(new Rect(0, 0, 960, 720), 0, 0); pixels.Apply(); File.WriteAllBytes(Output + "/" + name + ".png", pixels.EncodeToPNG()); }
            finally { camera.targetTexture = null; RenderTexture.active = old; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(pixels); UnityEngine.Object.DestroyImmediate(obj); }
        }
        static void FixEntry()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += FixEntry; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowHouseInteriorSteps.request");
            var scene = OpenDay(); house = scene.GetRootGameObjects().Single(g => g.name == RootName).transform; interior = house.Find("Interior");
            floorY = interior.Find("Walk_02").localPosition.y; hallX = interior.Find("Walk_02").localPosition.x; front = 2.12f;
            wood = interior.Find("Entry_Step_0").GetComponent<Renderer>().sharedMaterial;
            for (int i = 0; i < 4; i++)
            {
                var step = interior.Find("Entry_Step_" + i);
                if (step == null) step = Box("Entry_Step_" + i, Vector3.zero, Vector3.one, wood).transform;
                float height = floorY * (i + 1) / 4;
                step.localPosition = new Vector3(hallX, height / 2, front + 1.6f - i * .24f);
                step.localScale = new Vector3(1.4f, height, .32f);
            }
                        foreach (var step in interior.Cast<Transform>().Where(t => t.name.StartsWith("Entry_Step_"))) step.GetComponent<Collider>().enabled = false;
            var oldRamp = interior.Find("Entry_Ramp_Collision"); if (oldRamp != null) UnityEngine.Object.DestroyImmediate(oldRamp.gameObject);
            var ramp = Box("Entry_Ramp_Collision", new Vector3(hallX, floorY / 2 - .04f, front + 1.725f), new Vector3(1.4f, .08f, Mathf.Sqrt(1.3f * 1.3f + floorY * floorY)), wood);
            ramp.transform.localRotation = Quaternion.Euler(Mathf.Atan2(floorY, 1.3f) * Mathf.Rad2Deg, 0, 0); ramp.GetComponent<Renderer>().enabled = false;
            interior.Find("Walk_00").localPosition = new Vector3(hallX, .04f, front + 2.7f);
            foreach (var temporary in scene.GetRootGameObjects().Where(g => g.name == "TemporaryInteriorCamera").ToArray()) UnityEngine.Object.DestroyImmediate(temporary);
            PrefabUtility.ApplyPrefabInstance(house.gameObject, InteractionMode.AutomatedAction);
            AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Capture("Living", new Vector3(hallX - .55f, floorY + 1.65f, .85f), new Vector3(-3.4f, floorY + 1.1f, .45f));
            Capture("Kitchen", new Vector3(-1.0f, floorY + 1.65f, -.8f), new Vector3(-3.0f, floorY + 1.1f, -2.4f));
            Capture("Bedroom", new Vector3(hallX + 1.1f, floorY + 1.65f, .85f), new Vector3(3.4f, floorY + .85f, -2.0f));
            EditorApplication.delayCall += StartChecks;
        }
        [MenuItem("Undertow/Houses/Check furnished Day1 interior in Play Mode")]
        static void StartChecks()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += StartChecks; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (File.Exists("Temp/UndertowHouseInteriorCheck.request")) File.Delete("Temp/UndertowHouseInteriorCheck.request");
            var scene = OpenDay(); Require(scene.GetRootGameObjects().Any(g => g.name == RootName && g.transform.Find("Interior") != null), "Furnished house missing.");
            foreach (var temporary in scene.GetRootGameObjects().Where(g => g.name == "TemporaryInteriorCamera" || g.name == "TemporaryInteriorWalkAgent").ToArray()) UnityEngine.Object.DestroyImmediate(temporary);
            EditorSceneManager.SaveScene(scene); Directory.CreateDirectory(Output); File.WriteAllText(Output + "/PlayChecks.txt", "RUNNING: interior stairs/door/room traversal.");
            SessionState.SetBool(Key + "Background", Application.runInBackground); SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode();
        }
        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - started > 55) throw new TimeoutException("Interior walking check timed out at waypoint " + waypoint + "; actor=" + (actor != null ? actor.transform.position.ToString() : "NONE"));
                if (Time.frameCount == frame) return; frame = Time.frameCount;
                MenuController.Instance?.Resume();
                house = SceneManager.GetActiveScene().GetRootGameObjects().Single(g => g.name == RootName).transform; interior = house.Find("Interior");
                var points = interior.Cast<Transform>().Where(t => t.name.StartsWith("Walk_")).OrderBy(t => t.name).ToArray();
                if (actor == null)
                {
                    var source = UnityEngine.Object.FindFirstObjectByType<Undertow.Player.BlockoutFirstPerson>().GetComponent<CharacterController>();
                                        foreach(var door in UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Where(t => new[]{"home.entrance","home.bedroom.door","home.living.door"}.Contains(t.stableId)))
                    { if(!door.IsOpen){Require(door.TryInteract(false,out _),"Door blocked before walking: "+door.stableId);door.Tick(2);Require(door.IsOpen,"Door failed to open: "+door.stableId);} }
                    var obj = new GameObject("TemporaryInteriorWalkAgent"); obj.transform.position = points[0].position;
                    actor = obj.AddComponent<CharacterController>(); actor.height = source.height; actor.radius = source.radius; actor.center = source.center; actor.stepOffset = source.stepOffset; actor.skinWidth = source.skinWidth;
                    waypoint = 1; return;
                }
                var direction = points[waypoint].position - actor.transform.position; direction.y = 0;
                actor.Move(Vector3.ClampMagnitude(direction, .07f) + Vector3.down * .06f);
                if (direction.magnitude > .16f) return;
                Require(actor.transform.position.y > house.position.y - .2f && actor.transform.position.y < points[waypoint].position.y + .35f, "Agent fell through floor or did not climb steps.");
                waypoint++;
                if (waypoint < points.Length) return;
                Require(!house.GetComponent<BoxCollider>().enabled && interior.GetComponentsInChildren<InteractionTarget>().Length == 0, "Solid blocker or duplicated story targets.");
                floorY = points[2].localPosition.y; hallX = points[2].localPosition.x;
                Capture("Living", new Vector3(hallX - .55f, floorY + 1.65f, .85f), new Vector3(-3.4f, floorY + 1.1f, .45f));
                Capture("Kitchen", new Vector3(-1.0f, floorY + 1.65f, -.8f), new Vector3(-3.0f, floorY + 1.1f, -2.4f));
                Capture("Bedroom", new Vector3(hallX + 1.1f, floorY + 1.65f, .85f), new Vector3(3.4f, floorY + .85f, -2.0f));
                File.WriteAllText(Output + "/PlayChecks.txt", "PASS: actual player-sized CharacterController climbed porch/entry, crossed living/kitchen/hall/bedroom waypoints; simple colliders; no duplicate InteractionTarget; frames=" + Time.frameCount);
                UnityEngine.Object.Destroy(actor.gameObject); EditorApplication.ExitPlaymode();
            }
            catch (Exception error) { File.WriteAllText(Output + "/PlayChecks.txt", "FAIL waypoint=" + waypoint + ": " + error); Debug.LogException(error); EditorApplication.ExitPlaymode(); }
        }
        static void Audit()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Audit; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete("Temp/UndertowHouseInteriorAudit.request"); Directory.CreateDirectory(Output);
            try
            {
                var scene = OpenDay(); var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                var root = all.Single(t => t.name == RootName); var report = new StringBuilder();
                report.AppendLine("TRIAL pos=" + root.position + "; rotation=" + root.eulerAngles + "; scale=" + root.lossyScale);
                foreach (var r in root.GetComponentsInChildren<Renderer>(true).Where(r => r.name.StartsWith("House_base") || r.name.StartsWith("House_stairs") || r.name.StartsWith("House_veranda") || r.name.StartsWith("House_windows")))
                    report.AppendLine("ENVELOPE " + r.name + " local=" + LocalBounds(root, new[] { r }));
                foreach (var t in all.Where(t => !t.IsChildOf(root) && (t.name.StartsWith("Dressed_") || new[] { "Bed", "Sofa", "TV", "TV_Stand", "Search_Wardrobe", "Search_Drawers", "LivingRoomFloor", "BedroomFloor", "LivingRoom_Rug", "Bedroom_Rug", "Breakfast_MotherChair", "Breakfast_PlayerEmptyChair" }.Contains(t.name))))
                {
                    var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
                    if (rs.Length > 0) report.AppendLine("FURNITURE " + t.name + "; world=" + LocalBounds(t, rs) + "; pos=" + t.position + "; renderers=" + rs.Length);
                }
                File.WriteAllText(Output + "/Audit.txt", report.ToString());
            }
            catch (Exception error) { File.WriteAllText(Output + "/Audit.txt", "FAIL: " + error); Debug.LogException(error); }
        }
    }
}




