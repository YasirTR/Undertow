using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class LayoutGameplayDetailRevision
    {
        private static Transform details;
        private static Material wood, wall, metal, accent;

        [MenuItem("Undertow/Blockout/Add gameplay layout detail (once)")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(BuildGddBlockout.ScenePath);
            var root = GameObject.Find("Undertow_GDD_Blockout").transform;
            if (root.Find("06_GameplayLayout_v4") != null) throw new InvalidOperationException("Already applied.");
            var home = root.Find("03_Home");
            if (home.Find("LayoutReadability_v3") == null) throw new InvalidOperationException("Apply readability revision first.");
            Directory.CreateDirectory("Artifacts/LayoutBackups");
            File.Copy(BuildGddBlockout.ScenePath, "Artifacts/LayoutBackups/BeforeDetail-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + ".unity");
            details = new GameObject("06_GameplayLayout_v4").transform;
            details.SetParent(root, false);
            wood = home.Find("BreakfastTable").GetComponent<Renderer>().sharedMaterial;
            wall = home.Find("LivingRoomFloor").GetComponent<Renderer>().sharedMaterial;
            metal = home.Find("TV").GetComponent<Renderer>().sharedMaterial;
            accent = home.Find("JewelryLocation").GetComponent<Renderer>().sharedMaterial;
            foreach (var label in UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
                label.GetComponent<Renderer>().enabled = false;

            // Same table footprint and top height; readable top and legs instead of a solid block.
            var table = home.Find("BreakfastTable");
            table.position = new(-23.5f,.715f,-12.7f);
            table.localScale = new(1.4f,.07f,.85f);
            foreach (float x in new[] {-24.08f,-22.92f})
                foreach (float z in new[] {-13.025f,-12.375f})
                    Box("Table_Leg", new(x,.34f,z), new(.09f,.68f,.09f), wood);
            foreach (float x in new[] {-23.95f,-23.05f})
            {
                Shape("Breakfast_Plate", PrimitiveType.Cylinder, new(x,.765f,-12.7f), new(.25f,.01f,.25f), wall, false);
                Shape("Breakfast_Cup", PrimitiveType.Cylinder, new(x,.82f,-12.43f), new(.09f,.07f,.09f), metal, false);
            }
            Box("Bed_Pillow", new(-18.5f,.69f,-12.02f), new(.65f,.18f,.35f), wall, false);
            Box("Bed_Blanket", new(-18.5f,.625f,-11.12f), new(1.35f,.05f,1.4f), wood, false);
            Box("Bedroom_Rug", new(-19.85f,.008f,-10.55f), new(.75f,.012f,1.9f), wood, false);
            Box("LivingRoom_Rug", new(-23.35f,.008f,-10.3f), new(1.7f,.012f,1.7f), wood, false);
            Box("TV_Stand", new(-21.43f,.28f,-12.9f), new(.4f,.56f,1.15f), wood);
            for (int i=0;i<3;i++)
            {
                Box("Drawer_Front_"+i, new(-19.5f,.18f+i*.26f,-8.775f), new(1.12f,.23f,.04f), wood, false);
                Box("Drawer_Handle_"+i, new(-19.5f,.18f+i*.26f,-8.81f), new(.2f,.035f,.035f), metal, false);
            }
            for (int i=0;i<2;i++)
                Box("Wardrobe_Door_"+i, new(-20.58f+i*.46f,1,-11.675f), new(.43f,1.92f,.04f), wood, false);
            Box("Mirror_Frame_Top", new(-17.69f,2.23f,-9.5f), new(.1f,.06f,.92f), wood, false);
            Box("Mirror_Frame_Bottom", new(-17.69f,.67f,-9.5f), new(.1f,.06f,.92f), wood, false);
            foreach (float z in new[] {-9.94f,-9.06f})
                Box("Mirror_Frame_Side", new(-17.69f,1.45f,z), new(.1f,1.5f,.06f), wood, false);
            // A genuine visual window opening, with the old invisible wall collider retained.
            home.Find("Wall_East").GetComponent<Renderer>().enabled = false;
            Box("WindowWall_Bottom", new(-17.5f,.55f,-10.25f), new(.2f,1.1f,4.5f), wall);
            Box("WindowWall_Top", new(-17.5f,2.4f,-10.25f), new(.2f,.6f,4.5f), wall);
            Box("WindowWall_North", new(-17.5f,1.6f,-9.325f), new(.2f,1,2.65f), wall);
            Box("WindowWall_South", new(-17.5f,1.6f,-12.275f), new(.2f,1,.45f), wall);
            Box("Window_Sill", new(-17.53f,1.08f,-11.35f), new(.35f,.08f,1.5f), wood);
            Box("Window_Mullion", new(-17.5f,1.6f,-11.35f), new(.08f,1,.05f), wood, false);
            // One static first-day seated proxy, not three simultaneous mothers.
            Shape("Mother_Seated_Torso", PrimitiveType.Cube, new(-25.2f,.92f,-10.9f), new(.4f,.58f,.45f), accent, false);
            Shape("Mother_Seated_Head", PrimitiveType.Sphere, new(-25.18f,1.38f,-10.9f), new(.25f,.3f,.25f), accent, false);
            Box("Mother_Seated_Legs", new(-24.88f,.46f,-10.9f), new(.45f,.15f,.4f), accent, false);
            var dust = new GameObject("Jewelry_DustTrace_Anchor_RESERVED");
            dust.transform.SetParent(details, false);
            dust.transform.position = new(-25.3f,.805f,-8.65f);
            var crawl = new GameObject("CrawlRoute_Start_RESERVED");
            crawl.transform.SetParent(details, false);
            crawl.transform.position = new(-19.8f,0,-11);
            AddLight("LivingRoom_Practical", new(-23.5f,2.45f,-11), new Color(1,.85f,.68f), 1.8f, 6);
            AddLight("Bedroom_Practical", new(-19.3f,2.45f,-10.3f), new Color(.78f,.86f,1), 1.3f, 4);
            // GDD street objects sit outside the tested sidewalk / dealer approach.
            Box("Dealer_Dumpster", new(10.9f,.55f,-13.4f), new(1.2f,1.1f,1.6f), metal);
            Box("Dealer_PalletStack", new(10.9f,.25f,-15), new(1.1f,.5f,1), wood);
            foreach (var p in new[] {new Vector3(-25,0,5),new Vector3(-9,0,-2.7f),new Vector3(10.8f,0,-7)})
            {
                Box("StreetLamp_Pole", p+Vector3.up*1.75f, new(.13f,3.5f,.13f), metal);
                Box("StreetLamp_Head", p+Vector3.up*3.5f, new(.6f,.15f,.3f), wall);
            }
            Box("Hospital_Window_Placeholder", new(21,1.65f,19.87f), new(2,1.3f,.05f), wall, false);
            var view = new GameObject("Hospital_Bed_View_RESERVED").transform;
            view.SetParent(details, false);
            view.position = new(21,.95f,17.8f);
            view.LookAt(new Vector3(21,1.65f,19.87f));
            PrepareReplaceableVisuals(root);
            Physics.SyncTransforms();
            LayoutScaleRevision.Validate();
            // Check the low passage reserved for the final crawl; no QTE rules are implemented.
            foreach (var p in new[] {new Vector3(-19.8f,0,-11),new Vector3(-19.8f,0,-10.5f),new Vector3(-21,0,-10.5f)})
                if (Physics.CheckCapsule(p+Vector3.up*.2f,p+Vector3.up*.35f,.18f))
                    throw new InvalidOperationException("Crawl staging point blocked: "+p);
            if (typeof(Undertow.Player.BlockoutFirstPerson).GetMethod("OnGUI", System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance) != null)
                throw new InvalidOperationException("Debug HUD remains.");
            EditorSceneManager.SaveScene(scene);
            BuildGddBlockout.CapturePreview();
            Debug.Log("UNDERTOW_GAMEPLAY_LAYOUT_PASS: routes, floor support, crawl staging points, no OnGUI HUD; saved.");
        }

        private static void Box(string name, Vector3 position, Vector3 size, Material mat, bool solid=true)
            => Shape(name,PrimitiveType.Cube,position,size,mat,solid);
        private static void Shape(string name, PrimitiveType shape, Vector3 position, Vector3 size, Material mat, bool solid)
        {
            var go=GameObject.CreatePrimitive(shape);
            string baseName=name;
            for (int suffix=2; details.Find(name)!=null; suffix++) name=baseName+"_"+suffix;
            go.name=name;
            go.transform.SetParent(details,false);
            go.transform.position=position;
            go.transform.localScale=size;
            go.GetComponent<Renderer>().sharedMaterial=mat;
            if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        }
        private static void PrepareReplaceableVisuals(Transform root)
        {
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var owner=filter.transform;
                var renderer=owner.GetComponent<MeshRenderer>();
                if (renderer==null || owner.name=="Visual") continue;
                if (owner.childCount!=0) throw new InvalidOperationException("Review mesh children before separating: "+owner.name);
                var scale=owner.localScale;
                var child=new GameObject("Visual");
                child.transform.SetParent(owner,false);
                child.transform.localScale=scale;
                child.layer=owner.gameObject.layer;
                child.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
                var visual=child.AddComponent<MeshRenderer>();
                EditorUtility.CopySerialized(renderer,visual);
                foreach (var collider in owner.GetComponents<Collider>())
                {
                    if (collider is BoxCollider box)
                    {
                        box.center=Vector3.Scale(box.center,scale);
                        box.size=Vector3.Scale(box.size,scale);
                    }
                    else if (collider is CapsuleCollider capsule && capsule.direction==1)
                    {
                        capsule.center=Vector3.Scale(capsule.center,scale);
                        capsule.height*=scale.y;
                        capsule.radius*=Mathf.Max(scale.x,scale.z);
                    }
                    else if (collider is SphereCollider sphere)
                    {
                        sphere.center=Vector3.Scale(sphere.center,scale);
                        sphere.radius*=Mathf.Max(scale.x,Mathf.Max(scale.y,scale.z));
                    }
                    else throw new InvalidOperationException("Unsupported collider: "+owner.name);
                }
                owner.localScale=Vector3.one;
                UnityEngine.Object.DestroyImmediate(renderer);
                UnityEngine.Object.DestroyImmediate(filter);
                if (owner.localScale!=Vector3.one || owner.Find("Visual")==null)
                    throw new InvalidOperationException("Asset replacement structure failed: "+owner.name);
            }
        }
        private static void AddLight(string name, Vector3 position, Color color, float intensity, float range)
        {
            Box(name+"_Fixture",position+Vector3.up*.17f,new(.28f,.08f,.28f),wall,false);
            var go=new GameObject(name);
            go.transform.SetParent(details,false);
            go.transform.position=position;
            var light=go.AddComponent<Light>();
            light.type=LightType.Point;
            light.color=color;
            light.intensity=intensity;
            light.range=range;
            light.shadows=LightShadows.None;
        }
    }
}
