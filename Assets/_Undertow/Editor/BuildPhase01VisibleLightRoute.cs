using System;
using System.Linq;
using Undertow.Interaction;
using Undertow.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class BuildPhase01VisibleLightRoute
    {
        private const string ScenePath="Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity";
        private const string RootName="Phase01_DealerVisibleRoute";
        private const string MaterialPath="Assets/_Undertow/Art/LightGuidance/DealerLightRoute.mat";

        [MenuItem("Undertow/Lighting/Build Phase01 visible light route %#j")]
        public static void Build()
        {
            var scene=EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath || EditorApplication.isPlaying)
                throw new InvalidOperationException("Open Phase01 in Edit Mode before building the route.");
            if (GameObject.Find(RootName) != null)
                throw new InvalidOperationException("Visible route already exists; edit its RoutePoints instead.");
            var dealer=UnityEngine.Object.FindObjectsByType<InteractionTarget>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Single(t=>t.gameObject.scene==scene && t.stableId=="street.dealer");
            var player=UnityEngine.Object.FindObjectsByType<PlayerInteractor>(FindObjectsSortMode.None)
                .Single(p=>p.gameObject.scene==scene);
            var shader=Shader.Find("Undertow/SoftLightRoute");
            if (shader == null || !shader.isSupported) throw new InvalidOperationException("Light route shader unavailable.");
            var material=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material=new Material(shader) { name="DealerLightRoute" };
                AssetDatabase.CreateAsset(material,MaterialPath);
            }
            var root=new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root,"Build visible dealer light route");
            var positions=new[] {
                player.transform.position,
                new Vector3(-18,0,8.5f), new Vector3(-18,0,3.2f),
                new Vector3(-8,0,3.2f), new Vector3(2,0,3.2f),
                new Vector3(8,0,3.2f), new Vector3(8,0,-3.8f),
                dealer.transform.position+Vector3.forward*1.2f
            };
            var points=new GameObject("RoutePoints"); points.transform.SetParent(root.transform,false);
            var route=root.AddComponent<VisibleLightRoute>();
            route.waypoints=new Transform[positions.Length]; route.material=material;
            for (int i=0;i<positions.Length;i++)
            {
                var point=new GameObject($"Point_{i:00}"); point.transform.SetParent(points.transform,false);
                var p=positions[i]; p.y=SurfaceY(p)+.075f;
                point.transform.position=p; route.waypoints[i]=point.transform;
            }
            route.Rebuild();
            // These restrained lights ground the emissive trail in the surrounding architecture.
            foreach (int i in new[]{1,2,3,4,5,6})
            {
                var lamp=new GameObject($"RouteBounce_{i:00}"); lamp.transform.SetParent(root.transform,false);
                lamp.transform.position=route.waypoints[i].position+Vector3.up*.85f;
                var light=lamp.AddComponent<Light>(); light.type=LightType.Point;
                light.color=new Color(1,.55f,.21f); light.intensity=1.2f;
                light.range=4.2f; light.shadows=LightShadows.None;
            }
            var focus=new GameObject("DealerDestinationLight"); focus.transform.SetParent(root.transform,false);
            focus.transform.position=dealer.transform.position+new Vector3(0,3.3f,1.1f);
            focus.transform.rotation=Quaternion.LookRotation(dealer.transform.position+Vector3.up*.8f-focus.transform.position);
            var spot=focus.AddComponent<Light>(); spot.type=LightType.Spot; spot.color=new Color(1,.63f,.3f);
            spot.intensity=5; spot.range=6; spot.spotAngle=52; spot.innerSpotAngle=30; spot.shadows=LightShadows.Soft;
            var old=scene.GetRootGameObjects().FirstOrDefault(go=>go.name=="Phase01_DealerLightGuidance");
            if (old != null) { Undo.RecordObject(old,"Disable scattered dealer lights"); old.SetActive(false); }
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save Phase01.");
            AssetDatabase.SaveAssets(); Selection.activeGameObject=root;
            SceneView.lastActiveSceneView?.LookAt(new Vector3(-5,0,3),Quaternion.Euler(55,0,0),24);
            Debug.Log("UNDERTOW_VISIBLE_DEALER_ROUTE_BUILT points="+route.waypoints.Length+" player="+player.transform.position+" dealer="+dealer.transform.position);
        }

        private static float SurfaceY(Vector3 point)
        {
            // Only upward-facing walkable surfaces close to the street level, never roofs/props.
            var hits=Physics.RaycastAll(new Vector3(point.x,1.0f,point.z),Vector3.down,2.0f,~0,QueryTriggerInteraction.Ignore);
            float y=-.2f;
            foreach (var hit in hits)
            {
                if (hit.normal.y < .8f || hit.point.y > .3f || hit.collider.GetComponentInParent<CharacterController>() != null) continue;
                y=Mathf.Max(y,hit.point.y);
            }
            return y;
        }
    }
}
