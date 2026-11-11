using System;
using System.IO;
using System.Linq;
using System.Text;
using Undertow.Interaction;
using Undertow.Presentation;
using Undertow.Progression;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    [InitializeOnLoad]
    public static class ConfigureDayCameraEffects
    {
        const string Request = "Temp/UndertowDayCameraEffects.request";
        const string Key = "Undertow.DayCameraEffects";
        const string Folder = "Assets/_Undertow/Art/DayCameraEffects";
        const string Output = "Artifacts/DayCameraEffects";
        static readonly VisualStage[] Stages = { VisualStage.FirstUse, VisualStage.Withdrawal, VisualStage.Search, VisualStage.Collapse };
        static readonly float[] Grains = { .05f, .12f, .2f, .3f };
        static readonly float[] Vignettes = { .12f, .2f, .28f, .36f };
        static readonly float[] Chromatics = { .01f, .025f, .05f, .075f };
        static readonly float[] Lenses = { -.015f, -.03f, -.055f, -.08f };
        static readonly float[] Glitches = { 0, .55f, .4f, .55f };
        static readonly float[] Degrees = { .12f, .25f, .55f, .95f };
        static int day, frame, step;
        static double started;
        static StringBuilder report;
        static float previousShake, previousGlitch;
        static string PathFor(int n) => "Assets/_Undertow/Scenes/Sandbox/Yasir/day " + n + ".unity";
        static ConfigureDayCameraEffects()
        {
            if (File.Exists(Request)) EditorApplication.delayCall += ApplyRequested;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key, false))
                {
                    Application.runInBackground = true;
                    day = 1; step = 0; frame = Time.frameCount; started = EditorApplication.timeSinceStartup;
                    previousShake = previousGlitch = -1; report = new StringBuilder(); EditorApplication.update += Tick;
                }
                if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(Key, false))
                {
                    EditorApplication.update -= Tick;
                    MenuSettings.Set("VisualEffects", SessionState.GetFloat(Key + "Comfort", 1));
                    Application.runInBackground = SessionState.GetBool(Key + "Background", false);
                    SessionState.SetBool(Key, false);
                    SessionState.SetBool(Key + "Restore", true);
                }
                if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Key + "Restore", false))
                {
                    SessionState.SetBool(Key + "Restore", false);
                    EditorApplication.delayCall += () => EditorSceneManager.OpenScene(SessionState.GetString(Key + "Original", PathFor(1)), OpenSceneMode.Single);
                }
            };
        }
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static T Effect<T>(VolumeProfile profile) where T : VolumeComponent => profile.TryGet<T>(out var effect) ? effect : profile.Add<T>(true);
        static void ApplyRequested()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += ApplyRequested; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(Request); Directory.CreateDirectory(Output + "/Before");
            try
            {
                Require(UniversalRenderPipeline.asset != null && UniversalRenderPipeline.asset.supportsHDR, "Active URP/HDR required; no pipeline settings changed.");
                SessionState.SetString(Key + "Original", SceneManager.GetActiveScene().path);
                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    var open = SceneManager.GetSceneAt(i);
                    if (!open.isDirty) continue;
                    Require(Enumerable.Range(1, 4).Any(n => open.path == PathFor(n)), "Unrelated dirty scene preserved; save before setup.");
                    EditorSceneManager.SaveScene(open);
                }
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Undertow/Art", "DayCameraEffects");
                var setup = new StringBuilder();
                for (int n = 1; n <= 4; n++)
                {
                    int index = n - 1;
                    var scene = EditorSceneManager.OpenScene(PathFor(n), OpenSceneMode.Single);
                    if (!File.Exists(Output + "/Before/day " + n + ".unity")) EditorSceneManager.SaveScene(scene, Output + "/Before/day " + n + ".unity", true);
                    var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                    var presentation = all.Select(t => t.GetComponent<PhasePresentation>()).Single(p => p != null);

                    var crawl = all.Select(t => t.GetComponent<DayFourCrawlQte>()).FirstOrDefault(p => p != null);
                    var camera = crawl != null ? crawl.view : all.Select(t => t.GetComponent<PlayerInteractor>()).Single(p => p != null).view;
                    var noise = crawl != null ? CrawlNoise(all, crawl) : all.Select(t => t.GetComponent<CameraNoiseLayer>()).Single(p => p != null);
                    var source = presentation.profiles[(int)Stages[index]];
                    var profilePath = Folder + "/Day" + n + ".asset";
                    if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath) == null)
                        Require(AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source), profilePath), "Profile copy failed.");
                    var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
                    var grain = Effect<FilmGrain>(profile); grain.active = true; grain.intensity.Override(Grains[index]);
                    var vignette = Effect<Vignette>(profile); vignette.active = true; vignette.intensity.Override(Vignettes[index]); vignette.smoothness.Override(.65f);
                    var chromatic = Effect<ChromaticAberration>(profile); chromatic.active = true; chromatic.intensity.Override(Chromatics[index]);
                    var lens = Effect<LensDistortion>(profile); lens.active = true; lens.intensity.Override(Lenses[index]);
                    var bloom = Effect<Bloom>(profile); bloom.intensity.Override(new[] { .08f, .12f, .18f, .22f }[index]);
                    // Keep close interaction objects sharp; blur starts beyond the bedroom props.
                    var depth = Effect<DepthOfField>(profile); depth.active = n > 1; depth.mode.Override(DepthOfFieldMode.Gaussian);
                    depth.gaussianStart.Override(4); depth.gaussianEnd.Override(14); depth.gaussianMaxRadius.Override(new[] { .5f, .5f, .7f, .9f }[index]);
                    foreach (var component in profile.components) EditorUtility.SetDirty(component);
                    EditorUtility.SetDirty(profile);
                    Undo.RecordObjects(new UnityEngine.Object[] { presentation, noise, presentation.targetVolume, camera.GetUniversalAdditionalCameraData() }, "Progressive day camera effects");
                    presentation.profiles[(int)Stages[index]] = profile; presentation.initialStage = Stages[index];
                    presentation.glitchIntensity = Glitches[index]; presentation.colorDriftIntensity = new[] { .65f, .8f, .9f, 1f }[index];
                    presentation.colorDriftSpeed = new[] { .65f, .75f, .85f, .95f }[index];
                    presentation.enabled = true;
                    var volume = presentation.targetVolume; volume.enabled = true; volume.isGlobal = true; volume.weight = 1; volume.priority = Mathf.Max(volume.priority, 40);
                    noise.enabled = true; noise.maxDegrees = Degrees[index]; noise.maxDisplacement = new[] { .001f, .002f, .005f, .008f }[index];
                    noise.frequency = new[] { 1.2f, 1.5f, 1.8f, 2f }[index]; noise.rollDegrees = new[] { .2f, .5f, 1.1f, 1.7f }[index];
                    noise.fovBreathing = new[] { .3f, .8f, 1.8f, 2.5f }[index];
                    var data = camera.GetUniversalAdditionalCameraData(); data.renderPostProcessing = true; data.volumeLayerMask |= 1 << volume.gameObject.layer;
                    Require(all.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)) == 0, "Missing scene script in day " + n);
                    EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                    setup.AppendLine("Day " + n + ": stage=" + presentation.initialStage + "; profile=" + profilePath + "; grain=" + Grains[index] + "; vignette=" + Vignettes[index] + "; chromatic=" + Chromatics[index] + "; maxDegrees=" + noise.maxDegrees);
                }
                AssetDatabase.SaveAssets(); File.WriteAllText(Output + "/Setup.txt", setup.ToString());
                EditorSceneManager.OpenScene(PathFor(1), OpenSceneMode.Single);
                SessionState.SetFloat(Key + "Comfort", MenuSettings.VisualEffects);
                SessionState.SetBool(Key + "Background", Application.runInBackground); SessionState.SetBool(Key, true);
                EditorApplication.EnterPlaymode();
            }
            catch (Exception error) { File.WriteAllText(Output + "/Setup.txt", "FAIL: " + error); Debug.LogException(error); }
        }
        static CameraNoiseLayer CrawlNoise(Transform[] all, DayFourCrawlQte crawl)
        {
            // Day4 uses its own camera; keep the inactive FPS preview unchanged.
            foreach (var legacy in all.Select(t => t.GetComponent<CameraNoiseLayer>()).Where(n => n != null && !n.gameObject.activeInHierarchy))
            {
                legacy.enabled = false; legacy.maxDegrees = .65f; legacy.maxDisplacement = .006f;
                legacy.frequency = 1.8f; legacy.rollDegrees = 1.8f; legacy.fovBreathing = 2.8f;
            }
            var pivot = all.FirstOrDefault(t => t.name == "DayFour_CameraEffectsPivot");
            if (pivot == null)
            {
                pivot = new GameObject("DayFour_CameraEffectsPivot").transform;
                Undo.RegisterCreatedObjectUndo(pivot.gameObject, "Add crawl camera effect pivot");
                pivot.SetParent(crawl.view.transform.parent, false); pivot.position = crawl.startPoint.position;
                Undo.SetTransformParent(crawl.view.transform, pivot, "Route crawl camera through effects pivot");
            }
            var noise = pivot.GetComponent<CameraNoiseLayer>();
            if (noise == null) noise = Undo.AddComponent<CameraNoiseLayer>(pivot.gameObject);
            noise.presentation = crawl.presentation; return noise;
        }
        static void CaptureColor(Camera camera, string path)
        {
            var texture = new RenderTexture(960, 540, 24);
            var pixels = new Texture2D(960, 540, TextureFormat.RGB24, false);
            var oldTarget = camera.targetTexture; var oldActive = RenderTexture.active;
            try
            {
                camera.targetTexture = texture; camera.Render(); RenderTexture.active = texture;
                pixels.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); pixels.Apply();
                File.WriteAllBytes(path, pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = oldTarget; RenderTexture.active = oldActive;
                texture.Release(); UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(pixels);
            }
        }
        static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - started > 65) throw new TimeoutException("Four-day camera check timed out.");
                if (Time.frameCount - frame < 20) return;
                Require(SceneManager.GetActiveScene().path == PathFor(day), "Unexpected scene during camera check.");
                var presentation = UnityEngine.Object.FindFirstObjectByType<PhasePresentation>();
                var noise = UnityEngine.Object.FindFirstObjectByType<CameraNoiseLayer>();
                var crawl = UnityEngine.Object.FindFirstObjectByType<DayFourCrawlQte>();
                var camera = crawl != null ? crawl.view : UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>().view;
                MenuController.Instance?.Resume();
                var two = UnityEngine.Object.FindFirstObjectByType<DayTwoFlow>();
                var three = UnityEngine.Object.FindFirstObjectByType<DayThreeFlow>();
                if ((two != null && two.CurrentStep == DayTwoFlow.Step.Waking) || (three != null && three.CurrentStep == DayThreeFlow.Step.Waking) || (crawl != null && crawl.CurrentStage == DayFourCrawlQte.Stage.Waking)) return;
                if (step == 0)
                {
                    MenuSettings.Set("VisualEffects", 1); presentation.Evaluate(100);
                    Require(presentation.Stage == Stages[day - 1], "Wrong day stage.");
                    var data = camera.GetUniversalAdditionalCameraData(); var volume = presentation.targetVolume;
                    Require(data.renderPostProcessing && volume.enabled && volume.weight == 1 && (data.volumeLayerMask & (1 << volume.gameObject.layer)) != 0, "Camera ignores effect Volume.");
                    Require(presentation.RuntimeProfile != null && presentation.RuntimeProfile != presentation.profiles[(int)presentation.Stage], "Runtime edits the source profile.");
                    float shake = presentation.ShakeStrength * noise.maxDegrees, glitch = presentation.GlitchStrength;
                    Require(shake > previousShake && glitch > previousGlitch, "Effects do not increase on day " + day);
                    previousShake = shake; previousGlitch = glitch;
                    var runtime = presentation.RuntimeProfile;
                    Require(runtime.TryGet<FilmGrain>(out var grain) && grain.intensity.value >= Grains[day - 1] - .001f, "Film grain missing.");
                    Require(runtime.TryGet<ChromaticAberration>(out var chromatic) && chromatic.intensity.overrideState, "Chromatic override missing.");
                                        var color = Effect<ColorAdjustments>(runtime);
                    Color beforeColor = color.colorFilter.value; float beforeHue = color.hueShift.value;
                    CaptureColor(camera, Output + "/ColorDay" + day + "_Before.png");
                    presentation.TickPresentation(3); presentation.Evaluate(100);
                    float colorDelta = Vector3.Distance(new Vector3(beforeColor.r, beforeColor.g, beforeColor.b), new Vector3(color.colorFilter.value.r, color.colorFilter.value.g, color.colorFilter.value.b));
                    VolumeManager.instance.Update(camera.transform, data.volumeLayerMask);
                    var appliedColor = VolumeManager.instance.stack.GetComponent<ColorAdjustments>();
                    Require(colorDelta > .025f && Mathf.Abs(appliedColor.hueShift.value - color.hueShift.value) < .001f, "Animated color does not reach the active camera stack.");
                    CaptureColor(camera, Output + "/ColorDay" + day + "_After3s.png");
                    report.AppendLine("COLOR day=" + day + "; original preference=" + SessionState.GetFloat(Key + "Comfort", 1) + "; gain=" + presentation.colorDriftIntensity + "; speed=" + presentation.colorDriftSpeed + "; 3s filter delta=" + colorDelta + "; hue delta=" + Mathf.Abs(color.hueShift.value - beforeHue) + "; stack hue=" + appliedColor.hueShift.value + "; runtime hue=" + color.hueShift.value);
                    report.AppendLine("PASS day " + day + ": actual stage=" + presentation.Stage + "; shake amplitude=" + shake + "; glitch=" + glitch + "; grain=" + grain.intensity.value + "; camera/Volume valid.");
                    var sandbox = UnityEngine.Object.FindFirstObjectByType<Week4Sandbox>(); if (sandbox != null) sandbox.showHelp = false;
                    frame = Time.frameCount; step = 1; return;
                }
                if (step == 1)
                {
                    ScreenCapture.CaptureScreenshot(Output + "/Day" + day + ".png");
                    frame = Time.frameCount; step = 11; return;
                }
                if (step == 11)
                {
                    MenuSettings.Set("VisualEffects", 0); presentation.Evaluate(100);
                    frame = Time.frameCount; step = 2; return;
                }
                var profile = presentation.RuntimeProfile;
                Require(Effect<FilmGrain>(profile).intensity.value == 0 && Effect<Vignette>(profile).intensity.value == 0 && Effect<ChromaticAberration>(profile).intensity.value == 0 && Effect<LensDistortion>(profile).intensity.value == 0 && !Effect<DepthOfField>(profile).active, "Zero comfort does not remove disruptive effects.");
                report.AppendLine("PASS day " + day + ": VisualEffects=0 removes grain/vignette/chromatic/lens/DoF.");
                MenuSettings.Set("VisualEffects", 1);
                if (day < 4)
                {
                    day++; frame = Time.frameCount; step = 0;
                    SceneManager.LoadScene(PathFor(day), LoadSceneMode.Single); return;
                }
                report.AppendLine("PASS: four real scenes, monotonic amplitudes, comfort setting; frames=" + Time.frameCount);
                File.WriteAllText(Output + "/PlayChecks.txt", report.ToString()); EditorApplication.ExitPlaymode();
            }
            catch (Exception error)
            {
                File.WriteAllText(Output + "/PlayChecks.txt", report + "\nFAIL day=" + day + ", step=" + step + ": " + error);
                Debug.LogException(error); EditorApplication.ExitPlaymode();
            }
        }
    }
}






