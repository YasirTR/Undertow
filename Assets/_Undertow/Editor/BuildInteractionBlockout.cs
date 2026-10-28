using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Undertow.Interaction;
using Undertow.Player;

namespace Undertow.EditorTools
{
    public static class BuildInteractionBlockout
    {
        public const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity";
        private static Transform root;
        private static Material material;

        [MenuItem("Undertow/Interaction/Create GDD interaction scene (once)")]
        public static void Build()
        {
            if (File.Exists(ScenePath)) throw new InvalidOperationException("Interaction scene exists; edit it directly instead of overwriting it.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(BuildGddBlockout.ScenePath);
            root = new GameObject("09_Interactions_Week3_Ege").transform;
            material = Find("Jewelry_Item_Placeholder").GetComponentInChildren<Renderer>().sharedMaterial;
            var player = UnityEngine.Object.FindFirstObjectByType<BlockoutFirstPerson>();
            var interactor = player.gameObject.AddComponent<PlayerInteractor>();
            interactor.view = player.GetComponentInChildren<Camera>();

            Door("home.entrance", "Giriş kapısı", new Vector3(-23.5f,0,-8), 0, false);
            Door("home.bedroom.door", "Oda kapısı", new Vector3(-21,0,-10), 90, true);
            HollowFurniture(Find("Search_Drawers"));
            HollowFurniture(Find("Search_Wardrobe"), -1);
            for (int i = 0; i < 3; i++)
            {
                var front = Find("Drawer_Front_" + i);
                var handle = Find("Drawer_Handle_" + i);
                handle.SetParent(front, true);
                EnsureCollider(front);
                var drawer = Target(front, "home.drawer." + i, "Çekmece " + (i+1), InteractionKind.Drawer);
                drawer.openOffset = new Vector3(0,0,-.42f);
                // Tray and its contents travel together; meshes can later be replaced independently.
                Box("Tray", front.position + new Vector3(0,-.10f,.22f), new Vector3(1.05f,.035f,.43f), front);
                var item = Box(i == 0 ? "Photo" : i == 1 ? "Document" : "SearchNote", front.position + new Vector3(0,-.065f,.18f), new Vector3(.23f,.025f,.16f), front);
                var inspect = Target(item, "home.search." + i, i == 0 ? "Fotoğraf" : i == 1 ? "Belge" : "Çekmeceyi araştır", InteractionKind.Inspect);
                inspect.requiredContainer = drawer;
                inspect.description = i == 0 ? "Eski bir fotoğraf." : i == 1 ? "Okul başarı belgeleri." : "Buradaki eşyaları gözden geçirdin.";
            }
            for (int i = 0; i < 2; i++)
            {
                var panel = Find("Wardrobe_Door_" + i);
                var pivot = new GameObject("Wardrobe_Hinge_" + i).transform;
                pivot.SetParent(root, false);
                pivot.position = panel.position + Vector3.right * (i == 0 ? -.215f : .215f);
                panel.SetParent(pivot, true);
                EnsureCollider(panel);
                var door = Target(pivot, "home.wardrobe." + i, "Dolap kapağı", InteractionKind.Door);
                door.openEuler = new Vector3(0,i == 0 ? -105 : 105,0);
                var note = Box("Wardrobe_SearchPoint_" + i, panel.position + new Vector3(0,-.35f,-.18f), new Vector3(.25f,.12f,.12f), root);
                var inspect = Target(note, "home.wardrobe.search." + i, "Dolabı araştır", InteractionKind.Inspect);
                inspect.requiredContainer = door;
                inspect.description = "Dolaptaki eşyaları gözden geçirdin.";
            }
            var jewelry = Target(Find("Jewelry_Item_Placeholder"), "home.jewelry", "Mücevher", InteractionKind.Pickup);
            jewelry.dustAnchor = Find("Jewelry_DustTrace_Anchor_RESERVED");
            EnsureCollider(jewelry.transform);
            foreach (var pair in new[] { ("Bed", "home.bed", "Yatak"), ("Mirror_PLACEHOLDER_NotReflection", "home.mirror", "Ayna") })
            {
                var hook = Target(Find(pair.Item1), pair.Item2, pair.Item3, InteractionKind.Action);
                hook.available = false;
                hook.unavailableMessage = pair.Item3 + " — Önce yapmam gerekenleri tamamlamalıyım.";
                hook.description = "";
                EnsureCollider(hook.transform);
            }
            foreach (string name in new[] {"Search_Photos_Placeholder", "Search_Documents_Placeholder"}) Find(name).gameObject.SetActive(false);
            Area("home.entry.info", new Vector3(-23,1,-8.8f), new Vector3(1.3f,2,.6f), "E: etkileşim. Kapı kapalıyken F: oda kapısını kilitle / kilidi aç.");
            Area("home.search.info", new Vector3(-19.5f,1,-9.6f), new Vector3(1.3f,2,.6f), "Çekmeceleri açıp içlerindeki fotoğraf ve belgeleri inceleyebilirsin.");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Validate();
        }
        private static Transform Find(string name)
        {
            var found = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).FirstOrDefault(t => t.name == name);
            if (found == null) throw new InvalidOperationException("Missing layout object: " + name);
            return found;
        }
        private static InteractionTarget Target(Transform t, string id, string label, InteractionKind kind)
        {
            var target = t.gameObject.AddComponent<InteractionTarget>();
            target.stableId = id;
            target.displayName = label;
            target.kind = kind;
            target.movingPart = t;
            target.visual = t.Find("Visual")?.gameObject;
            return target;
        }
        private static void Door(string id, string label, Vector3 position, float yaw, bool canLock)
        {
            var hinge = new GameObject(label + "_InteractionRoot").transform;
            hinge.SetParent(root, false);
            hinge.SetPositionAndRotation(position, Quaternion.Euler(0,yaw,0));
            var leaf = Box("DoorLeaf", Vector3.zero, new Vector3(.96f,2.04f,.065f), hinge);
            leaf.localPosition = new Vector3(.48f,1.02f,0);
            leaf.localRotation = Quaternion.identity;
            var target = Target(hinge,id,label,InteractionKind.Door);
            target.canLock = canLock;
            target.openEuler = new Vector3(0,100,0);
        }
        private static Transform Box(string name, Vector3 position, Vector3 size, Transform parent)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = position;
            var c = t.gameObject.AddComponent<BoxCollider>();
            c.size = size;
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Visual";
            visual.transform.SetParent(t,false);
            visual.transform.localScale = size;
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.GetComponent<Renderer>().sharedMaterial = material;
            return t;
        }
        private static void EnsureCollider(Transform t)
        {
            if (t.GetComponent<Collider>() != null) return;
            var renderer = t.GetComponentInChildren<Renderer>();
            var collider = t.gameObject.AddComponent<BoxCollider>();
            collider.center = t.InverseTransformPoint(renderer.bounds.center);
            collider.size = renderer.bounds.size;
        }
        private static void HollowFurniture(Transform t, int backSign = 1)
        {
            var renderer = t.GetComponentInChildren<Renderer>();
            var bounds = renderer.bounds;
            renderer.enabled = false;
            foreach (var c in t.GetComponents<Collider>()) UnityEngine.Object.DestroyImmediate(c);
            Vector3 p = bounds.center, s = bounds.size;
            Box("Back", p + new Vector3(0,0,backSign*(s.z/2-.025f)), new Vector3(s.x,s.y,.05f), t);
            foreach (int sign in new[] {-1,1})
            {
                Box("Side", p + new Vector3(sign*(s.x/2-.025f),0,0), new Vector3(.05f,s.y,s.z), t);
                Box("Shelf", p + new Vector3(0,sign*(s.y/2-.025f),0), new Vector3(s.x,.05f,s.z), t);
            }
        }
        private static void Area(string id, Vector3 p, Vector3 size, string text)
        {
            var go = new GameObject(id);
            go.transform.SetParent(root,false);
            go.transform.position = p;
            var area = go.AddComponent<InformationArea>();
            area.stableId = id;
            area.message = text;
            var collider = go.GetComponent<BoxCollider>();
            collider.size = size;
            collider.isTrigger = true;
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        public static void Validate()
        {
            var targets = UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None);
            if (targets.Length != 15) throw new Exception("Expected 15 targets, got " + targets.Length);
            if (targets.Any(t => string.IsNullOrWhiteSpace(t.stableId)) || targets.Select(t=>t.stableId).Distinct().Count() != targets.Length) throw new Exception("Invalid interaction IDs");
            if (UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>()?.view == null) throw new Exception("Missing view");
            Debug.Log("INTERACTION_SCENE_VALID: 15 unique targets, player view, two information areas.");
        }
    }
}
