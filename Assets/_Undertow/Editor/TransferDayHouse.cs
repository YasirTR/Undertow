using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Undertow.Interaction;
using Undertow.Progression;
using Undertow.Presentation;

namespace Undertow.EditorTools
{
    // Explicitly invoked tooling only: never regenerates scenes on import.
    [InitializeOnLoad] public static class TransferDayHouse
    {
        const string Folder = "Assets/_Undertow/Scenes/Sandbox/Yasir/";
        const string Output = "Artifacts/DayHouseTransfer";
        const string SuiteKey = "Undertow.DayHouseTransfer.Suite";
        static TransferDayHouse() { EditorApplication.update += SuiteTick; }

        public static void PlayChecks()
        {
            BeginSuite(2);
        }

        public static void PlayRemaining()
        {
            BeginSuite(3);
        }

        public static void PlayDayFour()
        {
            BeginSuite(4);
        }

        static void BeginSuite(int day, int end = 4)
        {
            SessionState.SetBool(SuiteKey + "Background", Application.runInBackground);
            SessionState.SetInt(SuiteKey, day); SessionState.SetInt(SuiteKey + "End", end);
            SessionState.SetBool(SuiteKey + "Started", false);
        }

        public static void FinishDayThree()
        {
            var scene = EditorSceneManager.OpenScene(Folder + "day 3.unity");
            var all = All(scene);
            var house = all.Single(t => t.name == "DayOne_EV_HouseTrial" && t.gameObject.activeInHierarchy);
            var flow = all.Select(t => t.GetComponent<DayThreeFlow>()).Single(t => t != null);
            PlaceDayThreeDetails(all, house.Find("Interior"), flow);
            EditorSceneManager.MarkSceneDirty(scene); Require(EditorSceneManager.SaveScene(scene), "Day 3 detail save failed.");
            BeginSuite(3, 3);
        }

        static void PlaceDayThreeDetails(Transform[] all, Transform interior, DayThreeFlow flow)
        {
            var tvStand = interior.Find("Living_TVStand");
            foreach (var t in tvStand.GetComponentsInChildren<Transform>(true).Where(t => t.name == "TV" || t.name == "Decor_TV")) t.gameObject.SetActive(false);
            var missingTv = all.FirstOrDefault(t => t.name == "DustTrace_MissingTV");
            if (missingTv != null) { var b = BoundsOf(tvStand); missingTv.position = new Vector3(b.center.x, b.max.y + .006f, b.center.z); }
            var storage = all.Single(t => t.name == "Search_Drawers_Transferred");
            var top = BoundsOf(storage);
            bool wasActive = flow.powderObject.activeSelf; flow.powderObject.SetActive(true);
            var powder = BoundsOf(flow.powderObject.transform);
            flow.powderObject.transform.position += new Vector3(top.center.x - powder.center.x, top.max.y + .018f - powder.min.y, top.center.z - powder.center.z);
            flow.powderObject.SetActive(wasActive);
            Guide(flow.guidanceGroups[2], flow.powder.transform.position);
        }

        static void SuiteTick()
        {
            int day = SessionState.GetInt(SuiteKey, 0);
            if (day == 0 || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            try
            {
                string report = "Artifacts/Day" + (day == 2 ? "Two" : day == 3 ? "Three" : "Four") + "PlayChecks.txt";
                if (SessionState.GetBool(SuiteKey + "Started", false))
                {
                    string result = File.ReadAllText(report);
                    Require(result.StartsWith("PASS"), "Day " + day + " runtime checks: " + result);
                    File.Copy(report, Output + "/Day" + day + "Play.txt", true);
                    day++;
                    if (day > SessionState.GetInt(SuiteKey + "End", 4))
                    {
                        SessionState.SetInt(SuiteKey, 0);
                        File.WriteAllText(Output + "/Suite.txt", "PASS: requested runtime checks completed through day " + (day - 1) + "; individual results in Day2Play/Day3Play/Day4Play.txt.");
                        Application.runInBackground = SessionState.GetBool(SuiteKey + "Background", false);
                        EditorApplication.Exit(0); return;
                    }
                    SessionState.SetInt(SuiteKey, day);
                }
                // Each existing checker clears its own session flag on the next EditMode tick.
                // Clear it here too, before loading another scene or entering the next checker's Play session.
                SessionState.SetBool("Undertow.DayTwoChecks", false);
                SessionState.SetBool("Undertow.DayThreeChecks", false);
                SessionState.SetBool("Undertow.DayFourChecks", false);
                EditorSceneManager.OpenScene(Folder + "day " + day + ".unity");
                ValidateAndRender(day);
                CheckWalking(day);
                // Clearance checks temporarily disable door colliders. Reload before the flow suite saves anything.
                EditorSceneManager.OpenScene(Folder + "day " + day + ".unity");
                SessionState.SetBool(SuiteKey + "Started", true);
                if (day == 2) DayTwoPlayChecks.Start();
                else if (day == 3) DayThreePlayChecks.Start();
                else DayFourPlayChecks.Start();
            }
            catch (Exception error)
            {
                SessionState.SetInt(SuiteKey, 0);
                File.WriteAllText(Output + "/Suite.txt", "FAIL: " + error);
                Application.runInBackground = SessionState.GetBool(SuiteKey + "Background", false);
                Debug.LogException(error); EditorApplication.Exit(1);
            }
        }

        static void ValidateAndRender(int day)
        {
            var scene = SceneManager.GetActiveScene(); var all = All(scene);
            Require(all.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) == 0, "Missing script.");
            foreach (var component in all.SelectMany(t => t.GetComponents<Component>()).Where(c => c != null))
            {
                var property = new SerializedObject(component).GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                    var reference = property.objectReferenceValue;
                    Require(reference != null || property.objectReferenceInstanceIDValue == 0, "Broken reference " + component.name + "." + property.propertyPath);
                    var go = reference as GameObject ?? (reference as Component)?.gameObject;
                    Require(go == null || !go.scene.IsValid() || go.scene == scene, "Cross-scene reference " + component.name);
                }
            }
            var house = all.Single(t => t.name == "DayOne_EV_HouseTrial" && t.gameObject.activeInHierarchy);
            var interior = house.Find("Interior"); float floor = interior.Find("Walk_02").localPosition.y;
            var cameraObject = new GameObject("Transfer_ReviewCamera"); var camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false; camera.fieldOfView = 75; camera.nearClipPlane = .03f;
            try
            {
                var positions = new[] { new Vector3(-.4f, floor + 1.6f, 4.4f), new Vector3(2.3f, floor + 1.6f, -.4f), new Vector3(-1.25f, floor + 1.6f, .9f) };
                var goals = new[] { new Vector3(-.4f, floor + 1, .3f), new Vector3(3.6f, floor + .85f, -1.2f), new Vector3(-3, floor + .85f, -1.3f) };
                for (int i = 0; i < positions.Length; i++)
                {
                    camera.transform.position = house.TransformPoint(positions[i]); camera.transform.LookAt(house.TransformPoint(goals[i]));
                    var rt = new RenderTexture(960, 720, 24); var tex = new Texture2D(960, 720, TextureFormat.RGB24, false); var old = RenderTexture.active;
                    try
                    {
                        camera.targetTexture = rt; camera.aspect = 4f / 3; camera.Render(); RenderTexture.active = rt;
                        tex.ReadPixels(new Rect(0, 0, 960, 720), 0, 0); tex.Apply();
                        File.WriteAllBytes(Output + "/Day" + day + "View" + i + ".png", tex.EncodeToPNG());
                    }
                    finally { camera.targetTexture = null; RenderTexture.active = old; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(tex); }
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(cameraObject); }
            File.AppendAllText(Output + "/Validation.txt", "PASS day=" + day + " missing scripts=0; serialized references valid and scene-local; three review renders.\n");
        }

        static void CheckWalking(int day)
        {
            var all = All(SceneManager.GetActiveScene());
            var house = all.Single(t => t.name == "DayOne_EV_HouseTrial" && t.gameObject.activeInHierarchy);
            var points = house.Find("Interior").Cast<Transform>().Where(t => t.name.StartsWith("Walk_")).OrderBy(t => t.name).ToArray();
            var player = all.Select(t => t.GetComponent<Undertow.Player.BlockoutFirstPerson>()).Single(t => t != null);
            var original = player.GetComponent<CharacterController>();
            var doors = all.Select(t => t.GetComponent<InteractionTarget>()).Where(t => t != null && t.kind == InteractionKind.Door)
                .SelectMany(t => t.GetComponentsInChildren<Collider>(true)).Where(c => c.enabled).Distinct().ToArray();
            var actor = new GameObject("Temporary_TransferWalkAgent");
            try
            {
                original.enabled = false;
                foreach (var collider in doors) collider.enabled = false;
                actor.transform.position = points[0].position + Vector3.up * .04f;
                var controller = actor.AddComponent<CharacterController>();
                controller.height = original.height; controller.radius = original.radius; controller.center = original.center;
                controller.stepOffset = original.stepOffset; controller.skinWidth = original.skinWidth; controller.slopeLimit = original.slopeLimit;
                int samples = 0;
                foreach (var point in points.Skip(1))
                {
                    bool arrived = false;
                    for (int i = 0; i < 400; i++)
                    {
                        Physics.SyncTransforms();
                        var delta = point.position - actor.transform.position; delta.y = 0;
                        if (delta.magnitude < .12f) { arrived = true; break; }
                        controller.Move(Vector3.ClampMagnitude(delta, .05f) + Vector3.down * .10f); samples++;
                    }
                    Require(arrived, "Walking obstructed day=" + day + " waypoint=" + point.name + " at=" + actor.transform.position);
                }
                File.AppendAllText(Output + "/Walking.txt", "PASS day=" + day + " actual CharacterController with player dimensions; porch/living/kitchen/hall/bedroom; samples=" + samples + "; door colliders temporarily disabled (open-door clearance).\n");
            }
            finally { UnityEngine.Object.DestroyImmediate(actor); original.enabled = true; foreach (var collider in doors) collider.enabled = true; }
        }
        static Transform[] All(Scene scene) => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        static string PathOf(Transform t) => t == null ? "NULL" : t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static Bounds BoundsOf(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
            Require(renderers.Length > 0, "No renderer: " + root.name);
            var b = renderers[0].bounds;
            foreach (var r in renderers.Skip(1)) b.Encapsulate(r.bounds);
            return b;
        }
        static void CopyPose(Transform target, Transform source)
        {
            target.SetPositionAndRotation(source.position, source.rotation);
            target.localScale = source.lossyScale;
        }
        static bool OldPlot(Vector3 p) => p.x > -29 && p.x < -15 && p.z > -17 && p.z < -6;

        public static void Apply()
        {
            Directory.CreateDirectory(Output);
            var sourceScene = EditorSceneManager.OpenScene(Folder + "day 1.unity");
            var source = All(sourceScene);
            var sourceHouse = source.Single(t => t.name == "DayOne_EV_HouseTrial");
            var sourceTargets = source.Select(t => t.GetComponent<InteractionTarget>()).Where(t => t != null).ToDictionary(t => t.stableId);
            Require(sourceHouse.GetComponentsInChildren<InteractionTarget>(true).Length == 0, "House contains scene-local gameplay.");
            var report = new StringBuilder();
            for (int day = 2; day <= 4; day++)
            {
                var scene = EditorSceneManager.OpenScene(Folder + "day " + day + ".unity", OpenSceneMode.Additive);
                SceneManager.SetActiveScene(scene);
                var all = All(scene);
                Require(!all.Any(t => t.name == "Days_EV_Gameplay"), "House already transferred; preserve edits, day " + day);
                Require(EditorSceneManager.SaveScene(scene, Output + "/BeforeDay" + day + ".unity", true), "Backup failed.");
                // Day 3 already contains an inactive previous trial, disconnected from its live flow.
                // Preserve that user backup intact and exclude its duplicate interaction IDs from this transfer.
                var archive = all.FirstOrDefault(t => t.parent == null && t.name == "House" && !t.gameObject.activeSelf);
                if (archive != null)
                {
                    archive.name = "Archived_PreviousHouse";
                    all = all.Where(t => t != archive && !t.IsChildOf(archive)).ToArray();
                }
                Transform Find(string name) => all.Single(t => t.name == name);
                var targets = all.Select(t => t.GetComponent<InteractionTarget>()).Where(t => t != null).ToDictionary(t => t.stableId);
                var oldRules = all.SelectMany(t => t.GetComponents<MonoBehaviour>()).Where(c => c is DayTwoFlow || c is DayThreeFlow || c is DayFourCrawlQte)
                    .ToDictionary(c => c, c => EditorJsonUtility.ToJson(c));
                var houseObject = UnityEngine.Object.Instantiate(sourceHouse.gameObject);
                houseObject.name = sourceHouse.name;
                SceneManager.MoveGameObjectToScene(houseObject, scene);
                var house = houseObject.transform;
                CopyPose(house, sourceHouse);
                var interior = house.Find("Interior");
                float floor = interior.Find("Walk_02").localPosition.y;
                var gameplay = new GameObject("Days_EV_Gameplay").transform;
                SceneManager.MoveGameObjectToScene(gameplay.gameObject, scene);
                gameplay.position = house.position;
                Vector3 At(float x, float y, float z) => house.TransformPoint(new Vector3(x, y, z));

                // Keep the destination's actual objects, callbacks and progression references.
                foreach (var id in new[] { "home.entrance", "home.bedroom.door", "home.mirror", "home.jewelry" })
                {
                    var target = targets[id]; var reference = sourceTargets[id];
                    target.transform.SetParent(gameplay, true); CopyPose(target.transform, reference.transform);
                    if (target.kind == InteractionKind.Door)
                    {
                        target.openEuler = reference.openEuler;
                        foreach (var child in target.GetComponentsInChildren<Transform>(true).Where(t => t != target.transform))
                        {
                            var relative = AnimationUtility.CalculateTransformPath(child, target.transform);
                            var other = reference.transform.Find(relative);
                            if (other == null) continue;
                            child.localPosition = other.localPosition; child.localRotation = other.localRotation; child.localScale = other.localScale;
                            var box = child.GetComponent<BoxCollider>(); var otherBox = other.GetComponent<BoxCollider>();
                            if (box != null && otherBox != null) { box.center = otherBox.center; box.size = otherBox.size; }
                        }
                    }
                }
                var living = UnityEngine.Object.Instantiate(sourceTargets["home.living.door"].gameObject, gameplay).GetComponent<InteractionTarget>();
                living.name = "LivingRoom_Door"; CopyPose(living.transform, sourceTargets["home.living.door"].transform);
                living.completed = new InteractionSignal();
                if (day == 4) living.enabled = false;
                var planar = all.Select(t => t.GetComponent<PlanarMirror>()).Single(t => t != null);
                var sourcePlanar = source.Select(t => t.GetComponent<PlanarMirror>()).Single(t => t != null);
                planar.transform.SetParent(gameplay, true); CopyPose(planar.transform, sourcePlanar.transform);
                Find("Mirror_ObservePoint").SetParent(gameplay, true); CopyPose(Find("Mirror_ObservePoint"), source.Single(t => t.name == "Mirror_ObservePoint"));
                var jewelry = targets["home.jewelry"];
                jewelry.dustAnchor.SetParent(gameplay, true); CopyPose(jewelry.dustAnchor, sourceTargets["home.jewelry"].dustAnchor);
                var dust = all.Select(t => t.GetComponent<PickupDustTrace>()).Single(t => t != null && t.item == jewelry);
                var sourceDust = source.Select(t => t.GetComponent<PickupDustTrace>()).Single(t => t != null && t.item == sourceTargets["home.jewelry"]);
                dust.trace.transform.SetParent(gameplay, true); CopyPose(dust.trace.transform, sourceDust.trace.transform);

                // Storage keeps its own moving parts and search props; fit the entire assembly to the new furnishing.
                MoveStorage(all, gameplay, interior.Find("Bedroom_Drawers"), "Search_Drawers", "Drawer_Front_", "Drawer_Handle_", "home.drawer.", "home.search.");
                MoveStorage(all, gameplay, interior.Find("Bedroom_Wardrobe"), "Search_Wardrobe", "Wardrobe_Door_", "Wardrobe_Handle_", "home.wardrobe.");
                var mother = Find("Mother_Seated_Blockout");
                mother.SetParent(gameplay, true);
                if (day == 2) mother.position = At(-2.5f, floor + .015f, .4f);
                else
                {
                    var table = BoundsOf(interior.Find("Kitchen_Table"));
                    var oldTable = BoundsOf(Find("BreakfastTable"));
                    mother.position += new Vector3(table.center.x - oldTable.center.x, table.max.y - oldTable.max.y, table.center.z - oldTable.center.z);
                }
                // Disable the old house and its separate decor, after extracting all live gameplay.
                Find("03_Home").gameObject.SetActive(false);
                foreach (var group in new[] { "06_GameplayLayout_v4", "Yasir_Dressing_Decor" })
                    foreach (Transform child in Find(group)) if (OldPlot(child.position)) child.gameObject.SetActive(false);
                foreach (Transform child in Find("09_Interactions_Week3_Ege")) child.gameObject.SetActive(false);
                foreach (var t in all.Where(t => t.name.StartsWith("Düşük_Poli_İç_Mekân") || t.name == "NewModel_Industrial_Glow" || t.name == "NewModel_Turkish_Breakfast"))
                    t.gameObject.SetActive(false);
                foreach (var t in all.Where(t => t.GetComponent<Light>() != null && OldPlot(t.position) && !t.IsChildOf(gameplay)))
                {
                    var reference = source.FirstOrDefault(s => PathOf(s) == PathOf(t));
                    if (reference != null && !reference.gameObject.activeInHierarchy) t.gameObject.SetActive(false);
                    else if (reference != null) t.position = reference.position;
                }
                var player = all.Select(t => t.GetComponent<Undertow.Player.BlockoutFirstPerson>()).Single(t => t != null);
                player.transform.position = At(2.25f, floor + .04f, -.35f);
                player.transform.rotation = Quaternion.Euler(0, 75, 0);
                var two = all.Select(t => t.GetComponent<DayTwoFlow>()).FirstOrDefault(t => t != null && t.gameObject.activeInHierarchy);
                if (two != null)
                {
                    two.breakfastPoint.position = At(-2.3f, floor, -1.2f);
                    two.exitPlane.SetPositionAndRotation(At(interior.Find("Walk_02").localPosition.x, floor, 2.14f), Quaternion.identity);
                    two.exitCamera.transform.position = At(-.45f, floor + 1.65f, -.65f);
                    two.exitCamera.transform.LookAt(two.exitPlane.position + Vector3.up);
                    Guide(two.guidanceGroups[0], two.mirror.transform.position);
                    Guide(two.guidanceGroups[1], two.breakfastPoint.position, "Destination");
                    Guide(two.guidanceGroups[1], At(1.15f, floor, .85f), "BedroomDoor_Approach");
                    Guide(two.guidanceGroups[2], two.jewelry.transform.position);
                    Guide(two.guidanceGroups[3], two.exitPlane.position, "Destination");
                    Guide(two.guidanceGroups[3], two.exitPlane.position + Vector3.forward * 2, "Outside_Approach");
                }
                var three = all.Select(t => t.GetComponent<DayThreeFlow>()).FirstOrDefault(t => t != null && t.gameObject.activeInHierarchy);
                if (three != null)
                {
                    three.livingRoomPoint.position = At(-2.3f, floor, .55f); three.bedroomPoint.position = At(2.25f, floor, -.35f);
                    three.powderObject.transform.SetParent(gameplay, true);
                    three.powderObject.transform.position = sourceTargets["home.drug.use"].transform.position;
                    Guide(three.guidanceGroups[0], three.livingRoomPoint.position);
                    Guide(three.guidanceGroups[1], three.bedroomPoint.position, "Goal");
                    foreach (var point in three.searchTargets) Guide(three.guidanceGroups[1], point.transform.position, point.stableId);
                    Guide(three.guidanceGroups[2], three.powder.transform.position);
                    Guide(three.guidanceGroups[3], three.roomDoor.transform.position + Vector3.up);
                    Guide(three.guidanceGroups[4], three.mirror.transform.position);
                    PlaceDayThreeDetails(all.Concat(new[] { gameplay.Find("Search_Drawers_Transferred") }).ToArray(), interior, three);
                }
                var four = all.Select(t => t.GetComponent<DayFourCrawlQte>()).FirstOrDefault(t => t != null);
                if (four != null)
                {
                    four.startPoint.position = At(2.25f, floor + .5f, -.35f);
                    four.doorPoint.position = At(1.35f, floor + .4f, .85f);
                    four.view.transform.position = four.startPoint.position;
                    four.view.transform.LookAt(four.doorPoint.position + Vector3.up * .22f);
                    var light = all.FirstOrDefault(t => t.name == "Door_Guidance");
                    if (light != null) { light.position = four.doorPoint.position + Vector3.up * 1.6f; light.LookAt(four.doorPoint); }
                }
                foreach (var c in oldRules.Keys) Require(EditorJsonUtility.ToJson(c) == oldRules[c], "Flow settings/references changed: " + c.name);
                var after = All(scene).Where(t => archive == null || (t != archive && !t.IsChildOf(archive))).ToArray();
                Require(after.Select(t => t.GetComponent<InteractionTarget>()).Where(t => t != null).GroupBy(t => t.stableId).All(g => g.Count() == 1), "Duplicate interaction IDs.");
                Require(after.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) == 0, "Missing script.");
                EditorSceneManager.MarkSceneDirty(scene); Require(EditorSceneManager.SaveScene(scene), "Save failed.");
                report.AppendLine("PASS day=" + day + " house=" + house.position + " original target references/rules preserved; missing scripts=0; unique IDs");
                EditorSceneManager.CloseScene(scene, true);
            }
            File.WriteAllText(Output + "/Apply.txt", report.ToString());
            Debug.Log("DAY_HOUSE_TRANSFER_PASS");
        }

        static void Guide(GameObject group, Vector3 goal, string childName = null)
        {
            foreach (var light in group.GetComponentsInChildren<Light>(true))
            {
                if (childName != null && light.name != childName) continue;
                light.transform.position = goal + Vector3.up * 1.4f; light.transform.LookAt(goal);
            }
        }

        static void MoveStorage(Transform[] all, Transform gameplay, Transform furniture, string bodyName, string fronts, string handles, params string[] ids)
        {
            var body = all.Single(t => t.name == bodyName);
            var pieces = all.Where(t => t == body || t.name.StartsWith(fronts) || t.name.StartsWith(handles) ||
                (t.GetComponent<InteractionTarget>() is InteractionTarget target && ids.Any(id => target.stableId.StartsWith(id))) ||
                (t.GetComponent<SearchPhysicsSpill>() is SearchPhysicsSpill spill && spill.drawer != null && ids.Any(id => spill.drawer.stableId.StartsWith(id))) ||
                t.name.StartsWith("Spill_" + (bodyName == "Search_Drawers" ? "home.drawer." : "home.wardrobe."))).ToArray();
            var wrapper = new GameObject(bodyName + "_Transferred").transform; wrapper.SetParent(gameplay, true);
            foreach (var piece in pieces.Where(t => !pieces.Any(p => p != t && t.IsChildOf(p)))) piece.SetParent(wrapper, true);
            var sourceBounds = BoundsOf(wrapper); var destination = BoundsOf(furniture);
            wrapper.localScale = Vector3.one * Mathf.Min(destination.size.x / sourceBounds.size.x, destination.size.y / sourceBounds.size.y, destination.size.z / sourceBounds.size.z);
            sourceBounds = BoundsOf(wrapper);
            wrapper.position += new Vector3(destination.center.x - sourceBounds.center.x, destination.min.y - sourceBounds.min.y, destination.center.z - sourceBounds.center.z);
            furniture.gameObject.SetActive(false);
        }
        public static void Audit()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            for (int day = 1; day <= 4; day++)
            {
                var scene = EditorSceneManager.OpenScene(Folder + "day " + day + ".unity");
                var all = All(scene);
                report.AppendLine("DAY " + day);
                foreach (var t in all.Where(t => t.parent == null || t.GetComponent<InteractionTarget>() != null ||
                    t.GetComponent<PlanarMirror>() != null || t.name.Contains("Mother") || t.name == "anne" ||
                    t.name.Contains("SoftFill") || t.name.Contains("Lamp") || t.name.Contains("Observe") || t.name.Contains("DustTrace")))
                {
                    report.AppendLine(PathOf(t) + " pos=" + t.position.ToString("F3") + " rot=" + t.eulerAngles + " scale=" + t.lossyScale + " active=" + t.gameObject.activeInHierarchy);
                    foreach (var c in t.GetComponents<MonoBehaviour>().Where(c => c != null)) report.AppendLine("  " + c.GetType().Name + " " + EditorJsonUtility.ToJson(c));
                }
                foreach (var c in all.SelectMany(t => t.GetComponents<MonoBehaviour>()).Where(c => c is DayTwoFlow || c is DayThreeFlow || c is DayFourCrawlQte))
                {
                    report.AppendLine("FLOW " + EditorJsonUtility.ToJson(c));
                    var so = new SerializedObject(c); var prop = so.GetIterator();
                    while (prop.NextVisible(true)) if (prop.propertyType == SerializedPropertyType.ObjectReference && prop.objectReferenceValue is Component component)
                        report.AppendLine(prop.propertyPath + " -> " + PathOf(component.transform) + " pos=" + component.transform.position.ToString("F3"));
                }
            }
            File.WriteAllText(Output + "/Audit.txt", report.ToString());
            Debug.Log("DAY_HOUSE_AUDIT_PASS");
        }
    }
}
