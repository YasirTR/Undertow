using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Undertow.EditorTools
{
    /// <summary>Creates four GDD phase entry scenes from Yasir's currently dressed scene.</summary>
    public static class BuildGddPhaseScenes
    {
        private const string SourcePath = "Assets/_Undertow/Scenes/Sandbox/Yasir/Yasir Giydiirme.unity";
        private const string DestinationFolder = "Assets/_Undertow/Scenes/Game/Phases";
        private const string PreviousBlockoutRoot = "Undertow_GDD_Blockout";

        private readonly struct Phase
        {
            public readonly string SceneName;
            public readonly string MarkerName;
            public readonly Vector3 Spawn;
            public readonly float Yaw;

            public Phase(string sceneName, string markerName, Vector3 spawn, float yaw)
            {
                SceneName = sceneName;
                MarkerName = markerName;
                Spawn = spawn;
                Yaw = yaw;
            }
        }

        private static readonly Phase[] Phases =
        {
            new Phase("Phase01_FirstUse", "PHASE_01_FirstUse_Start_Street", new Vector3(-18f, .1f, 7f), 110f),
            new Phase("Phase02_Withdrawal", "PHASE_02_Withdrawal_Start_Bedroom", new Vector3(-15f, .1f, -14f), 90f),
            new Phase("Phase03_Search", "PHASE_03_Search_Start_Bedroom", new Vector3(-16f, .1f, -14f), 90f),
            new Phase("Phase04_AskForHelp", "PHASE_04_AskForHelp_Start_Bedroom", new Vector3(-15f, .1f, -15f), 270f)
        };

        [MenuItem("Undertow/Progression/Create four GDD phase scenes from Yasir dressing (new scenes only)")]
        public static void Create()
        {
            var destinations = DestinationPaths();
            var existing = destinations.Where(File.Exists).ToArray();
            if (existing.Length > 0)
                throw new InvalidOperationException("Refusing to overwrite existing phase scenes: " + string.Join(", ", existing));
            BuildScenes();
        }

        // Replaces only the four uncommitted scenes made by the earlier blockout-source attempt.
        [MenuItem("Undertow/Progression/Rebuild phase scenes from Yasir dressing")]
        public static void RebuildFromYasirDressing()
        {
            if (!File.Exists(SourcePath))
                throw new FileNotFoundException("Yasir dressing source scene was not found.", SourcePath);

            foreach (var phase in Phases)
            {
                var destination = ScenePath(phase);
                if (!File.Exists(destination))
                    throw new FileNotFoundException("Expected previous phase draft is missing; refusing partial replacement.", destination);

                var previous = EditorSceneManager.OpenScene(destination, OpenSceneMode.Single);
                if (GameObject.Find(PreviousBlockoutRoot) == null || GameObject.Find(phase.MarkerName) == null)
                    throw new InvalidOperationException("Refusing to replace a phase scene that is not the earlier generated blockout copy: " + destination);
            }

            BuildScenes();
        }

        private static void BuildScenes()
        {
            if (!File.Exists(SourcePath))
                throw new FileNotFoundException("Yasir dressing source scene was not found.", SourcePath);
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(DestinationFolder);
            var phasePaths = Phases.Select(ScenePath).ToArray();
            var buildScenes = EditorBuildSettings.scenes
                .Where(scene => !phasePaths.Contains(scene.path, StringComparer.OrdinalIgnoreCase))
                .ToList();

            foreach (var phase in Phases)
            {
                var scene = EditorSceneManager.OpenScene(SourcePath, OpenSceneMode.Single);
                var player = GameObject.Find("Player_Blockout_FirstPerson");
                if (player == null)
                    throw new InvalidOperationException("Yasir dressing scene has no Player_Blockout_FirstPerson object.");

                player.transform.SetPositionAndRotation(phase.Spawn, Quaternion.Euler(0f, phase.Yaw, 0f));
                var marker = new GameObject(phase.MarkerName);
                marker.transform.position = phase.Spawn;
                SceneManager.MoveGameObjectToScene(marker, scene);

                var destination = ScenePath(phase);
                if (!EditorSceneManager.SaveScene(scene, destination))
                    throw new IOException("Unity could not save phase scene: " + destination);

                var guid = AssetDatabase.AssetPathToGUID(destination);
                if (string.IsNullOrEmpty(guid))
                    throw new InvalidOperationException("Unity did not assign a GUID to " + destination);

                buildScenes.Add(new EditorBuildSettingsScene(destination, true));
                Debug.Log("UNDERTOW_PHASE_SCENE_CREATED_FROM_YASIR_DRESSING " + destination + " spawn=" + phase.Spawn);
            }

            EditorBuildSettings.scenes = buildScenes.ToArray();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("UNDERTOW_GDD_PHASE_SCENES_FROM_YASIR_DRESSING_PASS count=" + Phases.Length);
        }

        private static string[] DestinationPaths() => Phases.Select(ScenePath).ToArray();
        private static string ScenePath(Phase phase) => DestinationFolder + "/" + phase.SceneName + ".unity";
    }
}
