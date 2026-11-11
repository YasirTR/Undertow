using System;
using System.IO;
using System.Linq;
using System.Text;
using Undertow.Interaction;
using Undertow.Player;
using Undertow.Presentation;
using Undertow.Progression;
using Undertow.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class DayDoorAudioSetup
{
    const string Output = "Artifacts/DayDoorAudio", Folder = "Assets/_Undertow/Audio/Doors";
    const string Days = "Assets/_Undertow/Scenes/Sandbox/Yasir/", Key = "Undertow.DayDoorAudio";
    static string PathFor(int day) => Days + "day " + day + ".unity";
    static string MusicFor(int day) => day == 1 ? "evre 1" : day == 2 ? "evre 2" : "yalnızlık";
    static T[] All<T>(Scene scene) where T : Component => scene.GetRootGameObjects()
        .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
    static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    static int day, stage, frame, samples, startFrame;
    static double deadline;
    static AudioSource music;
    static DoorAudio door;
    static StringBuilder report;
    static float master, musicLevel, effectsLevel;

    static DayDoorAudioSetup()
    {
        EditorApplication.update += Poll;
        EditorApplication.playModeStateChanged += State;
    }

    static void Poll()
    {
        try
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating)
            {
                foreach (var action in new[] { "apply", "test", "recordings" })
                {
                    string trigger = "Temp/DayDoorAudio." + action;
                    if (!File.Exists(trigger)) continue;
                    File.Delete(trigger);
                    Directory.CreateDirectory(Output);
                    Require(Enumerable.Range(0, SceneManager.sceneCount).All(i => !SceneManager.GetSceneAt(i).isDirty), "Unsaved scene: save user edits first.");
                    if (action == "apply") Apply(); else if (action == "recordings") BindRecordings(); else BeginTest();
                    break;
                }
            }
            if (EditorApplication.isPlaying && SessionState.GetBool(Key, false)) TestTick();
        }
        catch (Exception error)
        {
            Directory.CreateDirectory(Output);
            File.WriteAllText(Output + "/Error.txt", error.ToString());
            Debug.LogException(error);
            if (SessionState.GetBool(Key, false) && EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        }
    }

    // Deterministic local PCM synthesis: band-limited friction tones, filtered noise and wood resonances.
    static void Wave(string name, int kind, float seconds)
    {
        int rate = 48000, count = Mathf.RoundToInt(rate * seconds);
        var random = new System.Random(420 + kind);
        float noise = 0, phase = 0;
        var values = new float[count];
        float peak = 0, energy = 0;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            noise = .90f * noise + .10f * ((float)random.NextDouble() * 2 - 1);
            float value;
            if (kind < 2)
            {
                float frequency = (kind == 0 ? 135 : 175) + 48 * Mathf.Sin(t * 8) + 8 * Mathf.Sin(t * 47);
                phase += 2 * Mathf.PI * frequency / rate;
                float envelope = Mathf.Sin(Mathf.PI * t / seconds);
                float grit = .55f + .45f * Mathf.Sin(2 * Mathf.PI * 21 * t);
                value = envelope * (.24f * Mathf.Sin(phase) + .09f * Mathf.Sin(phase * 2.03f) + .05f * Mathf.Sin(phase * 4.1f) + noise * grit);
                value += .12f * Mathf.Exp(-t * 38) * Mathf.Sin(2 * Mathf.PI * 720 * t);
            }
            else
            {
                value = .65f * Mathf.Exp(-t * 27) * Mathf.Sin(2 * Mathf.PI * 105 * t)
                    + .27f * Mathf.Exp(-t * 42) * Mathf.Sin(2 * Mathf.PI * 267 * t)
                    + noise * Mathf.Exp(-t * 60);
                float click = Mathf.Max(0, t - .055f);
                if (t >= .055f) value += .15f * Mathf.Exp(-click * 90) * Mathf.Sin(2 * Mathf.PI * 1350 * click);
            }
            value *= Mathf.Min(1, t / .004f) * Mathf.Min(1, (seconds - t) / .025f);
            values[i] = value; peak = Mathf.Max(peak, Mathf.Abs(value)); energy += value * value;
        }
        Require(peak > .01f && energy > 1, "Empty synthesized sound");
        string path = Folder + "/" + name + ".wav";
        using (var writer = new BinaryWriter(File.Create(path)))
        {
            writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + count * 2);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16);
            writer.Write((short)1); writer.Write((short)1); writer.Write(rate); writer.Write(rate * 2);
            writer.Write((short)2); writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(count * 2);
            foreach (float value in values) writer.Write((short)(Mathf.Clamp(value / peak * .75f, -1, 1) * short.MaxValue));
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
    }

    static void Apply()
    {
        string initial = SceneManager.GetActiveScene().path;
        Directory.CreateDirectory(Folder);
        Wave("WoodDoorOpen", 0, .65f); Wave("WoodDoorClose", 1, .55f); Wave("WoodDoorLatch", 2, .28f);
        var log = new StringBuilder();
        try
        {
            for (int n = 1; n <= 4; n++)
            {
                string path = PathFor(n);
                File.Copy(path, Output + "/Before_day" + n + ".unity", true);
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int missing = Missing(scene);
                var walks = All<WalkingAudio>(scene).ToDictionary(w => w, w => EditorJsonUtility.ToJson(w));
                var walkSources = walks.Keys.Select(w => w.GetComponent<AudioSource>()).Where(a => a != null)
                    .ToDictionary(a => a, a => EditorJsonUtility.ToJson(a));
                var channels = All<SettingsAudioSource>(scene).Where(a => a.channel == SettingsAudioSource.Channel.Music && a.gameObject.activeInHierarchy).ToArray();
                var channel = channels.FirstOrDefault();
                if (channel == null)
                {
                    var go = new GameObject("Day_Music"); SceneManager.MoveGameObjectToScene(go, scene);
                    go.AddComponent<AudioSource>(); channel = go.AddComponent<SettingsAudioSource>();
                }
                channel.channel = SettingsAudioSource.Channel.Music; channel.enabled = true;
                channel.baseVolume = n == 4 ? .28f : .40f;
                var source = channel.GetComponent<AudioSource>();
                source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Undertow/Audio/UndertowSounds/" + MusicFor(n) + ".mp3");
                Require(source.clip != null && source.clip.length > 1, "Missing music " + n);
                source.enabled = source.loop = source.playOnAwake = true; source.mute = false;
                source.spatialBlend = 0; source.pitch = 1; channel.Apply();
                foreach (var extra in channels.Skip(1)) { extra.GetComponent<AudioSource>().playOnAwake = false; extra.GetComponent<AudioSource>().Stop(); extra.GetComponent<AudioSource>().enabled = false; }
                foreach (var flow in All<DayThreeFlow>(scene)) if (flow.previousMusic == source) flow.previousMusic = null;
                foreach (var flow in All<DayTwoFlow>(scene)) flow.music = source;
                int doors = 0;
                foreach (var target in All<InteractionTarget>(scene).Where(t => t.kind == InteractionKind.Door))
                {
                    var audio = target.GetComponent<DoorAudio>();
                    if (audio == null) audio = target.gameObject.AddComponent<DoorAudio>();
                    audio.target = target;
                    if (audio.source == null)
                    {
                        var go = new GameObject("Door_Audio"); go.transform.SetParent(target.transform, false);
                        audio.source = go.AddComponent<AudioSource>(); go.AddComponent<SettingsAudioSource>();
                    }
                    audio.source.playOnAwake = audio.source.loop = false;
                    audio.source.spatialBlend = 1; audio.source.minDistance = 1.5f; audio.source.maxDistance = 14;
                    audio.source.rolloffMode = AudioRolloffMode.Linear; audio.source.dopplerLevel = 0;
                    var settings = audio.source.GetComponent<SettingsAudioSource>();
                    settings.channel = SettingsAudioSource.Channel.Effects; settings.baseVolume = .65f; settings.Apply();
                    audio.opening = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Undertow/Audio/UndertowSounds/kapı açma.mp3");
                    audio.locking = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Undertow/Audio/UndertowSounds/kapı kitleme.mp3");
                    audio.closing = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + "/WoodDoorClose.wav");
                    audio.latch = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + "/WoodDoorLatch.wav");
                    Require(audio.opening && audio.closing && audio.latch, "Door clips missing"); doors++;
                }
                Require(All<AudioListener>(scene).Any(a => a.isActiveAndEnabled), "No active listener " + path);
                Require(Missing(scene) == missing, "New missing script " + path);
                foreach (var pair in walks) Require(EditorJsonUtility.ToJson(pair.Key) == pair.Value, "Walking changed");
                foreach (var pair in walkSources) Require(EditorJsonUtility.ToJson(pair.Key) == pair.Value, "Walk audio changed");
                EditorSceneManager.MarkSceneDirty(scene); Require(EditorSceneManager.SaveScene(scene), "Scene save failed");
                log.AppendLine("PASS day=" + n + " music=" + source.clip.name + " doors=" + doors + " missing=" + missing + " walking preserved");
                File.WriteAllText(Output + "/Apply.txt", log.ToString());
            }
            AssetDatabase.SaveAssets();
        }
        finally { if (!string.IsNullOrEmpty(initial)) EditorSceneManager.OpenScene(initial, OpenSceneMode.Single); }
    }
    static int Missing(Scene scene) => All<Transform>(scene).Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));

    static void BindRecordings()
    {
        string initial = SceneManager.GetActiveScene().path;
        var opening = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Undertow/Audio/UndertowSounds/kapı açma.mp3");
        var locking = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Undertow/Audio/UndertowSounds/kapı kitleme.mp3");
        Require(opening && locking, "User door recordings missing");
        var log = new StringBuilder();
        try
        {
            for (int n = 1; n <= 4; n++)
            {
                string path = PathFor(n);
                File.Copy(path, Output + "/BeforeRecordings_day" + n + ".unity", true);
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var doors = All<DoorAudio>(scene);
                Require(doors.Length > 0, "No wired doors " + path);
                foreach (var audio in doors) { audio.opening = opening; audio.locking = locking; EditorUtility.SetDirty(audio); }
                EditorSceneManager.MarkSceneDirty(scene); Require(EditorSceneManager.SaveScene(scene), "Save failed");
                log.AppendLine("PASS day=" + n + " doors=" + doors.Length + " opening=" + opening.name + " locking=" + locking.name + "; closing/latch/music preserved");
            }
            File.WriteAllText(Output + "/Recordings.txt", log.ToString());
        }
        finally { if (!string.IsNullOrEmpty(initial)) EditorSceneManager.OpenScene(initial, OpenSceneMode.Single); }
    }

    static void BeginTest()
    {
        SessionState.SetString(Key + "Return", SceneManager.GetActiveScene().path);
        SessionState.SetBool(Key + "Background", Application.runInBackground);
        SessionState.SetBool(Key, true); Application.runInBackground = true;
        EditorSceneManager.OpenScene(PathFor(1), OpenSceneMode.Single); EditorApplication.EnterPlaymode();
    }
    static void State(PlayModeStateChange state)
    {
        if (!SessionState.GetBool(Key, false)) return;
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            master = MenuSettings.Master; musicLevel = MenuSettings.Music; effectsLevel = MenuSettings.Effects;
            MenuSettings.Set("Master", 1); MenuSettings.Set("Music", .65f); MenuSettings.Set("Effects", .8f);
            day = 1; stage = 0; frame = startFrame = Time.frameCount; deadline = EditorApplication.timeSinceStartup + 150;
            report = new StringBuilder();
        }
        if (state == PlayModeStateChange.ExitingPlayMode)
        { MenuSettings.Set("Master", master); MenuSettings.Set("Music", musicLevel); MenuSettings.Set("Effects", effectsLevel); }
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.SetBool(Key, false); Application.runInBackground = SessionState.GetBool(Key + "Background", false);
            EditorSceneManager.OpenScene(SessionState.GetString(Key + "Return", PathFor(1)), OpenSceneMode.Single);
        }
    }
    static void TestTick()
    {
        if (report == null) return;
        Require(EditorApplication.timeSinceStartup < deadline, "Runtime test timeout");
        var scene = SceneManager.GetActiveScene();
        if (scene.path != PathFor(day) || Time.frameCount - frame < 20) return;
        MenuController.Instance?.Resume();
        if (stage == 0)
        {
            Require(Missing(scene) == 0, "Missing scripts at runtime");
            var sources = All<SettingsAudioSource>(scene).Where(s => s.isActiveAndEnabled && s.channel == SettingsAudioSource.Channel.Music)
                .Select(s => s.GetComponent<AudioSource>()).Where(s => s.isActiveAndEnabled && s.clip && s.loop).ToArray();
            Require(sources.Length == 1, "Expected one music track day=" + day + " count=" + sources.Length);
            music = sources[0]; Require(music.clip.name == MusicFor(day) && music.isPlaying, "Music not playing day=" + day);
            samples = music.timeSamples;
            foreach (var target in All<InteractionTarget>(scene).Where(t => t.kind == InteractionKind.Door))
            { var audio = target.GetComponent<DoorAudio>(); Require(audio && audio.source && audio.opening && audio.closing && audio.latch, "Unwired door " + target.name); }
            frame = Time.frameCount; stage = 1; return;
        }
        if (stage == 1)
        {
            Require(music.timeSamples != samples, "Music samples frozen day=" + day);
            var settings = music.GetComponent<SettingsAudioSource>();
            MenuSettings.Set("Music", 0); Require(music.volume == 0, "Music mute failed");
            MenuSettings.Set("Music", .5f); Require(Mathf.Abs(music.volume - settings.baseVolume * .5f) < .001f, "Music scaling failed");
            MenuSettings.Set("Music", .65f);
            foreach (var cc in All<CharacterController>(scene)) cc.enabled = false;
            door = All<DoorAudio>(scene).First(a => a.isActiveAndEnabled && a.target.gameObject.activeInHierarchy && a.target.stableId == "home.bedroom.door");
            var target = door.target; target.canLock = true; target.SetAvailable(true);
            target.Tick(2); if (target.IsOpen) { target.TryInteract(false, out _); target.Tick(2); }
            Require(!target.IsOpen && !target.IsMoving, "Cannot prepare door");
            door.source.Stop(); target.SetLocked(false);
            Require(target.TryInteract(true, out _) && target.locked && door.source.isPlaying, "F lock sound missing");
            Require(door.opening.name == "kapı açma" && door.locking && door.locking.name == "kapı kitleme", "Wrong user recordings");
            door.source.Stop();
            Require(!target.TryInteract(false, out _) && !door.source.isPlaying, "Locked door sounded/moved");
            target.SetLocked(false);
            Require(target.TryInteract(false, out _) && door.source.isPlaying, "Opening audio missing");
            Require(!target.TryInteract(false, out _), "Busy interaction accepted");
            MenuSettings.Set("Effects", 0); Require(door.source.volume == 0, "Door mute failed");
            MenuSettings.Set("Effects", .5f); Require(Mathf.Abs(door.source.volume - .325f) < .001f, "Door volume scaling failed");
            MenuSettings.Set("Effects", .8f);
            frame = Time.frameCount; stage = 2; return;
        }
        if (stage == 2)
        {
            door.target.Tick(2); Require(door.target.IsOpen, "Door did not open");
            // Story gates can revoke availability during the observation frames.
            // This test exercises audio and movement, not bypassing gates in the saved scene.
            door.target.SetAvailable(true); door.target.SetLocked(false);
            Require(door.target.TryInteract(false, out _) && door.source.isPlaying, "Closing audio missing");
            door.target.Tick(2); Require(!door.target.IsOpen && !door.target.IsMoving && door.source.isPlaying, "Closing latch missing");
            var menu = MenuController.Instance; Require(menu != null, "Pause controller missing");
            menu.Pause(); Require(AudioListener.pause && Time.timeScale == 0, "Pause failed");
            menu.Resume(); Require(!AudioListener.pause && Time.timeScale > 0, "Resume failed");
            report.AppendLine("PASS day=" + day + " " + music.clip.name + " advancing music; music/effects mute+scaling; wired user opening+F-lock recordings; locked/busy/open/close/latch; pause/resume");
            File.WriteAllText(Output + "/PlayChecks.txt", report.ToString());
            if (day == 4)
            {
                report.AppendLine("PASS ALL four days; advancing frames=" + (Time.frameCount - startFrame));
                File.WriteAllText(Output + "/PlayChecks.txt", report.ToString()); EditorApplication.ExitPlaymode();
            }
            else { day++; stage = 0; frame = Time.frameCount; SceneManager.LoadScene(PathFor(day), LoadSceneMode.Single); }
        }
    }
}
