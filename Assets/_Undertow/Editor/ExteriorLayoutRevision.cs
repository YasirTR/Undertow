using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using Undertow.Player;

namespace Undertow.EditorTools
{
    public static class ExteriorLayoutRevision
    {
        private static Material concrete, road, metal, wood, green, hospital;
        private static Transform group;
        [MenuItem("Undertow/Blockout/Develop exterior and atmosphere (once)")]
        public static void Apply()
        {
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.OpenScene(BuildGddBlockout.ScenePath);
            var root=GameObject.Find("Undertow_GDD_Blockout").transform;
            if(root.Find("07_ExteriorLayout_v5")!=null) throw new InvalidOperationException("Already applied.");
            Directory.CreateDirectory("Artifacts/LayoutBackups");
            File.Copy(BuildGddBlockout.ScenePath,"Artifacts/LayoutBackups/BeforeExterior-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")+".unity");
            concrete=Mat("Concrete"); road=Mat("Street"); metal=Mat("Site");
            wood=Mat("Furniture"); green=Mat("Park"); hospital=Mat("Hospital");
            group=new GameObject("07_ExteriorLayout_v5").transform; group.SetParent(root,false);
            var exteriorRoot=group;
            SetGroup(exteriorRoot,"Park_Provisional");
            // A 2 m park entry leads to a small shared space; no friend count or park objective assumed.
            Box("Park_EntryPath",new(-18,.025f,11),new(2,.04f,6),road,false);
            Box("Park_CrossPath",new(-18,.026f,14),new(10,.04f,2),road,false);
            Box("Park_BackFence",new(-18,.8f,20),new(13,1.6f,.15f),metal);
            Box("Park_WestFence",new(-24.5f,.8f,14),new(.15f,1.6f,12),metal);
            Box("Park_EastFence",new(-11.5f,.8f,14),new(.15f,1.6f,12),metal);
            foreach(float x in new[]{-22f,-14f})
            {
                Box("Park_BenchBack",new(x,.85f,10.3f),new(2,.7f,.1f),wood);
                Box("Park_Planter",new(x,.25f,17.5f),new(1.5f,.5f,1.5f),concrete);
                Box("Park_TreeTrunk",new(x,1.7f,17.5f),new(.3f,2.4f,.3f),wood);
                Box("Park_TreeCanopy",new(x,3.2f,17.5f),new(2.8f,2,2.8f),green,false);
            }
            Box("Park_Bin",new(-12.5f,.5f,9),new(.6f,1,.6f),metal);
            SetGroup(exteriorRoot,"Street_Props");
            Box("Street_WestConnection",new(-26,-.1f,3),new(4,.2f,6),road);
            // Facade elements remain outside the clear street and sidewalk.
            Facade(0,7.88f,1,10);
            Facade(0,-3.88f,-1,10);
            Facade(18,-3.88f,-1,12);
            Box("ParkedCar_Body",new(-8,.65f,-10),new(1.8f,1.1f,4.2f),metal);
            Box("ParkedCar_Cabin",new(-8,1.35f,-10.2f),new(1.65f,.65f,2.2f),road,false);
            Box("UtilityPole",new(-10,2.7f,-3),new(.2f,5.4f,.2f),wood);
            Box("OverheadCable",new(-1,5.2f,-3),new(18,.035f,.035f),road,false);
            Box("StreetSign_Pole",new(6,1.2f,-2.8f),new(.08f,2.4f,.08f),metal);
            Box("StreetSign_Plate",new(6,2.2f,-2.8f),new(.8f,.3f,.06f),road,false);
            SetGroup(exteriorRoot,"Hospital_Staging");
            // Hospital: sheltered entrance and readable final-room staging.
            Box("Hospital_EntranceCanopy",new(18,2.8f,7.2f),new(4,.2f,2),hospital);
            Box("Hospital_CrossVertical",new(18,3.6f,7.9f),new(.25f,1,.12f),hospital,false);
            Box("Hospital_CrossHorizontal",new(18,3.6f,7.89f),new(.85f,.25f,.12f),hospital,false);
            Box("Hospital_ReceptionCounter",new(13,.55f,11),new(1.3f,1.1f,2.8f),wood);
            Box("Hospital_PrivacyScreen",new(19.1f,1.1f,17.7f),new(.12f,2.2f,3.5f),hospital);
            Box("Hospital_MonitorStand",new(23,.55f,17.5f),new(.65f,1.1f,.6f),metal);
            Box("Hospital_Monitor",new(23,1.3f,17.5f),new(.6f,.45f,.12f),road,false);
            Box("Hospital_IVPole",new(22.5f,1.1f,18.8f),new(.07f,2.2f,.07f),metal);
            Box("Hospital_IVBag",new(22.5f,1.9f,18.8f),new(.2f,.35f,.12f),hospital,false);
            Box("Hospital_Trolley",new(23,.4f,15.6f),new(.7f,.8f,.5f),metal);
            Box("Hospital_Report",new(23,.815f,15.6f),new(.21f,.02f,.3f),hospital,false);
            Box("Hospital_WaterJug",new(23.2f,.95f,15.6f),new(.12f,.25f,.12f),hospital,false);
            Box("Hospital_Chair",new(13,.3f,17),new(.7f,.6f,.7f),wood);
            Box("Hospital_ChairBack",new(13,.85f,17.3f),new(.7f,.7f,.12f),wood);
            Box("Hospital_Bin",new(12.3f,.35f,19),new(.5f,.7f,.5f),metal);
            Box("Hospital_CeilingFixture",new(21,2.95f,17),new(1,.08f,.35f),hospital,false);
            Box("Ceiling_Hospital",new(18,3.1f,14),new(13,.2f,12),hospital);
            SetGroup(exteriorRoot,"DistantScenery_VisualOnly");
            // Visual-only distant street extensions. They are not playable areas.
            foreach(float side in new[]{-1f,1f})
            {
                Box("Distant_Road",new(side*63,-.1f,3),new(70,.2f,6),road,false);
                for(int i=0;i<5;i++)
                {
                    float x=side*(36+i*13);
                    float height=7+(i%3)*2;
                    foreach(float z in new[]{14f,-10f})
                        Box("Distant_Building",new(x,height/2,z),new(10,height,12),concrete,false);
                }
                // Explicit construction closure before the retained invisible boundary collider.
                group=exteriorRoot.Find("Street_Props");
                Box("Street_Closure",new(side*28,.55f,3),new(.5f,1.1f,6),wood);
                for(int i=0;i<4;i++)
                    Box("Closure_Marker",new(side*27.7f,.7f,.75f+i*1.5f),new(.04f,.3f,.6f),hospital,false);
                group=exteriorRoot.Find("DistantScenery_VisualOnly");
            }
            Box("Distant_Alley",new(8,-.1f,-45),new(4,.2f,50),road,false);
            SetGroup(exteriorRoot,"Boundary_Closures");
            Box("Alley_Closure",new(8,.65f,-22),new(4,1.3f,.3f),metal);
            foreach(var r in root.Find("05_Boundaries").GetComponentsInChildren<Renderer>()) r.enabled=false;
            Box("North_BackdropWall",new(0,2,25),new(60,4,.4f),concrete);
            Box("South_BackdropWall",new(-11,2,-25),new(38,4,.4f),concrete);
            Box("South_BackdropWall",new(20,2,-25),new(20,4,.4f),concrete);

            var atmosphere=new GameObject("08_AtmosphereTrial"); atmosphere.transform.SetParent(root,false);
            var lights=new GameObject("TrialLights"); lights.transform.SetParent(atmosphere.transform,false);
            Lamp(lights.transform,new(-25,3.2f,5),new Color(1,.63f,.32f),2.5f,9);
            Lamp(lights.transform,new(-9,3.2f,-2.7f),new Color(1,.7f,.42f),2.5f,9);
            Lamp(lights.transform,new(10.8f,3.2f,-7),new Color(1,.6f,.3f),2,8);
            Lamp(lights.transform,new(-18,3,14),new Color(.75f,.84f,1),1.5f,8);
            Lamp(lights.transform,new(18,2.5f,9),new Color(.7f,.85f,1),2,7);
            Lamp(lights.transform,new(21,2.7f,17),new Color(.85f,.92f,1),2,6);
            var volume=atmosphere.AddComponent<Volume>(); volume.isGlobal=true; volume.priority=5;
            const string profilePath="Assets/_Undertow/Art/Blockout/AtmosphereTrial.asset";
            if(File.Exists(profilePath)) throw new InvalidOperationException("Profile already exists; preserve it.");
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            var color=profile.Add<ColorAdjustments>(); color.saturation.Override(-15); color.contrast.Override(8);
            var vignette=profile.Add<Vignette>(); vignette.intensity.Override(.14f);
            var bloom=profile.Add<Bloom>(); bloom.intensity.Override(.15f); bloom.threshold.Override(1.1f);
            AssetDatabase.CreateAsset(profile,profilePath);
            foreach(var component in profile.components) AssetDatabase.AddObjectToAsset(component,profile);
            volume.sharedProfile=profile;
            Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            bool beforeFog=RenderSettings.fog; Color beforeAmbient=RenderSettings.ambientLight;
            var trial=atmosphere.AddComponent<BlockoutAtmosphereTrial>(); trial.Configure(volume,lights);
            trial.enabled=false;
            if(RenderSettings.fog!=beforeFog || RenderSettings.ambientLight!=beforeAmbient || volume.weight!=0)
                throw new InvalidOperationException("Atmosphere rollback failed.");
            trial.enabled=true;
            Physics.SyncTransforms(); LayoutScaleRevision.Validate();
            Check(new(-18,0,7),new(-18,0,14));
            Check(new(-18,0,14),new(-22,0,14));
            Check(new(18,0,7),new(18,0,14));
            Check(new(18,0,14),new(21,0,14));
            Check(new(21,0,14),new(21,0,15.4f));
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            BuildGddBlockout.CapturePreview();
            Debug.Log("UNDERTOW_EXTERIOR_PASS: existing routes, five park/hospital routes, reversible atmosphere; saved.");
        }
        private static void SetGroup(Transform parent,string name)
        {
            group=new GameObject(name).transform; group.SetParent(parent,false);
        }
        private static Material Mat(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/_Undertow/Art/Blockout/"+name+".mat");
        private static void Box(string name,Vector3 position,Vector3 size,Material mat,bool solid=true)
        {
            string baseName=name; for(int i=2;group.Find(name)!=null;i++) name=baseName+"_"+i;
            var owner=new GameObject(name); owner.transform.SetParent(group,false); owner.transform.position=position;
            var visual=GameObject.CreatePrimitive(PrimitiveType.Cube); visual.name="Visual"; visual.transform.SetParent(owner.transform,false);
            visual.transform.localScale=size; visual.GetComponent<Renderer>().sharedMaterial=mat;
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
            if(solid) owner.AddComponent<BoxCollider>().size=size;
        }
        private static void Facade(float x,float z,float direction,float width)
        {
            Box("Facade_Door",new(x,1.1f,z),new(1.2f,2.2f,.12f),wood,false);
            for(int floor=0;floor<2;floor++)
                foreach(float offset in new[]{-3f,3f})
                    Box("Facade_Window",new(x+offset,1.5f+floor*2.8f,z),new(1.3f,1.2f,.12f),road,false);
            Box("Facade_Cornice",new(x,5.9f,z),new(width,.18f,.35f),metal,false);
            Box("Facade_Pipe",new(x-width/2+.25f,2.8f,z),new(.12f,5.6f,.2f),metal,false);
            Box("Facade_Shutter",new(x+2.5f,.9f,z),new(2,1.8f,.15f),metal,false);
        }
        private static void Lamp(Transform parent,Vector3 pos,Color color,float intensity,float range)
        {
            var go=new GameObject("Practical"); go.transform.SetParent(parent,false); go.transform.position=pos;
            var light=go.AddComponent<Light>(); light.type=LightType.Point; light.color=color; light.intensity=intensity;
            light.range=range; light.shadows=LightShadows.None;
        }
        private static void Check(Vector3 a,Vector3 b)
        {
            var d=b-a;
            if(Physics.CapsuleCast(a+Vector3.up*.4f,a+Vector3.up*1.5f,.3f,d.normalized,out var hit,d.magnitude))
                throw new InvalidOperationException("Exterior route blocked: "+hit.collider.name);
            for(float t=0;t<=d.magnitude;t+=.2f)
                if(!Physics.Raycast(a+d.normalized*t+Vector3.up*.25f,Vector3.down,.5f))
                    throw new InvalidOperationException("Missing exterior ground.");
        }
    }
}
