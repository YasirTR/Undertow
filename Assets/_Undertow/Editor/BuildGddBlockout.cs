using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Undertow.Player;

namespace Undertow.EditorTools
{
    public static class BuildGddBlockout
    {
        public const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Ege/GddBlockout.unity";
        private const string ArtPath = "Assets/_Undertow/Art/Blockout";
        private static Transform root;
        private static Material concrete, street, grass, home, bedroom, hospital, orange, furniture;

        // Explicit action only: never runs on import, never overwrites an existing scene.
        [MenuItem("Undertow/Blockout/Create GDD blockout (new scene only)")]
        public static void Create()
        {
            if (File.Exists(ScenePath))
                throw new InvalidOperationException("Blockout already exists. Edit it in Unity; generator will not overwrite it.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Directory.CreateDirectory(ArtPath);
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            root = new GameObject("Undertow_GDD_Blockout").transform;
            concrete = Material("Concrete", new Color(.47f, .49f, .5f));
            street = Material("Street", new Color(.23f, .26f, .29f));
            grass = Material("Park", new Color(.36f, .52f, .32f));
            home = Material("LivingRoom", new Color(.48f, .67f, .77f));
            bedroom = Material("Bedroom", new Color(.58f, .75f, .83f));
            hospital = Material("Hospital", new Color(.87f, .82f, .61f));
            orange = Material("Marker", new Color(.96f, .57f, .19f));
            furniture = Material("Furniture", new Color(.54f, .45f, .34f));

            var outdoors = Group("01_Exterior");
            Box("Site", new Vector3(0, -.35f, 0), new Vector3(62, .4f, 52), Material("Site", new Color(.67f, .69f, .69f)), outdoors);
            // North is +Z. GDD: park NW, building N, hospital NE, home SW, dealer in south alley.
            Box("Street_EastWest", new Vector3(2, -.1f, 3), new Vector3(52, .2f, 6), street, outdoors);
            Box("Street_HomeApproach", new Vector3(-21, -.1f, -2.5f), new Vector3(5, .2f, 11), street, outdoors);
            Box("Street_DealerAlley", new Vector3(8, -.1f, -10), new Vector3(4, .2f, 20), street, outdoors);
            Box("Building_North", new Vector3(0, 3, 14), new Vector3(10, 6, 12), concrete, outdoors);
            Box("Building_SouthMiddle", new Vector3(0, 3, -10), new Vector3(10, 6, 12), concrete, outdoors);
            Box("Building_SouthEast", new Vector3(18, 3, -10), new Vector3(12, 6, 12), concrete, outdoors);
            Label("BINA", new Vector3(0, 6.02f, 14), outdoors, 90);
            Label("BINA", new Vector3(0, 6.02f, -10), outdoors, 90);
            Label("BINA", new Vector3(18, 6.02f, -10), outdoors, 90);
            Label("SOKAK", new Vector3(-3, .03f, 3), outdoors, 90);
            Marker("Dealer_Placeholder", new Vector3(8, 0, -13), outdoors);
            Label("SATICI / YER TUTUCU", new Vector3(8, 2.4f, -13), outdoors);

            var park = Group("02_Park_Provisional_NoGameplayDecision");
            Box("ParkFloor", new Vector3(-18, -.05f, 14), new Vector3(13, .1f, 12), grass, park);
            Label("PARK / KAPSAM KARARI BEKLIYOR", new Vector3(-18, .04f, 14), park, 90, .13f);
            Box("Bench_A", new Vector3(-22, .45f, 10), new Vector3(2, .9f, .7f), furniture, park);
            Box("Bench_B", new Vector3(-14, .45f, 10), new Vector3(2, .9f, .7f), furniture, park);
            // No friend count assumed: a zone marker, not individual NPCs.
            Box("Friends_Zone_Placeholder", new Vector3(-18, .04f, 11), new Vector3(2, .08f, 2), orange, park);

            var house = Group("03_Home");
            // One shell: salon west, bedroom east; front entrance enters salon.
            Box("LivingRoomFloor", new Vector3(-22, -.1f, -13), new Vector3(8, .2f, 10), home, house);
            Box("BedroomFloor", new Vector3(-15, -.1f, -13), new Vector3(6, .2f, 10), bedroom, house);
            Box("Wall_West", new Vector3(-26, 1.5f, -13), new Vector3(.2f, 3, 10), home, house);
            Box("Wall_East", new Vector3(-12, 1.5f, -13), new Vector3(.2f, 3, 10), bedroom, house);
            Box("Wall_South", new Vector3(-19, 1.5f, -18), new Vector3(14, 3, .2f), home, house);
            // North entrance is a 1.6 m gap; display drawing rotated to face the street.
            DoorWallX("Entrance", -26, -12, -21, -8, house, home);
            DoorWallZ("RoomDoor", -18, -8, -13, -18, house, bedroom);
            Box("Sofa", new Vector3(-24.6f, .45f, -12), new Vector3(1.2f, .9f, 2.4f), furniture, house);
            Box("TV", new Vector3(-19, 1.1f, -16.8f), new Vector3(1.8f, 1.2f, .3f), concrete, house);
            Box("BreakfastTable", new Vector3(-23, .4f, -16), new Vector3(2, .8f, 1.2f), furniture, house);
            Box("JewelryLocation", new Vector3(-24.8f, .4f, -9.5f), new Vector3(.8f, .8f, .7f), orange, house);
            Box("Bed", new Vector3(-14, .3f, -16), new Vector3(1.4f, .6f, 2.2f), furniture, house);
            Box("Search_Drawers", new Vector3(-13, .5f, -9.4f), new Vector3(1.5f, 1, .7f), furniture, house);
            Box("Mirror_PLACEHOLDER_NotReflection", new Vector3(-12.15f, 1.5f, -12), new Vector3(.08f, 1.6f, .8f), concrete, house);
            Label("SALON", new Vector3(-23, .04f, -13.5f), house, 90);
            Label("KARAKTER ODASI", new Vector3(-15, .04f, -13), house, 90, .17f);

            var ward = Group("04_Hospital_ExteriorAndFinalPlaceholder");
            Box("Floor", new Vector3(18, -.1f, 14), new Vector3(13, .2f, 12), hospital, ward);
            Box("BackWall", new Vector3(18, 1.5f, 20), new Vector3(13, 3, .2f), hospital, ward);
            Box("WestWall", new Vector3(11.5f, 1.5f, 14), new Vector3(.2f, 3, 12), hospital, ward);
            Box("EastWall", new Vector3(24.5f, 1.5f, 14), new Vector3(.2f, 3, 12), hospital, ward);
            DoorWallX("HospitalEntrance", 11.5f, 24.5f, 18, 8, ward, hospital);
            Box("HospitalBed", new Vector3(21, .4f, 17), new Vector3(1.5f, .8f, 2.2f), furniture, ward);
            Label("HASTANE / FINAL YER TUTUCU", new Vector3(18, .04f, 14), ward, 90, .17f);

            var boundaries = Group("05_Boundaries");
            Box("West", new Vector3(-30, .6f, 0), new Vector3(.4f, 1.2f, 50), concrete, boundaries);
            Box("East", new Vector3(30, .6f, 0), new Vector3(.4f, 1.2f, 50), concrete, boundaries);
            Box("North", new Vector3(0, .6f, 25), new Vector3(60, 1.2f, .4f), concrete, boundaries);
            Box("South", new Vector3(0, .6f, -25), new Vector3(60, 1.2f, .4f), concrete, boundaries);

            var player = new GameObject("Player_Blockout_FirstPerson");
            player.transform.position = new Vector3(-18, .1f, 7);
            player.transform.rotation = Quaternion.Euler(0, 110, 0);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = .3f;
            controller.center = new Vector3(0, .9f, 0);
            controller.stepOffset = .25f;
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0, 1.65f, 0);
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = .05f;
            camera.farClipPlane = 150;
            camera.fieldOfView = 70;
            cameraObject.AddComponent<AudioListener>();
            player.AddComponent<BlockoutFirstPerson>().SetView(cameraObject.transform);
            var sun = new GameObject("Blockout_DirectionalLight").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.3f;
            sun.transform.rotation = Quaternion.Euler(50, -35, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.65f, .68f, .72f);
            RenderSettings.fog = false;
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            LayoutScaleRevision.Apply();
            Debug.Log("UNDERTOW_BLOCKOUT_CREATED " + ScenePath);
        }

        private static Transform Group(string name)
        {
            var group = new GameObject(name).transform;
            group.SetParent(root, false);
            return group;
        }

        private static Material Material(string name, Color color)
        {
            string path = ArtPath + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit shader missing");
            var material = new Material(shader) { name = name, color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void Box(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void DoorWallX(string name, float min, float max, float door, float z, Transform parent, Material material)
        {
            float left = door - .8f - min, right = max - door - .8f;
            Box(name + "_Left", new Vector3(min + left / 2, 1.5f, z), new Vector3(left, 3, .2f), material, parent);
            Box(name + "_Right", new Vector3(door + .8f + right / 2, 1.5f, z), new Vector3(right, 3, .2f), material, parent);
            Box(name + "_Lintel", new Vector3(door, 2.7f, z), new Vector3(1.6f, .6f, .2f), material, parent);
        }

        private static void DoorWallZ(string name, float min, float max, float door, float x, Transform parent, Material material)
        {
            float left = door - .8f - min, right = max - door - .8f;
            Box(name + "_Left", new Vector3(x, 1.5f, min + left / 2), new Vector3(.2f, 3, left), material, parent);
            Box(name + "_Right", new Vector3(x, 1.5f, door + .8f + right / 2), new Vector3(.2f, 3, right), material, parent);
            Box(name + "_Lintel", new Vector3(x, 2.7f, door), new Vector3(.2f, .6f, 1.6f), material, parent);
        }

        private static void Marker(string name, Vector3 position, Transform parent)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.position = position + Vector3.up;
            obj.transform.localScale = new Vector3(.6f, 1, .6f);
            obj.GetComponent<Renderer>().sharedMaterial = orange;
        }

        private static void Label(string text, Vector3 position, Transform parent, float xRotation = 0, float size = .2f)
        {
            var obj = new GameObject("Label_" + text);
            obj.transform.SetParent(parent, false);
            obj.transform.position = position;
            obj.transform.rotation = Quaternion.Euler(xRotation, 0, 0);
            var label = obj.AddComponent<TextMesh>();
            label.font = Undertow.UI.GameTypography.Font;
            obj.GetComponent<MeshRenderer>().sharedMaterial = label.font.material;
            label.text = text;
            label.characterSize = size;
            label.fontSize = 48;
            label.anchor = TextAnchor.MiddleCenter;
            label.color = Color.white;
        }

        [MenuItem("Undertow/Blockout/Validate GDD blockout")]
        public static void Validate()
        {
            LayoutScaleRevision.Validate();
        }

        public static void CapturePreview()
        {
            RenderPreview(new Vector3(0, 65, 0), 28, "GddBlockout-Overview");
            RenderPreview(new Vector3(-21.75f, 20, -11), 4.5f, "GddBlockout-Home");
            RenderPreview(new Vector3(-23, 1.65f, -9.1f), 4.5f, "GddBlockout-Eye", Quaternion.Euler(8, 165, 0), false);
            RenderPreview(new Vector3(-23, 1.65f, 7), 28, "GddBlockout-Street", Quaternion.Euler(0, 90, 0), false);
            RenderPreview(new Vector3(8, 1.65f, -5), 28, "GddBlockout-Alley", Quaternion.Euler(0, 180, 0), false);
        }
        private static void RenderPreview(Vector3 position, float size, string filename, Quaternion? rotation = null, bool overhead = true)
        {
            var ceilings = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)
                .Where(r => (r.name.StartsWith("Ceiling_") ||
                    (r.transform.parent != null && r.transform.parent.name.StartsWith("Ceiling_"))) && r.enabled).ToArray();
            if (overhead) foreach (var renderer in ceilings) renderer.enabled = false;
            var go = new GameObject("Temporary_PreviewCamera");
            var camera = go.AddComponent<Camera>();
            camera.transform.SetPositionAndRotation(position, rotation ?? Quaternion.Euler(90, 0, 0));
            camera.orthographic = overhead;
            UnityEngine.Rendering.Universal.UniversalAdditionalCameraData cameraData =
                camera.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = !overhead;
            camera.fieldOfView = 70;
            camera.nearClipPlane = .05f;
            camera.orthographicSize = size;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RenderSettings.fog ? RenderSettings.fogColor : new Color(.12f, .14f, .17f);
            var target = new RenderTexture(1400, 1200, 24);
            var texture = new Texture2D(1400, 1200, TextureFormat.RGB24, false);
            var old = RenderTexture.active;
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 1400, 1200), 0, 0);
                texture.Apply();
                Directory.CreateDirectory("Artifacts");
                File.WriteAllBytes("Artifacts/" + filename + ".png", texture.EncodeToPNG());
            }
            finally
            {
                if (overhead) foreach (var renderer in ceilings) renderer.enabled = true;
                RenderTexture.active = old;
                camera.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(go);
                UnityEngine.Object.DestroyImmediate(target);
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }
    }
}
