using System;
using System.Linq;
using Undertow.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class InstallPlayerLocomotion
    {
        private const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity";
        private const string ModelPath = "Assets/_Undertow/Models/Ana karakter/1.evre/karakter.fbx";
        private const string IdlePath = "Assets/_Undertow/Animasyon/idle torbacı-ana karakter/Standing W_Briefcase Idle (1).fbx";
        private const string WalkPath = "Assets/_Undertow/Animasyon/yürüme/Walking.fbx";
        private const string ControllerPath = "Assets/_Undertow/Animasyon/PlayerLocomotion.controller";

        [MenuItem("Undertow/Player/Install Idle Walk")]
        public static void Install()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath) throw new InvalidOperationException("Open GddInteractionBlockout before installing player animation.");

            var modelAvatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
            if (modelAvatar == null || !modelAvatar.isValid || !modelAvatar.isHuman)
                throw new InvalidOperationException("The character model needs a valid Humanoid Avatar.");

            var idle = ImportLoopingHumanoidClip(IdlePath);
            var walk = ImportLoopingHumanoidClip(WalkPath);
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
                controller.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
                var machine = controller.layers[0].stateMachine;
                var idleState = machine.AddState("Idle");
                var walkState = machine.AddState("Walk");
                idleState.motion = idle;
                walkState.motion = walk;
                machine.defaultState = idleState;

                var startWalking = idleState.AddTransition(walkState);
                startWalking.hasExitTime = false;
                startWalking.duration = 0.15f;
                startWalking.AddCondition(AnimatorConditionMode.If, 0f, "IsWalking");

                var stopWalking = walkState.AddTransition(idleState);
                stopWalking.hasExitTime = false;
                stopWalking.duration = 0.15f;
                stopWalking.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsWalking");
            }

            var player = GameObject.Find("Player_Blockout_FirstPerson");
            if (player == null) throw new InvalidOperationException("Player_Blockout_FirstPerson was not found.");
            var visual = player.transform.Find("karakter");
            if (visual == null) throw new InvalidOperationException("The rigged karakter child was not found.");
            var animator = visual.GetComponent<Animator>();
            if (animator == null) animator = Undo.AddComponent<Animator>(visual.gameObject);
            Undo.RecordObject(animator, "Set player locomotion controller");
            animator.avatar = modelAvatar;
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            EditorUtility.SetDirty(animator);

            var movement = player.GetComponent<BlockoutFirstPerson>();
            if (movement == null) throw new InvalidOperationException("BlockoutFirstPerson was not found.");
            var serializedMovement = new SerializedObject(movement);
            serializedMovement.FindProperty("characterAnimator").objectReferenceValue = animator;
            serializedMovement.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("PLAYER_LOCOMOTION_INSTALLED: Humanoid Idle/Walk loops, controller and player movement binding.");
        }

        private static AnimationClip ImportLoopingHumanoidClip(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new InvalidOperationException("Missing animation FBX: " + path);
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            var clips = importer.clipAnimations.Length == 0 ? importer.defaultClipAnimations : importer.clipAnimations;
            if (clips.Length == 0) throw new InvalidOperationException("No animation clip in " + path);
            foreach (var clip in clips) clip.loopTime = true;
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
            var animation = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .FirstOrDefault(clip => !clip.name.StartsWith("__preview__", StringComparison.Ordinal));
            if (animation == null || !animation.isHumanMotion)
                throw new InvalidOperationException("Humanoid animation import failed: " + path);
            return animation;
        }
    }
}
