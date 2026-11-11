using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class InstallDealerModel
    {
        private const string Folder = "Assets/_Undertow/Models/torbacı/";
        private const string TexturePrefix = Folder + "Meshy_AI_Streetwise_Shadow_20261028_texture";
        [MenuItem("Undertow/Models/Install dealer in Ege interaction scene")]
        public static void Install()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(BuildInteractionBlockout.ScenePath);
            var root = GameObject.Find("Dealer_Placeholder").transform;
            if (root.Find("Visual_Model") != null) throw new Exception("Dealer model already installed.");
            Configure(TexturePrefix + ".png", true, false, false);
            Configure(TexturePrefix + "_normal.png", false, true, false);
            Configure(TexturePrefix + "_metallic.png", false, false, true);
            Configure(TexturePrefix + "_roughness.png", false, false, true);
            var metal = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePrefix + "_metallic.png");
            var rough = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePrefix + "_roughness.png");
            if (metal.width != rough.width || metal.height != rough.height) throw new Exception("Texture dimensions differ.");
            var m = metal.GetPixels32(); var r = rough.GetPixels32();
            for (int i=0;i<m.Length;i++) m[i] = new Color32(m[i].r,0,0,(byte)(255-r[i].r));
            var packed = new Texture2D(metal.width,metal.height,TextureFormat.RGBA32,false,true);
            packed.SetPixels32(m); packed.Apply();
            string packedPath = Folder + "TEX_Dealer_MetallicSmoothness.png";
            File.WriteAllBytes(packedPath, packed.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(packed);
            AssetDatabase.ImportAsset(packedPath);
            Configure(packedPath,false,false,false);
            Configure(TexturePrefix + "_metallic.png",false,false,false);
            Configure(TexturePrefix + "_roughness.png",false,false,false);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name = "MAT_Dealer";
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePrefix + ".png"));
            mat.SetColor("_BaseColor",Color.white);
            mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePrefix + "_normal.png"));
            mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath));
            mat.SetFloat("_Metallic",1f); mat.SetFloat("_Smoothness",1f);
            mat.EnableKeyword("_NORMALMAP"); mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(mat,Folder + "MAT_Dealer.mat");
            var wrapper = new GameObject("CHR_Dealer");
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"torbaci.fbx"));
            model.transform.SetParent(wrapper.transform,false);
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                renderer.sharedMaterials = Enumerable.Repeat(mat,renderer.sharedMaterials.Length).ToArray();
            var bounds = BoundsOf(model);
            model.transform.localScale *= 1.8f / bounds.size.y;
            bounds = BoundsOf(model);
            model.transform.position -= new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            var prefab = PrefabUtility.SaveAsPrefabAsset(wrapper,Folder+"CHR_Dealer.prefab");
            UnityEngine.Object.DestroyImmediate(wrapper);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab,root);
            instance.name = "Visual_Model";
            float floor = root.GetComponent<Collider>().bounds.min.y;
            instance.transform.position = new Vector3(root.position.x,floor,root.position.z);
            var oldVisual = root.Find("Visual");
            if (oldVisual != null) oldVisual.gameObject.SetActive(false);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Validate();
            RenderPreview();
        }
        private static void Configure(string path, bool srgb, bool normal, bool readable)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = srgb;
            importer.isReadable = readable;
            importer.maxTextureSize = 2048;
            importer.textureCompression = readable ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
        }
        private static Bounds BoundsOf(GameObject obj)
        {
            var renderers=obj.GetComponentsInChildren<Renderer>();
            if(renderers.Length==0) throw new Exception("No model renderers.");
            var bounds=renderers[0].bounds;
            foreach(var renderer in renderers) bounds.Encapsulate(renderer.bounds);
            return bounds;
        }
        public static void Validate()
        {
            var root=GameObject.Find("Dealer_Placeholder");
            var model=root.transform.Find("Visual_Model").gameObject;
            var b=BoundsOf(model);
            if(Mathf.Abs(b.size.y-1.8f)>.02f || Mathf.Abs(b.min.y-root.GetComponent<Collider>().bounds.min.y)>.02f) throw new Exception("Dealer scale or floor alignment incorrect.");
            foreach(var renderer in model.GetComponentsInChildren<Renderer>())
                foreach(var mat in renderer.sharedMaterials)
                    if(mat==null || mat.shader.name!="Universal Render Pipeline/Lit" || mat.GetTexture("_BaseMap")==null || mat.GetTexture("_BumpMap")==null || mat.GetTexture("_MetallicGlossMap")==null) throw new Exception("Dealer material incomplete.");
            var meshes=model.GetComponentsInChildren<MeshFilter>().Select(x=>x.sharedMesh).Concat(model.GetComponentsInChildren<SkinnedMeshRenderer>().Select(x=>x.sharedMesh)).Distinct().ToArray();
            long triangles=meshes.Sum(mesh=>Enumerable.Range(0,mesh.subMeshCount).Sum(i=>(long)mesh.GetIndexCount(i)/3));
            Debug.Log($"DEALER_VALID: height={b.size.y:F3}, feet={b.min.y:F3}, vertices={meshes.Sum(x=>x.vertexCount)}, triangles={triangles}, skinned={model.GetComponentsInChildren<SkinnedMeshRenderer>().Length}, clips={AssetDatabase.LoadAllAssetsAtPath(Folder+"torbaci.fbx").OfType<AnimationClip>().Count()}.");
            BuildInteractionBlockout.Validate();
        }
        public static void RenderPreview()
        {
            var root=GameObject.Find("Dealer_Placeholder");
            var center=BoundsOf(root.transform.Find("Visual_Model").gameObject).center;
            var cameraObject=new GameObject("PreviewCamera"); var camera=cameraObject.AddComponent<Camera>();
            camera.fieldOfView=40;
            var lightObject=new GameObject("PreviewFill"); var light=lightObject.AddComponent<Light>(); light.type=LightType.Directional; light.intensity=1.6f;
            light.transform.rotation=Quaternion.Euler(35,180,0);
            var rt=new RenderTexture(800,900,24); camera.targetTexture=rt;
            Directory.CreateDirectory("Artifacts/DealerPreview");
            foreach(int side in new[]{1,-1})
            {
                camera.transform.position=center+new Vector3(.4f,.1f,side*3.4f); camera.transform.LookAt(center);
                camera.Render(); RenderTexture.active=rt;
                var image=new Texture2D(800,900,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,800,900),0,0); image.Apply();
                File.WriteAllBytes("Artifacts/DealerPreview/Dealer-"+side+".png",image.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(image);
            }
            RenderTexture.active=null; camera.targetTexture=null; UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(cameraObject); UnityEngine.Object.DestroyImmediate(lightObject);
        }
    }
}
