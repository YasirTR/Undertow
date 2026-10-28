using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Undertow.Interaction;

namespace Undertow.EditorTools
{
    public static class ExpandHomeLayout
    {
        private static Transform additions;
        private static Material wood, skin;
        private static Transform Find(string name) => UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(t=>t.name==name);
        [MenuItem("Undertow/Blockout/Expand home and correct seated mother (once)")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            if(GameObject.Find("HomeLayout_v6")!=null) throw new Exception("Home revision already applied.");
            additions=new GameObject("HomeLayout_v6").transform;
            additions.SetParent(Find("03_Home"),false);
            wood=Find("Sofa").GetComponentInChildren<Renderer>().sharedMaterial;
            skin=Find("Mother_Seated_Head").GetComponentInChildren<Renderer>().sharedMaterial;
            Set("LivingRoomFloor",new(-24,-.1f,-11.5f),new(6,.2f,7));
            Set("BedroomFloor",new(-19,-.1f,-10.5f),new(4,.2f,5));
            Set("Ceiling_LivingRoom",new(-24,2.8f,-11.5f),new(6,.2f,7));
            Set("Ceiling_Bedroom",new(-19,2.8f,-10.5f),new(4,.2f,5));
            Set("Wall_West",new(-27,1.35f,-11.5f),new(.2f,2.7f,7));
            Set("Wall_East",new(-17,1.35f,-10.5f),new(.2f,2.7f,5));
            Set("Wall_South",new(-24,1.35f,-15),new(6,2.7f,.2f));
            Set("Bedroom_SouthWall",new(-19,1.35f,-13),new(4,2.7f,.2f));
            Set("LivingRoom_EastReturn",new(-21,1.35f,-14),new(.2f,2.7f,2));
            Set("Entrance_Left",new(-25.25f,1.35f,-8),new(3.5f,2.7f,.2f));
            Set("Entrance_Right",new(-19.75f,1.35f,-8),new(5.5f,2.7f,.2f));
            Set("RoomDoor_Left",new(-21,1.35f,-12),new(.2f,2.7f,2));
            Set("RoomDoor_Right",new(-21,1.35f,-9),new(.2f,2.7f,2));
            Set("WindowWall_Bottom",new(-17,.55f,-10.5f),new(.2f,1.1f,5));
            Set("WindowWall_Top",new(-17,2.4f,-10.5f),new(.2f,.6f,5));
            Move(new(.5f,0,0),"WindowWall_North","Window_Sill","Window_Mullion");
            Set("WindowWall_South",new(-17,1.6f,-12.525f),new(.2f,1,.95f));

            Move(new(-.35f,0,-.6f),"BreakfastTable","Breakfast_MotherChair","Breakfast_PlayerEmptyChair","MotherChair_Backrest","PlayerChair_Backrest","Mother_HeadOnTable_Pose","Ending_EmptyChair_View");
            MoveMatching(new(-.35f,0,-.6f),"Table_Leg","Breakfast_Plate","Breakfast_Cup");
            Move(new(-1,0,0),"JewelryLocation","Jewelry_Item_Placeholder","Jewelry_DustTrace_Anchor_RESERVED");
            Move(new(.3f,0,-.35f),"Bed","Bed_Pillow","Bed_Blanket");
            Move(new(.25f,0,0),"Search_Drawers","Drawer_Front_0","Drawer_Front_1","Drawer_Front_2","Search_Drawers_ObservePoint");
            Move(new(0,0,-.5f),"Search_Wardrobe","Wardrobe_Hinge_0","Wardrobe_Hinge_1","Wardrobe_SearchPoint_0","Wardrobe_SearchPoint_1","Search_Wardrobe_ObservePoint");
            Move(new(.5f,0,0),"Mirror_PLACEHOLDER_NotReflection","Mirror_Frame_Top","Mirror_Frame_Bottom","Mirror_Frame_Side","Mirror_Frame_Side_2","Mirror_ObservePoint");
            Move(new(-.2f,0,-.35f),"LivingRoom_Rug");
            Move(new(.15f,0,0),"Bedroom_Rug","home.search.info");
            Move(new(-.5f,0,-.5f),"LivingRoom_Practical","LivingRoom_Practical_Fixture");
            Move(new(.15f,0,-.15f),"Bedroom_Practical","Bedroom_Practical_Fixture");
            Set("TV",new(-21.3f,1.1f,-13.45f),new(.25f,.7f,1.1f));
            Set("TV_Stand",new(-21.43f,.28f,-13.45f),new(.4f,.56f,1.15f));
            Set("Sofa",new(-26.35f,.21f,-11.2f),new(.92f,.42f,2.1f));
            Set("Sofa_Backrest",new(-26.78f,.75f,-11.2f),new(.14f,.72f,2.1f));
            Box("Sofa_Arm_North",new(-26.35f,.53f,-10.2f),new(.92f,.26f,.13f),wood,true);
            Box("Sofa_Arm_South",new(-26.35f,.53f,-12.2f),new(.92f,.26f,.13f),wood,true);
            PoseMother();
            AlignDoor("home.entrance",new(-23.495f,0,-8));
            AlignDoor("home.bedroom.door",new(-21,0,-10.005f));
            Physics.SyncTransforms();
            Validate();
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Preview();
        }
        private static void Set(string name,Vector3 p,Vector3 size)
        {
            var t=Find(name); t.position=p;
            var visual=t.Find("Visual");
            if(visual==null) throw new Exception("Missing replaceable visual: "+name);
            visual.localScale=size;
            if(t.TryGetComponent<BoxCollider>(out var collider)) { collider.center=Vector3.zero; collider.size=size; }
        }
        private static void Move(Vector3 delta,params string[] names) { foreach(var name in names) Find(name).position+=delta; }
        private static void MoveMatching(Vector3 delta,params string[] prefixes)
        {
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                if(prefixes.Any(prefix=>t.name==prefix || t.name.StartsWith(prefix+"_"))) t.position+=delta;
        }
        private static Transform Box(string name,Vector3 p,Vector3 size,Material material,bool solid)
        {
            var root=new GameObject(name).transform; root.SetParent(additions,false); root.position=p;
            if(solid) root.gameObject.AddComponent<BoxCollider>().size=size;
            var visual=GameObject.CreatePrimitive(PrimitiveType.Cube); visual.name="Visual"; visual.transform.SetParent(root,false); visual.transform.localScale=size;
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>()); visual.GetComponent<Renderer>().sharedMaterial=material;
            return root;
        }
        private static void PoseMother()
        {
            var pose=new GameObject("Mother_Seated_Blockout").transform; pose.SetParent(additions,false);
            pose.position=new(-26.15f,0,-11.2f);
            var toward=Find("TV").position-pose.position; toward.y=0; pose.rotation=Quaternion.LookRotation(toward);
            void Existing(string name,Vector3 local,Vector3 size)
            {
                var t=Find(name); t.SetParent(pose,false); t.localPosition=local; t.localRotation=Quaternion.identity; t.Find("Visual").localScale=size;
            }
            Existing("Mother_Seated_Torso",new(0,.85f,0),new(.38f,.58f,.25f));
            Existing("Mother_Seated_Head",new(0,1.30f,.01f),new(.23f,.28f,.23f));
            Existing("Mother_Seated_Legs",new(0,.49f,.02f),new(.36f,.14f,.25f));
            void Part(string name,Vector3 local,Vector3 size)
            {
                var t=Box(name,Vector3.zero,size,skin,false); t.SetParent(pose,false); t.localPosition=local;
            }
            Part("Mother_Neck",new(0,1.15f,0),new(.1f,.1f,.1f));
            foreach(int side in new[]{-1,1})
            {
                Part("Mother_Thigh_"+side,new(side*.115f,.49f,.20f),new(.14f,.14f,.38f));
                Part("Mother_Shin_"+side,new(side*.115f,.27f,.36f),new(.12f,.40f,.12f));
                Part("Mother_Foot_"+side,new(side*.115f,.05f,.44f),new(.14f,.10f,.27f));
                Part("Mother_UpperArm_"+side,new(side*.25f,.88f,.01f),new(.105f,.38f,.105f));
                Part("Mother_Forearm_"+side,new(side*.25f,.70f,.15f),new(.10f,.10f,.32f));
                Part("Mother_Hand_"+side,new(side*.25f,.68f,.32f),new(.10f,.07f,.13f));
            }
            var marker=Find("Mother_TV_Pose"); marker.SetPositionAndRotation(pose.position,pose.rotation);
            Find("Mother_Standing_LookAt_Pose").position=new(-24.7f,0,-11.3f);
        }
        private static void AlignDoor(string id,Vector3 hingePosition)
        {
            var door=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Single(t=>t.stableId==id);
            door.transform.position=hingePosition;
            var leaf=door.transform.Find("DoorLeaf"); leaf.localPosition=new(.495f,1.05f,0);
            leaf.Find("Visual").localScale=new(.99f,2.08f,.07f);
            leaf.GetComponent<BoxCollider>().size=new(.99f,2.08f,.07f);
            foreach(int side in new[]{-1,1})
            {
                var handle=Box(id+"_Handle_"+side,Vector3.zero,new(.12f,.035f,.04f),wood,false);
                handle.SetParent(leaf,false); handle.localPosition=new(.35f,-.02f,side*.065f);
            }
        }
        public static void Validate()
        {
            BuildInteractionBlockout.Validate();
            InstallDealerModel.Validate();
            var doors=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Where(t=>t.stableId=="home.entrance" || t.stableId=="home.bedroom.door").ToArray();
            foreach(var d in doors) {d.TryInteract(false,out _); d.Tick(1); if(!d.IsOpen) throw new Exception("Door cannot open: "+d.stableId);}
            Physics.SyncTransforms();
            Vector3[][] paths={
                new[]{new Vector3(-23,0,-6.8f),new Vector3(-23,0,-9.5f),new Vector3(-23,0,-10.5f),new Vector3(-19.9f,0,-10.5f)},
                new[]{new Vector3(-23,0,-9.5f),new Vector3(-25.4f,0,-9.5f)},
                new[]{new Vector3(-23,0,-10.5f),new Vector3(-23.8f,0,-12.1f)},
                new[]{new Vector3(-19.9f,0,-10.5f),new Vector3(-19.3f,0,-9.5f)},
                new[]{new Vector3(-19.9f,0,-10.5f),new Vector3(-20.15f,0,-11.4f)}
            };
            int samples=0;
            foreach(var path in paths) for(int segment=1;segment<path.Length;segment++)
            {
                int count=Mathf.CeilToInt(Vector3.Distance(path[segment-1],path[segment])/.15f);
                for(int i=0;i<=count;i++)
                {
                    var p=Vector3.Lerp(path[segment-1],path[segment],i/(float)count);
                    var hits=Physics.OverlapCapsule(p+Vector3.up*.34f,p+Vector3.up*1.46f,.3f,~0,QueryTriggerInteraction.Ignore);
                    if(hits.Length>0) throw new Exception("Blocked home route at "+p+": "+string.Join(",",hits.Select(h=>h.name)));
                    if(!Physics.Raycast(p+Vector3.up*.2f,Vector3.down,.3f,~0,QueryTriggerInteraction.Ignore)) throw new Exception("Missing floor at "+p);
                    samples++;
                }
            }
            foreach(var d in doors) {d.TryInteract(false,out _);d.Tick(1);if(d.IsOpen || d.IsMoving) throw new Exception("Door failed to close");}
            foreach(var name in new[]{"Mother_Foot_-1","Mother_Foot_1"})
                if(Mathf.Abs(Find(name).GetComponentInChildren<Renderer>().bounds.min.y)>.01f) throw new Exception("Mother foot not grounded");
            Debug.Log("HOME_LAYOUT_V6_PASS: "+samples+" floor/capsule samples, door open/close, grounded mother, dealer and interaction references.");
        }
        public static void CheckExisting()
        {
            EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath); Validate(); Preview();
        }
        public static void Preview()
        {
            var camera=Camera.main; var oldPos=camera.transform.position; var oldRot=camera.transform.rotation; var oldTarget=camera.targetTexture;
            var mood=camera.transform.Find("Camera_DarkTrial").GetComponent<Volume>(); float weight=mood.weight; mood.weight=0;
            var rt=new RenderTexture(1200,800,24); camera.targetTexture=rt;
            Directory.CreateDirectory("Artifacts/HomeLayoutPreview");
            foreach(var shot in new[]{("Mother",new Vector3(-24,1.5f,-10.1f),new Vector3(-26.2f,.75f,-11.2f)),("Door",new Vector3(-23,1.65f,-9.6f),new Vector3(-23,1.05f,-8)),("Room",new Vector3(-20.3f,1.65f,-10.1f),new Vector3(-18.2f,.9f,-11.5f))})
            {
                camera.transform.position=shot.Item2;camera.transform.LookAt(shot.Item3);camera.Render();camera.Render();
                RenderTexture.active=rt;var image=new Texture2D(1200,800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1200,800),0,0);image.Apply();
                File.WriteAllBytes("Artifacts/HomeLayoutPreview/"+shot.Item1+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
            }
            RenderTexture.active=null; camera.targetTexture=oldTarget; camera.transform.SetPositionAndRotation(oldPos,oldRot);mood.weight=weight;UnityEngine.Object.DestroyImmediate(rt);
        }
    }
}
