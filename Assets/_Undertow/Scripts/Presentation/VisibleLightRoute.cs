using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Undertow.Presentation
{
    /// <summary>Local visual guidance: soft layered light following editable route points.</summary>
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class VisibleLightRoute : MonoBehaviour
    {
        public Transform[] waypoints;
        public Material material;
        [Min(.1f)] public float width = 1.1f;
        [Min(.05f)] public float height = .5f;
        public bool crispGroundLine;
        private Mesh generatedMesh;

        private void OnEnable() => Rebuild();
#if UNITY_EDITOR
        private void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += RebuildIfEnabled;
        }
        private void RebuildIfEnabled()
        {
            if (this != null && isActiveAndEnabled) Rebuild();
        }
#endif

        [ContextMenu("Rebuild light route")]
        public void Rebuild()
        {
            if (waypoints == null || waypoints.Length < 2) return;
            foreach (var point in waypoints) if (point == null) return;
            var path = new List<Vector3>();
            // Rounded quadratic corners stay inside the two adjoining street segments.
            path.Add(waypoints[0].position);
            for (int i = 1; i < waypoints.Length - 1; i++)
            {
                var corner = waypoints[i].position;
                float radius = Mathf.Min(.9f, Vector3.Distance(corner, waypoints[i-1].position) * .3f,
                    Vector3.Distance(corner, waypoints[i+1].position) * .3f);
                var a = Vector3.MoveTowards(corner, waypoints[i-1].position, radius);
                var b = Vector3.MoveTowards(corner, waypoints[i+1].position, radius);
                path.Add(a);
                for (int step = 1; step <= 8; step++)
                {
                    float t = step / 8f;
                    path.Add(Vector3.Lerp(Vector3.Lerp(a, corner, t), Vector3.Lerp(corner, b, t), t));
                }
            }
            path.Add(waypoints[waypoints.Length-1].position);
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            for (int layer = 0; layer < (crispGroundLine ? 1 : 24); layer++)
            {
                float h = layer / 23f;
                float halfWidth = width * .5f * Mathf.Sqrt(1f - h * .9f);
                float alpha = crispGroundLine ? 1f : layer == 0 ? .32f : .025f * (1f - h) * (1f - h);
                float distance = 0;
                int offset = vertices.Count;
                for (int i = 0; i < path.Count; i++)
                {
                    if (i > 0) distance += Vector3.Distance(path[i-1],path[i]);
                    var tangent = path[Mathf.Min(i+1,path.Count-1)] - path[Mathf.Max(0,i-1)];
                    var side = Vector3.Cross(Vector3.up, tangent).normalized * halfWidth;
                    var center = path[i] + Vector3.up * (h * height);
                    vertices.Add(transform.InverseTransformPoint(center-side));
                    vertices.Add(transform.InverseTransformPoint(center+side));
                    uv.Add(new Vector2(0,distance)); uv.Add(new Vector2(1,distance));
                    float fade = Mathf.SmoothStep(0,1,i / 3f) * Mathf.SmoothStep(0,1,(path.Count-1-i) / 3f);
                    colors.Add(new Color(1,1,1,alpha*fade)); colors.Add(new Color(1,1,1,alpha*fade));
                    if (i == 0) continue;
                    int k = offset + i*2;
                    triangles.Add(k-2); triangles.Add(k); triangles.Add(k-1);
                    triangles.Add(k-1); triangles.Add(k); triangles.Add(k+1);
                }
            }
            ReleaseMesh();
            generatedMesh = new Mesh { name="Generated light ribbon", hideFlags=HideFlags.DontSave };
            generatedMesh.SetVertices(vertices); generatedMesh.SetUVs(0,uv);
            generatedMesh.SetColors(colors); generatedMesh.SetTriangles(triangles,0);
            generatedMesh.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = generatedMesh;
            var renderer = GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
        private void OnDestroy() => ReleaseMesh();
        private void ReleaseMesh()
        {
            if (generatedMesh == null) return;
            if (Application.isPlaying) Destroy(generatedMesh); else DestroyImmediate(generatedMesh);
            generatedMesh = null;
        }
    }
}

