using System;
using System.Linq;
using Undertow.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class Phase01DealerLighting
    {
        private const string ScenePath = "Assets/_Undertow/Scenes/Game/Phases/Phase01_FirstUse.unity";
        private const string RootName = "Phase01_DealerLightGuidance";

        [MenuItem("Undertow/Lighting/Add Phase01 dealer guidance lights")]
        public static void Add()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (!string.Equals(scene.path, ScenePath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Open Phase01_FirstUse before adding its dealer guidance lights.");
            if (GameObject.Find(RootName) != null)
                throw new InvalidOperationException("Phase01 dealer guidance lights already exist.");

            var player = GameObject.Find("Player_Blockout_FirstPerson");
            var dealers = UnityEngine.Object.FindObjectsByType<InteractionTarget>(
                    FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(target => target.gameObject.scene == scene && target.stableId == "street.dealer")
                .ToArray();
            if (player == null || dealers.Length != 1)
                throw new InvalidOperationException("Phase01 must have one player and one street.dealer target.");

            var start = player.transform.position;
            var dealer = dealers[0].transform.position;
            var root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Add Phase01 dealer guidance lights");

            // A warmer, brighter chain leads from the opening street to the dealer's actual position.
            Point("01_StreetEntry", new Vector3(start.x + 3f, 3.3f, 6f),
                new Color(1f, .67f, .34f), 1.7f, 8f, root.transform);
            Point("02_MainStreet", new Vector3((start.x + dealer.x) * .5f, 3.3f, 4.5f),
                new Color(1f, .58f, .25f), 2.1f, 9f, root.transform);
            Point("03_TurnToDealer", new Vector3(dealer.x - 2.5f, 3.3f, 3.8f),
                new Color(1f, .48f, .18f), 2.6f, 9f, root.transform);

            var focus = new GameObject("04_DealerFocus");
            focus.transform.SetParent(root.transform, false);
            focus.transform.position = dealer + new Vector3(-1.2f, 4.5f, 2.3f);
            focus.transform.rotation = Quaternion.LookRotation(
                dealer + Vector3.up * 1.1f - focus.transform.position);
            var spot = focus.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(1f, .43f, .17f);
            spot.intensity = 7f;
            spot.range = 10f;
            spot.spotAngle = 68f;
            spot.innerSpotAngle = 43f;
            spot.shadows = LightShadows.None;

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Unity could not save Phase01 dealer guidance lights.");
            Debug.Log("UNDERTOW_PHASE01_DEALER_LIGHTS_CREATED dealer=" + dealer + " start=" + start);
        }

        private static void Point(string name, Vector3 position, Color color,
            float intensity, float range, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }
    }
}
