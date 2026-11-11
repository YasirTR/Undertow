using System;
using System.Linq;
using Undertow.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.Progression.Editor
{
    [InitializeOnLoad]
    public static class GddIntegrationChecks
    {
        private const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity";
        private const string SessionKey = "UndertowGddIntegrationPlay";
        private static int stage;
        private static float transitionStarted;

        static GddIntegrationChecks() => EditorApplication.update += Tick;

        public static void StartPlay()
        {
            EditorSceneManager.OpenScene(ScenePath);
            stage = 0;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.EnterPlaymode();
        }

        private static InteractionTarget Find(string id) => UnityEngine.Object
            .FindObjectsByType<InteractionTarget>(FindObjectsSortMode.None).Single(t => t.stableId == id);

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(SessionKey, false) || !EditorApplication.isPlaying) return;
            try
            {
                var progression = UnityEngine.Object.FindFirstObjectByType<PrototypeDayProgression>();
                var player = UnityEngine.Object.FindFirstObjectByType<PlayerInteractor>();
                var controller = player.GetComponent<CharacterController>();
                var mirror = Find("home.mirror");
                var jewelry = Find("home.jewelry");
                var search = Find("home.search.0");

                switch (stage)
                {
                    case 0:
                        Require(progression.CurrentDay == 1 && !mirror.available && !jewelry.available && !search.available,
                            "Initial day gates are incorrect");
                        progression.MarkDrugConsumed();
                        stage = 1;
                        break;
                    case 1:
                        Require(!mirror.available, "Mirror unlocked outside the bedroom area");
                        controller.enabled = false;
                        player.transform.position = mirror.transform.position + Vector3.down * 1.4f;
                        controller.enabled = true;
                        stage = 2;
                        break;
                    case 2:
                        Require(mirror.available, "Consumed mirror in room did not unlock");
                        Require(mirror.TryInteract(false, out _), "Mirror interaction failed");
                        transitionStarted = Time.realtimeSinceStartup;
                        stage = 3;
                        break;
                    case 3:
                        if (progression.CurrentDay == 1)
                        {
                            Require(Time.realtimeSinceStartup - transitionStarted < 10f, "Mirror day transition timed out");
                            break;
                        }
                        Require(progression.CurrentDay == 2 && !mirror.available,
                            "Mirror did not advance exactly one day and close its day-1 gate");
                        controller.enabled = false;
                        player.transform.position = jewelry.transform.position + Vector3.down * .87f;
                        controller.enabled = true;
                        stage = 4;
                        break;
                    case 4:
                        Require(jewelry.available && !search.available, "Day-2 or day-3 gates are incorrect");
                        Require(jewelry.TryInteract(false, out _), "Jewelry collection failed on day 2");
                        Require(jewelry.Collected && !jewelry.TryInteract(false, out _), "Jewelry collected twice");
                        SessionState.SetBool(SessionKey, false);
                        Debug.Log("GDD_INTEGRATION_PLAY_CHECKS_PASS: day/area/consumption mirror gate, fade/day transition, day-2 jewelry, day-3 search gate.");
                        EditorApplication.Exit(0);
                        break;
                }
            }
            catch (Exception error)
            {
                SessionState.SetBool(SessionKey, false);
                Debug.LogException(error);
                EditorApplication.Exit(1);
            }
        }
    }
}
