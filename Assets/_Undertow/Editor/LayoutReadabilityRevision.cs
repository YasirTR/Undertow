using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    // Scene-view annotations only: never creates runtime components or quest logic.
    [InitializeOnLoad]
    public static class LayoutReadabilityRevision
    {
        static LayoutReadabilityRevision() { SceneView.duringSceneGui += DrawPoints; }

        private static void DrawPoints(SceneView view)
        {
            if (!view.drawGizmos || EditorSceneManager.GetActiveScene().path != BuildGddBlockout.ScenePath) return;
            var home = GameObject.Find("Undertow_GDD_Blockout/03_Home");
            if (home == null) return;
            Handles.color = Color.cyan;
            foreach (var label in UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
                if (!label.GetComponent<Renderer>().enabled)
                    Handles.Label(label.transform.position, label.text);
            foreach (Transform t in home.transform)
            {
                if (!(t.name.Contains("_Pose") || t.name.Contains("_ObservePoint") || t.name.EndsWith("_View"))) continue;
                Handles.DrawWireDisc(t.position, Vector3.up, .3f);
                Handles.ArrowHandleCap(0, t.position + Vector3.up * .1f, t.rotation, .65f, EventType.Repaint);
                Handles.Label(t.position + Vector3.up * .25f, t.name);
            }
            Handles.Label(new Vector3(-23,2.2f,-8), "Giris: 1 x 2.1 m");
            Handles.Label(new Vector3(-21,2.2f,-10.5f), "Oda kapisi: 1 x 2.1 m");
        }

        [MenuItem("Undertow/Blockout/Improve layout readability (once)")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(BuildGddBlockout.ScenePath);
            var home = GameObject.Find("Undertow_GDD_Blockout/03_Home").transform;
            if (home.Find("LayoutReadability_v3") != null) throw new InvalidOperationException("Already applied.");
            if (home.Find("LayoutScale_v2") == null) throw new InvalidOperationException("Apply compact layout first.");
            Directory.CreateDirectory("Artifacts/LayoutBackups");
            File.Copy(BuildGddBlockout.ScenePath, "Artifacts/LayoutBackups/BeforeReadability-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + ".unity");
            var furniture = home.Find("BreakfastTable").GetComponent<Renderer>().sharedMaterial;
            var wall = home.Find("LivingRoomFloor").GetComponent<Renderer>().sharedMaterial;
            var marker = home.Find("JewelryLocation").GetComponent<Renderer>().sharedMaterial;
            var detail = new GameObject("LayoutReadability_v3").transform;
            detail.SetParent(home, false);
            void Box(string name, Vector3 pos, Vector3 size, Material mat)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                go.transform.SetParent(detail, false);
                go.transform.position = pos;
                go.transform.localScale = size;
                go.GetComponent<Renderer>().sharedMaterial = mat;
            }
            // Ceilings have a 2.7 m clear underside. Hide this group in Scene view to edit from above.
            Box("Ceiling_LivingRoom", new(-23.5f,2.8f,-11), new(5,.2f,6), wall);
            Box("Ceiling_Bedroom", new(-19.25f,2.8f,-10.25f), new(3.5f,.2f,4.5f), wall);
            Box("Sofa_Backrest", new(-25.8f,.85f,-10.9f), new(.15f,.8f,2.1f), furniture);
            Box("MotherChair_Backrest", new(-24.85f,.7f,-12.7f), new(.08f,.6f,.45f), furniture);
            Box("PlayerChair_Backrest", new(-22.15f,.7f,-12.7f), new(.08f,.6f,.45f), furniture);
            Box("Jewelry_Item_Placeholder", new(-25.3f,.87f,-8.65f), new(.24f,.14f,.18f), marker);
            // Frame trim stays outside the existing 1 m clear opening.
            foreach (float x in new[] { -23.55f,-22.45f })
                Box("Entrance_Frame_" + x, new(x,1.05f,-8), new(.08f,2.1f,.26f), furniture);
            foreach (float z in new[] { -11.05f,-9.95f })
                Box("RoomDoor_Frame_" + z, new(-21,1.05f,z), new(.26f,2.1f,.08f), furniture);
            Box("Entrance_Header", new(-23,2.15f,-8), new(1.2f,.08f,.26f), furniture);
            Box("RoomDoor_Header", new(-21,2.15f,-10.5f), new(.26f,.08f,1.2f), furniture);
            var standing = home.Find("Mother_Standing_LookAt_Pose");
            standing.position = new(-24.1f,0,-11.5f);
            standing.LookAt(new Vector3(-23,1.65f,-10.5f));
            Physics.SyncTransforms();
            LayoutScaleRevision.Validate();
            ValidateStandingSpot(standing.position);
            EditorSceneManager.SaveScene(scene);
            BuildGddBlockout.CapturePreview();
            Debug.Log("UNDERTOW_READABILITY_PASS: routes, floors, ceiling clearance and free standing NPC position; scene saved.");
        }

        private static void ValidateStandingSpot(Vector3 p)
        {
            if (Physics.CheckCapsule(p+Vector3.up*.4f,p+Vector3.up*1.5f,.3f))
                throw new InvalidOperationException("Mother standing spot overlaps furniture.");
            foreach (var p2 in new[] { new Vector3(-23,0,-10.5f), new Vector3(-19.8f,0,-10.5f) })
                if (!Physics.Raycast(p2+Vector3.up*1.8f,Vector3.up,out var hit,1.1f) ||
                    Mathf.Abs(hit.point.y-2.7f) > .01f)
                    throw new InvalidOperationException("Expected 2.7 m ceiling clearance.");
        }
    }
}
