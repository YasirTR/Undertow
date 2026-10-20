using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    // Explicit, one-time revision. Existing objects keep their serialized identities.
    public static class LayoutScaleRevision
    {
        private static Transform house;
        private static Transform exterior;
        private static readonly Vector3[] Route = {
            new(-18,0,7), new(8,0,7), new(8,0,-11.8f), new(8,0,3),
            new(-23,0,3), new(-23,0,-10.5f), new(-19.8f,0,-10.5f),
            new(-19.8f,0,-9.5f), new(-18.6f,0,-9.5f) };

        [MenuItem("Undertow/Blockout/Apply compact layout revision (once)")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(BuildGddBlockout.ScenePath);
            house = GameObject.Find("Undertow_GDD_Blockout/03_Home").transform;
            exterior = GameObject.Find("Undertow_GDD_Blockout/01_Exterior").transform;
            if (house.Find("LayoutScale_v2") != null)
                throw new InvalidOperationException("Revision already applied; edit the scene directly.");
            Directory.CreateDirectory("Artifacts/LayoutBackups");
            File.Copy(BuildGddBlockout.ScenePath, "Artifacts/LayoutBackups/GddBlockout-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".unity");
            Set("LivingRoomFloor", new(-23.5f,-.1f,-11), new(5,.2f,6));
            Set("BedroomFloor", new(-19.25f,-.1f,-10.25f), new(3.5f,.2f,4.5f));
            Set("Wall_West", new(-26,1.35f,-11), new(.2f,2.7f,6));
            Set("Wall_East", new(-17.5f,1.35f,-10.25f), new(.2f,2.7f,4.5f));
            Set("Wall_South", new(-23.5f,1.35f,-14), new(5,2.7f,.2f));
            AddBox("Bedroom_SouthWall", new(-19.25f,1.35f,-12.5f), new(3.5f,2.7f,.2f), materialSource: "BedroomFloor");
            AddBox("LivingRoom_EastReturn", new(-21,1.35f,-13.25f), new(.2f,2.7f,1.5f), materialSource: "LivingRoomFloor");
            Door("Entrance", -26,-17.5f,-23,-8,false);
            Door("RoomDoor", -12.5f,-8,-10.5f,-21,true);
            Set("Sofa", new(-25.35f,.45f,-10.9f), new(1,.9f,2.1f));
            Set("TV", new(-21.3f,1.1f,-12.9f), new(.25f,.7f,1.1f));
            Set("BreakfastTable", new(-23.5f,.375f,-12.7f), new(1.4f,.75f,.85f));
            Set("JewelryLocation", new(-25.3f,.4f,-8.65f), new(.8f,.8f,.6f));
            Set("Bed", new(-18.5f,.3f,-11.3f), new(1.4f,.6f,2));
            Set("Search_Drawers", new(-19.5f,.45f,-8.45f), new(1.2f,.9f,.6f));
            Set("Mirror_PLACEHOLDER_NotReflection", new(-17.65f,1.45f,-9.5f), new(.08f,1.5f,.8f));
            AddBox("Search_Wardrobe", new(-20.35f,1,-12.05f), new(.9f,2,.7f));
            Chair("Breakfast_MotherChair", new(-24.65f,0,-12.7f));
            Chair("Breakfast_PlayerEmptyChair", new(-22.35f,0,-12.7f));
            Point("Mother_TV_Pose", new(-25.2f,0,-10.9f), new(-21.3f,1.1f,-12.9f));
            Point("Mother_Standing_LookAt_Pose", new(-24.65f,0,-12.7f), new(-23,1.65f,-10.5f));
            Point("Mother_HeadOnTable_Pose", new(-24.65f,.45f,-12.7f), new(-23.5f,.75f,-12.7f));
            Point("Mirror_ObservePoint", new(-18.6f,0,-9.5f), new(-17.65f,1.45f,-9.5f));
            Point("Search_Drawers_ObservePoint", new(-19.5f,0,-9.5f), new(-19.5f,.9f,-8.45f));
            Point("Search_Wardrobe_ObservePoint", new(-20.35f,0,-11), new(-20.35f,1,-12.05f));
            Point("Ending_EmptyChair_View", new(-23.5f,1.65f,-11.2f), new(-22.35f,.45f,-12.7f));
            AddBox("Search_Photos_Placeholder", new(-19.8f,.92f,-8.45f), new(.2f,.02f,.15f), false, materialSource: "JewelryLocation");
            AddBox("Search_Documents_Placeholder", new(-19.4f,.92f,-8.45f), new(.21f,.02f,.3f), false, materialSource: "JewelryLocation");
            MoveLabel("Label_SALON", new(-22,0,-13), new(-23.5f,0,-11), 5f/8, 6f/10);
            MoveLabel("Label_KARAKTER ODASI", new(-15,0,-13), new(-19.25f,0,-10.25f), 3.5f/6, 4.5f/10);
            var approach = exterior.Find("Street_HomeApproach");
            approach.position = new(-23,-.1f,-5);
            approach.localScale = new(1.8f,.2f,6);
            // Provide a consistent walking surface beside the 6 m road.
            AddBox("Sidewalk_North", new(2,-.1f,7), new(52,.2f,2), true, exterior, "TV");
            AddBox("Sidewalk_SouthWest", new(-9,-.1f,-1), new(30,.2f,2), true, exterior, "TV");
            AddBox("Sidewalk_SouthEast", new(19,-.1f,-1), new(18,.2f,2), true, exterior, "TV");
            new GameObject("LayoutScale_v2").transform.SetParent(house, false);
            Physics.SyncTransforms();
            Validate();
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            BuildGddBlockout.CapturePreview();
            Debug.Log("UNDERTOW_LAYOUT_REVISION_SAVED");
        }

        private static void Set(string name, Vector3 position, Vector3 size)
        {
            var t = house.Find(name);
            if (t == null) throw new InvalidOperationException("Missing layout object: " + name);
            t.position = position;
            t.localScale = size;
        }
        private static void MoveLabel(string name, Vector3 oldCenter, Vector3 newCenter, float xRatio, float zRatio)
        {
            var label = house.Find(name);
            var offset = label.position - oldCenter;
            label.position = newCenter + new Vector3(offset.x * xRatio, offset.y, offset.z * zRatio);
            // Preserve manual label sizing; only shrink the original default room title.
            if (name == "Label_KARAKTER ODASI" && label.localScale == Vector3.one)
                label.localScale = Vector3.one * .55f;
        }
        private static void Door(string name, float min, float max, float center, float fixedAxis, bool alongZ)
        {
            float a = center - .5f - min, b = max - center - .5f;
            Vector3 Pos(float axis, float y) => alongZ ? new(fixedAxis,y,axis) : new(axis,y,fixedAxis);
            Vector3 Size(float width, float height) => alongZ ? new(.2f,height,width) : new(width,height,.2f);
            Set(name + "_Left", Pos(min + a/2,1.35f), Size(a,2.7f));
            Set(name + "_Right", Pos(center + .5f + b/2,1.35f), Size(b,2.7f));
            Set(name + "_Lintel", Pos(center,2.4f), Size(1,.6f));
        }
        private static void AddBox(string name, Vector3 position, Vector3 size, bool solid = true, Transform parent = null, string materialSource = "BreakfastTable")
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent == null ? house : parent, false);
            go.transform.position = position;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = house.Find(materialSource).GetComponent<Renderer>().sharedMaterial;
            if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        }
        private static void Chair(string name, Vector3 position)
        {
            AddBox(name, position + Vector3.up * .225f, new(.45f,.45f,.45f));
        }
        private static void Point(string name, Vector3 position, Vector3 target)
        {
            var go = new GameObject(name);
            go.transform.SetParent(house, false);
            go.transform.position = position;
            go.transform.LookAt(target);
        }

        public static void Validate()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != BuildGddBlockout.ScenePath) throw new InvalidOperationException("Open GddBlockout first.");
            foreach (var t in scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<Transform>(true)))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0)
                    throw new InvalidOperationException("Missing script: " + t.name);
            if (UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length != 1 || Camera.main == null)
                throw new InvalidOperationException("Expected one main camera.");
            var controller = UnityEngine.Object.FindFirstObjectByType<Undertow.Player.BlockoutFirstPerson>().GetComponent<CharacterController>();
            bool wasEnabled = controller.enabled;
            controller.enabled = false;
            Physics.SyncTransforms();
            try
            {
                for (int i = 1; i < Route.Length; i++) CheckSegment(Route[i-1], Route[i], controller.radius);
                CheckSegment(new(-23,0,-10.5f), new(-23.5f,0,-11.7f), controller.radius);
                CheckSegment(new(-19.8f,0,-10.5f), new(-20.35f,0,-11), controller.radius);
                CheckSegment(new(-23,0,-10.5f), new(-24.7f,0,-9.4f), controller.radius);
                CheckSegment(new(18,0,7), new(18,0,10), controller.radius);
            }
            finally { controller.enabled = wasEnabled; }
            Debug.Log("UNDERTOW_LAYOUT_VALIDATION_PASS: missing scripts, main camera, 12 capsule route segments and floor support samples.");
        }
        private static void CheckSegment(Vector3 a, Vector3 b, float radius)
        {
            var delta = b-a;
            if (Physics.CheckCapsule(a+Vector3.up*.4f,a+Vector3.up*1.5f,radius) ||
                Physics.CapsuleCast(a+Vector3.up*.4f,a+Vector3.up*1.5f,radius,delta.normalized,out var hit,delta.magnitude))
                throw new InvalidOperationException("Blocked layout route: " + a + " -> " + b);
            for (float d=0; d<=delta.magnitude; d+=.2f)
                if (!Physics.Raycast(a+delta.normalized*d+Vector3.up*.2f,Vector3.down,.4f))
                    throw new InvalidOperationException("Missing ground on route: " + a + " -> " + b);
        }
    }
}
