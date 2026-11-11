using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class InstallYasirDressing
    {
        private const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity";
        private const string ModelRoot = "Assets/_Undertow/Models/";
        private const string MaterialRoot = "Assets/_Undertow/Art/Incoming/YasirGiydirme";

        // The first name is an existing scene root. Its collider and scripts are never replaced.
        private static readonly (string root, string model)[] Matches =
        {
            ("Bed", "oda/yatak/yatak.fbx"),
            ("Bedroom_Rug", "oda/halı/halı.fbx"),
            ("Mirror_PLACEHOLDER_NotReflection", "oda/ayna çerçevesi/aynacercevesi.fbx"),
            ("Sofa", "Salon/3D/Meshy_AI_Rustic_Plaid_Sofa_1028143233_texture_fbx/Meshy_AI_Rustic_Plaid_Sofa_1028143233_texture.fbx"),
            ("TV", "Salon/3D/Meshy_AI_CRT_Television_1028143829_texture_fbx/Meshy_AI_CRT_Television_1028143829_texture.fbx"),
            ("TV_Stand", "Salon/3D/Meshy_AI_Rustic_Media_Console_1028144246_texture_fbx/Meshy_AI_Rustic_Media_Console_1028144246_texture.fbx"),
            ("LivingRoom_Practical_Fixture", "Salon/3D/Meshy_AI_Vintage_Industrial_Pe_1028143851_texture_fbx/Meshy_AI_Vintage_Industrial_Pe_1028143851_texture.fbx"),
            ("HospitalBed", "Hastane/3D/Meshy_AI_Hospital_Bed_1029132153_texture_fbx/Meshy_AI_Hospital_Bed_1029132153_texture.fbx"),
            ("Hospital_Monitor", "Hastane/3D/Meshy_AI_Vintage_Vital_Signs_M_1028143012_texture_fbx/Meshy_AI_Vintage_Vital_Signs_M_1028143012_texture.fbx"),
            ("Hospital_Chair", "Hastane/3D/Meshy_AI_Navy_Cushioned_Armcha_1029132449_texture_fbx/Meshy_AI_Navy_Cushioned_Armcha_1029132449_texture.fbx"),
            ("Hospital_IVPole", "Hastane/3D/Meshy_AI_IV_Drip_Stand_1029132211_texture_fbx/Meshy_AI_IV_Drip_Stand_1029132211_texture.fbx"),
            ("Hospital_Trolley", "Hastane/3D/Meshy_AI_Bedside_Cabinet_1029132313_texture_fbx/Meshy_AI_Bedside_Cabinet_1029132313_texture.fbx"),
            ("Hospital_Report", "Hastane/3D/Meshy_AI_Clipboard_Desk_1029132232_texture_fbx/Meshy_AI_Clipboard_Desk_1029132232_texture.fbx"),
            ("Park_Bin", "park/çöplük/Meshy_AI_Rusty_Green_Trash_Bin_20261101_texture.fbx"),
            ("Park_TreeTrunk", "park/lowpoly ağaç/agaç.fbx"),
            ("Bench_A", "park/bank/Meshy_AI_Bağcılar_Belediye_Bench_20261101_texture.fbx"),
            ("Bench_B", "park/bank/Meshy_AI_Bağcılar_Belediye_Bench_20261101_texture.fbx"),
            ("Dealer_Dumpster", "sokak/çöp kutusu/çöpkutusu.fbx"),
            ("Dealer_PalletStack", "sokak/Meshy_AI_Wooden_Pallet_1029150804_texture_fbx/Meshy_AI_Wooden_Pallet_1029150804_texture.fbx"),
            ("ParkedCar_Body", "sokak/eski araba/eskiaraba.fbx"),
            ("UtilityPole", "sokak/elektrik direği/elektrikdiregi.fbx"),
            ("StreetLamp_Pole", "sokak/sokak lambası/sokaklambası.fbx"),
            ("StreetLamp_Pole_2", "sokak/sokak lambası/sokaklambası.fbx"),
            ("StreetLamp_Pole_3", "sokak/sokak lambası/sokaklambası.fbx"),
            ("StreetSign_Plate", "sokak/tabela/tabela.fbx")
        };

        [MenuItem("Undertow/Models/Dress Yasir scene")]
        public static void Install()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) throw new Exception("Open Yasir Giydiirme first.");
            if (EditorApplication.isPlaying) throw new Exception("Stop Play Mode first.");
            Directory.CreateDirectory("Artifacts/YasirDressingBackup");
            EditorSceneManager.SaveScene(scene, "Artifacts/YasirDressingBackup/Before-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".unity", true);
            Directory.CreateDirectory(MaterialRoot);
            var objects = scene.GetRootGameObjects().SelectMany(All).ToArray();
            int installed = 0;
            foreach (var pair in Matches)
            {
                var targets = objects.Where(o => o.name == pair.root && o.transform.Find("Visual_Model") == null).ToArray();
                if (targets.Length == 0) { Debug.LogWarning("YASIR_DRESSING_NO_TARGET: " + pair.root); continue; }
                string path = ModelRoot + pair.model;
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (asset == null) throw new Exception("Model missing or not imported: " + path);
                var material = GetMaterial(path);
                foreach (var target in targets)
                {
                    var visual = target.transform.Find("Visual");
                    if (visual == null) { Debug.LogWarning("YASIR_DRESSING_NO_VISUAL: " + target.name); continue; }
                    var targetBounds = BoundsOf(visual.gameObject);
                    string[] extras = target.name switch {
                        "Sofa" => new[]{"Sofa_Backrest","Sofa_Arm_North","Sofa_Arm_South"},
                        "Bed" => new[]{"Bed_Pillow","Bed_Blanket"},
                        "ParkedCar_Body" => new[]{"ParkedCar_Cabin"},
                        "Hospital_Chair" => new[]{"Hospital_ChairBack"},
                        "Hospital_IVPole" => new[]{"Hospital_IVBag"},
                        "Bench_A" => new[]{"Park_BenchBack"},
                        "Bench_B" => new[]{"Park_BenchBack_2"},
                        "Park_TreeTrunk" => new[]{"Park_TreeCanopy"},
                        "StreetLamp_Pole" => new[]{"StreetLamp_Head"},
                        "StreetLamp_Pole_2" => new[]{"StreetLamp_Head_2"},
                        "StreetLamp_Pole_3" => new[]{"StreetLamp_Head_3"},
                        _ => Array.Empty<string>()
                    };
                    var extraVisuals = objects.Where(o=>extras.Contains(o.name)).Select(o=>o.transform.Find("Visual")).Where(t=>t!=null).ToArray();
                    foreach(var extra in extraVisuals) targetBounds.Encapsulate(BoundsOf(extra.gameObject));
                    var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, target.transform);
                    model.name = "Visual_Model";
                    foreach (var collider in model.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
                    foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                        renderer.sharedMaterials = Enumerable.Repeat(material, renderer.sharedMaterials.Length).ToArray();
                    var modelBounds = BoundsOf(model);
                    float scale = target.name.Contains("Pole") || target.name.Contains("TreeTrunk") ? targetBounds.size.y / modelBounds.size.y : FitScale(targetBounds.size, modelBounds.size);
                    model.transform.localScale *= scale;
                    modelBounds = BoundsOf(model);
                    model.transform.position += targetBounds.center - modelBounds.center;
                    visual.gameObject.SetActive(false);
                    foreach(var extra in extraVisuals) extra.gameObject.SetActive(false);
                    installed++;
                }
            }
            if (installed == 0) throw new Exception("No visuals installed.");
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("YASIR_DRESSING_PASS installed=" + installed);
        }

        [MenuItem("Undertow/Models/Fit Yasir models")]
        public static void FitModels() {
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.path!=ScenePath || EditorApplication.isPlaying) throw new Exception("Open target scene in Edit Mode.");
            var objects=scene.GetRootGameObjects().SelectMany(All).ToArray();
            var tv=objects.FirstOrDefault(o=>o.name=="TV");
            if(tv!=null && tv.transform.Find("Visual_Model")==null) {
                var entry=Matches.First(x=>x.root=="TV");
                var instance=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelRoot+entry.model),tv.transform);
                instance.name="Visual_Model";
                var mat=GetMaterial(ModelRoot+entry.model);
                foreach(var r in instance.GetComponentsInChildren<Renderer>()) r.sharedMaterials=Enumerable.Repeat(mat,r.sharedMaterials.Length).ToArray();
            }
            int count=0;
            foreach(var root in objects) {
                var model=root.transform.Find("Visual_Model"); if(model==null) continue;
                var old=root.transform.Find("Visual");
                if(root.name=="Hospital_Report" || root.name=="StreetSign_Plate") {model.gameObject.SetActive(false); if(old!=null)old.gameObject.SetActive(true); continue;}
                Bounds target;
                if(old!=null) target=BoundsOf(old.gameObject);
                else { var collider=root.GetComponent<Collider>(); if(collider==null)continue; target=collider.bounds; foreach(var r in root.GetComponentsInChildren<Renderer>(true)) if(!r.transform.IsChildOf(model))r.enabled=false; }
                var b=BoundsOf(model.gameObject);
                if(root.name=="Mirror_PLACEHOLDER_NotReflection") {
                    if(b.size.x>b.size.z) model.Rotate(0,90,0,Space.World);
                    b=BoundsOf(model.gameObject); model.localScale*=target.size.y/b.size.y;
                    b=BoundsOf(model.gameObject); model.position+=target.center-b.center;
                    if(old!=null) old.gameObject.SetActive(true);
                } else if(root.name=="Hospital_Monitor" || root.name=="TV") {
                    if(root.name=="TV" && b.size.x>b.size.z) {model.Rotate(0,-90,0,Space.World); b=BoundsOf(model.gameObject);} model.localScale*=target.size.y/b.size.y; b=BoundsOf(model.gameObject); model.position+=target.center-b.center;
                } else if(root.name=="LivingRoom_Practical_Fixture") {
                    model.localScale*=.24f/b.size.y; b=BoundsOf(model.gameObject); model.position+=new Vector3(target.center.x-b.center.x,target.max.y-b.max.y,target.center.z-b.center.z);
                } else if(root.name.Contains("Pole") || root.name.Contains("TreeTrunk")) {
                    model.position+=Vector3.up*(target.min.y-b.min.y);
                } else {
                    if((target.size.x>target.size.z)!=(b.size.x>b.size.z)) model.Rotate(0,90,0,Space.World);
                    b=BoundsOf(model.gameObject);
                    float factor=Mathf.Min(target.size.x/b.size.x,target.size.z/b.size.z);
                    model.localScale*=factor; b=BoundsOf(model.gameObject);
                    model.position+=new Vector3(target.center.x-b.center.x,target.min.y-b.min.y,target.center.z-b.center.z);
                }
                foreach(var col in model.GetComponentsInChildren<Collider>(true)) col.enabled=false;
                count++;
            }
            EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets(); ReportAfterReload();
            Debug.Log("YASIR_FIT_PASS active="+count);
        }
        [MenuItem("Undertow/Models/Report Yasir model bounds")]
        private static void ReportAfterReload() { EditorApplication.delayCall += () => {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.path != ScenePath) return;
            var lines = new List<string>();
            foreach(var root in scene.GetRootGameObjects().SelectMany(All)) {
                var model=root.transform.Find("Visual_Model"); var visual=root.transform.Find("Visual");
                if(model==null || visual==null) continue;
                lines.Add(root.name+" rootScale="+root.transform.lossyScale+" modelScale="+model.localScale+" target="+BoundsOf(visual.gameObject)+" model="+BoundsOf(model.gameObject));
            }
            Directory.CreateDirectory("Artifacts"); File.WriteAllLines("Artifacts/YasirBounds.txt",lines);
        }; }
        private static IEnumerable<GameObject> All(GameObject root)
        {
            yield return root;
            foreach (Transform child in root.transform)
                foreach (var item in All(child.gameObject)) yield return item;
        }

        private static Bounds BoundsOf(GameObject obj)
        {
            var renderers = obj.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) throw new Exception("No renderer: " + obj.name);
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        private static float FitScale(Vector3 target, Vector3 source)
        {
            var ratios = new List<float>();
            if (target.x > .03f && source.x > .0001f) ratios.Add(target.x / source.x);
            if (target.y > .03f && source.y > .0001f) ratios.Add(target.y / source.y);
            if (target.z > .03f && source.z > .0001f) ratios.Add(target.z / source.z);
            if (ratios.Count == 0) throw new Exception("Cannot fit zero-size model.");
            return Mathf.Min(ratios.Min(), 100f);
        }

        private static Material GetMaterial(string modelPath)
        {
            string folder = Path.GetDirectoryName(modelPath).Replace('\\', '/');
            string name = Path.GetFileNameWithoutExtension(modelPath);
            string materialPath = MaterialRoot + "/MAT_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material != null) return material;
            var textures = Directory.GetFiles(folder, "*.png", SearchOption.TopDirectoryOnly)
                .Select(p => p.Replace('\\', '/')).ToArray();
            string basePath = textures.FirstOrDefault(p => p.EndsWith("_texture.png", StringComparison.OrdinalIgnoreCase))
                ?? textures.FirstOrDefault(p => !p.EndsWith("_normal.png", StringComparison.OrdinalIgnoreCase)
                    && !p.EndsWith("_roughness.png", StringComparison.OrdinalIgnoreCase)
                    && !p.EndsWith("_metallic.png", StringComparison.OrdinalIgnoreCase));
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = "MAT_" + name;
            if (basePath != null) material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(basePath));
            AssetDatabase.CreateAsset(material, materialPath);
            return material;
        }
    }
}
