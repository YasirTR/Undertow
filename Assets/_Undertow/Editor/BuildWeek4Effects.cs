using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.UI;

namespace Undertow.EditorTools
{
    public static class BuildWeek4Effects
    {
        public const string ScenePath="Assets/_Undertow/Scenes/Sandbox/Ege/Week4_Effects.unity";
        const string Source="Assets/_Undertow/Scenes/Game/Phases/Phase03_Search.unity";
        const string Art="Assets/_Undertow/Art/Week4/";
        [MenuItem("Undertow/Week4/Create effects sandbox (once)")]
        public static void Build()
        {
            if(File.Exists(ScenePath))throw new InvalidOperationException("Week4 scene exists; edit it directly.");
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.OpenScene(Source);
            foreach(var qte in UnityEngine.Object.FindObjectsByType<Undertow.Endings.PrototypeQte>(FindObjectsInactive.Include,FindObjectsSortMode.None))qte.enabled=false;
            foreach(var progression in UnityEngine.Object.FindObjectsByType<Undertow.Progression.GddInteractionConditionsPrototype>(FindObjectsInactive.Include,FindObjectsSortMode.None))progression.enabled=false;
            foreach(var day in UnityEngine.Object.FindObjectsByType<Undertow.Progression.PrototypeDayProgression>(FindObjectsInactive.Include,FindObjectsSortMode.None))day.enabled=false;
            foreach(var comfort in UnityEngine.Object.FindObjectsByType<VisualComfortSettings>(FindObjectsSortMode.None))UnityEngine.Object.DestroyImmediate(comfort);
            foreach(var volume in UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))volume.enabled=false;
            var root=new GameObject("Week4_Ege_Presentation");
            var presentation=root.AddComponent<PhasePresentation>();
            var v=root.AddComponent<Volume>();v.isGlobal=true;v.priority=100;v.weight=1;
            presentation.targetVolume=v;presentation.initialStage=VisualStage.Normal;
            presentation.profiles=new VolumeProfile[6];
            for(int i=0;i<6;i++)presentation.profiles[i]=Profile((VisualStage)i);
            var player=UnityEngine.Object.FindFirstObjectByType<BlockoutFirstPerson>();
            var playerSettings=new SerializedObject(player);playerSettings.FindProperty("maxLookDownAngle").floatValue=75;playerSettings.ApplyModifiedPropertiesWithoutUndo();
            var camera=player.GetComponentInChildren<Camera>();
            ConfigureFirstPersonBody(player,camera);
            camera.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            camera.GetUniversalAdditionalCameraData().volumeLayerMask|=1;
            // Mouse-look drives ViewPivot, noise drives its child, camera remains at zero local pose.
            var parent=camera.transform.parent;
            var view=new GameObject("Week4_ViewPivot").transform;view.SetParent(parent,false);
            view.SetPositionAndRotation(camera.transform.position,camera.transform.rotation);
            var noise=new GameObject("Week4_NoisePivot").transform;noise.SetParent(view,false);
            camera.transform.SetParent(noise,true);camera.transform.localPosition=Vector3.zero;camera.transform.localRotation=Quaternion.identity;
            player.SetView(view);noise.gameObject.AddComponent<CameraNoiseLayer>().presentation=presentation;
            var targets=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include,FindObjectsSortMode.None);
            var mirrorTarget=targets.First(t=>t.stableId=="home.mirror");mirrorTarget.available=true;
            var original=mirrorTarget.GetComponentInChildren<Renderer>();
            var bounds=original.bounds;
            var surface=GameObject.CreatePrimitive(PrimitiveType.Quad);surface.name="Mirror_Surface_RenderTexture";
            surface.transform.SetParent(root.transform,false);
            surface.transform.position=new Vector3(bounds.min.x-.015f,bounds.center.y,bounds.center.z);
            // Quad's normal is -Z; shader is double sided. Transform.forward denotes reflective plane front.
            surface.transform.rotation=Quaternion.LookRotation(Vector3.left,Vector3.up);
            surface.transform.localScale=new Vector3(Mathf.Max(.5f,bounds.size.z),Mathf.Max(1,bounds.size.y),1);
            UnityEngine.Object.DestroyImmediate(surface.GetComponent<Collider>());surface.layer=2;
            var mirrorMaterial=new Material(Shader.Find("Undertow/Week4/MirrorDistortion"));AssetDatabase.CreateAsset(mirrorMaterial,Art+"Mirror.mat");
            surface.GetComponent<Renderer>().sharedMaterial=mirrorMaterial;
            var mirror=surface.AddComponent<PlanarMirror>();mirror.viewer=camera;mirror.surface=surface.GetComponent<Renderer>();mirror.presentation=presentation;
            var dustMaterial=new Material(Shader.Find("Undertow/Week4/DustFootprint"));AssetDatabase.CreateAsset(dustMaterial,Art+"DustFootprint.mat");
            var item=targets.First(t=>t.stableId=="home.jewelry");item.available=true;
            var itemRenderer=item.GetComponentInChildren<Renderer>();var itemBounds=itemRenderer.bounds;
            var trace=GameObject.CreatePrimitive(PrimitiveType.Quad);trace.name="DustTrace_home.jewelry";trace.transform.SetParent(root.transform,false);
            trace.transform.position=new Vector3(itemBounds.center.x,itemBounds.min.y+.002f,itemBounds.center.z);
            trace.transform.rotation=Quaternion.Euler(90,0,0);trace.transform.localScale=new Vector3(Mathf.Max(.25f,itemBounds.size.x*1.45f),Mathf.Max(.18f,itemBounds.size.z*1.45f),1);
            UnityEngine.Object.DestroyImmediate(trace.GetComponent<Collider>());trace.GetComponent<Renderer>().sharedMaterial=dustMaterial;
            var dust=root.AddComponent<PickupDustTrace>();dust.item=item;dust.trace=trace;dust.Refresh();
            var propMaterial=new Material(Shader.Find("Universal Render Pipeline/Lit"));propMaterial.color=new Color(.62f,.56f,.42f);AssetDatabase.CreateAsset(propMaterial,Art+"SearchPaper.mat");
            var spills=new System.Collections.Generic.List<SearchPhysicsSpill>();
            foreach(var drawer in targets.Where(t=>t.stableId.StartsWith("home.drawer.")))
            {
                drawer.available=true;
                var holder=new GameObject("Spill_"+drawer.stableId);holder.transform.SetParent(root.transform,false);
                var spill=holder.AddComponent<SearchPhysicsSpill>();spill.drawer=drawer;spill.presentation=presentation;
                spill.props=new Rigidbody[3];
                for(int i=0;i<3;i++)
                {
                    var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=i==0?"Photo_VisualReplaceable":i==1?"Certificate_VisualReplaceable":"FoldedPaper_VisualReplaceable";
                    go.transform.SetParent(holder.transform,false);go.transform.position=drawer.transform.position+new Vector3((i-1)*.2f,.02f,-.6f);
                    go.transform.localScale=new Vector3(.17f,.015f,.12f);go.GetComponent<Renderer>().sharedMaterial=propMaterial;
                    var body=go.AddComponent<Rigidbody>();body.mass=.04f;body.isKinematic=true;body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;body.interpolation=RigidbodyInterpolation.Interpolate;
                    var interaction=go.AddComponent<InteractionTarget>();interaction.stableId="week4.spill."+drawer.stableId+"."+i;interaction.kind=InteractionKind.Action;interaction.displayName=i==0?"Fotoğrafı kenara it":i==1?"Belgeyi kenara it":"Kâğıdı kenara it";interaction.description="Eşya kenara itildi.";
                    go.AddComponent<PushableSearchProp>().viewer=camera;
                    spill.props[i]=body;go.SetActive(false);
                }
                spills.Add(spill);
            }
            var preview=root.AddComponent<Week4Sandbox>();preview.presentation=presentation;preview.spills=spills.ToArray();
            var canvas=new GameObject("Week4_Blackout",typeof(RectTransform),typeof(Canvas),typeof(CanvasGroup));canvas.transform.SetParent(root.transform,false);
            canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=90;
            preview.fade=canvas.GetComponent<CanvasGroup>();preview.fade.alpha=0;preview.fade.blocksRaycasts=false;
            var black=new GameObject("Black",typeof(RectTransform),typeof(Image));black.transform.SetParent(canvas.transform,false);
            var rect=black.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            black.GetComponent<Image>().color=Color.black;black.GetComponent<Image>().raycastTarget=false;
            var menu=UnityEngine.Object.FindFirstObjectByType<MenuController>();
            if(menu==null)
            {
                var ui=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(BuildMenuUI.PrefabPath));menu=ui.GetComponent<MenuController>();menu.gameplay=true;
            }
            menu.gameScene=ScenePath;menu.Show(MenuController.Page.Hidden);PrefabUtility.RecordPrefabInstancePropertyModifications(menu);
            var settings=UnityEngine.Object.Instantiate(menu.pausePanel.transform.Find("Resume").gameObject,menu.pausePanel.transform);
            settings.name="Week4Settings";settings.GetComponent<RectTransform>().anchoredPosition+=new Vector2(0,-160);
            settings.GetComponentInChildren<Text>().text="Görüntü Ayarları";
            var button=settings.GetComponent<Button>();while(button.onClick.GetPersistentEventCount()>0)UnityEventTools.RemovePersistentListener(button.onClick,0);
            UnityEventTools.AddPersistentListener(button.onClick,menu.OpenDisplay);
            // Spawn facing the mirror, with all effects initially normal.
            player.transform.position=surface.transform.position+Vector3.left*1.8f;player.transform.position=new Vector3(player.transform.position.x,.1f,player.transform.position.z);
            player.transform.rotation=Quaternion.Euler(0,90,0);
            EditorSceneManager.SaveScene(scene,ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("WEEK4_BUILD_PASS: "+ScenePath+" targets="+targets.Length+" drawers="+spills.Count);
        }
        static VolumeProfile Profile(VisualStage stage)
        {
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,Art+stage+".asset");
            T Add<T>() where T:VolumeComponent {var c=profile.Add<T>(true);AssetDatabase.AddObjectToAsset(c,profile);return c;}
            int i=(int)stage;var color=Add<ColorAdjustments>();color.postExposure.value=new[]{0f,.15f,-.1f,-.18f,-.25f,1f}[i];
            color.saturation.value=new[]{-5f,22f,-25f,-43f,-65f,-35f}[i];color.contrast.value=new[]{4f,3f,8f,10f,12f,-8f}[i];
            color.colorFilter.value=stage==VisualStage.FirstUse?new Color(1,.83f,.94f):Color.white;
            var bloom=Add<Bloom>();bloom.intensity.value=new[]{.12f,.5f,.12f,.1f,.08f,.8f}[i];bloom.threshold.value=1f;
            Add<FilmGrain>().intensity.value=new[]{.06f,.08f,.16f,.24f,.28f,0f}[i];
            var vig=Add<Vignette>();vig.intensity.value=new[]{.12f,.15f,.22f,.28f,.36f,.06f}[i];vig.smoothness.value=.5f;
            Add<ChromaticAberration>().intensity.value=new[]{0f,.025f,.035f,.08f,.045f,0f}[i];
            Add<LensDistortion>().intensity.value=stage==VisualStage.Search?-.055f:0;
            var depth=Add<DepthOfField>();depth.active=stage==VisualStage.Search;depth.mode.value=DepthOfFieldMode.Gaussian;depth.gaussianStart.value=4;depth.gaussianEnd.value=14;depth.gaussianMaxRadius.value=.5f;
            EditorUtility.SetDirty(profile);return profile;
        }
        public static void AddPropInteractions()
        {
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var camera=Camera.main;
            var playerSettings=new SerializedObject(UnityEngine.Object.FindFirstObjectByType<BlockoutFirstPerson>());playerSettings.FindProperty("maxLookDownAngle").floatValue=75;playerSettings.ApplyModifiedPropertiesWithoutUndo();
            ConfigureFirstPersonBody(UnityEngine.Object.FindFirstObjectByType<BlockoutFirstPerson>(),camera);
            foreach(var spill in UnityEngine.Object.FindObjectsByType<SearchPhysicsSpill>(FindObjectsSortMode.None))
                for(int i=0;i<spill.props.Length;i++)
                {
                    var go=spill.props[i].gameObject;
                    if(go.GetComponent<PushableSearchProp>()!=null)continue;
                    var target=go.AddComponent<InteractionTarget>();target.stableId="week4.spill."+spill.drawer.stableId+"."+i;target.kind=InteractionKind.Action;
                    target.displayName=i==0?"Fotoğrafı kenara it":i==1?"Belgeyi kenara it":"Kâğıdı kenara it";target.description="Eşya kenara itildi.";
                    go.AddComponent<PushableSearchProp>().viewer=camera;
                }
            EditorSceneManager.SaveScene(scene);Debug.Log("WEEK4_PROP_INTERACTIONS_PASS");
        }
        static void ConfigureFirstPersonBody(BlockoutFirstPerson player,Camera camera)
        {
            // Only in this sandbox: body remains visible in the mirror but never clips into the player's eye.
            foreach(var renderer in player.GetComponentsInChildren<Renderer>(true))renderer.gameObject.layer=31;
            camera.cullingMask &= ~(1<<31);
        }
    }
}
