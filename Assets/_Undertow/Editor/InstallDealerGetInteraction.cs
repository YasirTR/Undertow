using System;
using System.Linq;
using Undertow.Interaction;
using Undertow.NPC;
using Undertow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Undertow.EditorTools
{
    public static class InstallDealerGetInteraction
    {
        private const string ScenePath = "Assets/_Undertow/Scenes/Sandbox/Ege/GddInteractionBlockout.unity";

        [MenuItem("Undertow/Dealer/Install Get Interaction")]
        public static void Install()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath) throw new InvalidOperationException("Open GddInteractionBlockout first.");

            var player = GameObject.Find("Player_Blockout_FirstPerson");
            var dealer = GameObject.Find("Dealer_Placeholder");
            if (player == null || dealer == null) throw new InvalidOperationException("Player or dealer root is missing.");
            if (dealer.GetComponent<Collider>() == null) throw new InvalidOperationException("Dealer needs a non-trigger collider for E interaction.");

            var movement = player.GetComponent<BlockoutFirstPerson>();
            if (movement == null) throw new InvalidOperationException("Player movement component is missing.");
            var movementData = new SerializedObject(movement);
            var animator = movementData.FindProperty("characterAnimator").objectReferenceValue as Animator;
            if (animator == null) animator = player.GetComponentInChildren<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null ||
                !animator.parameters.Any(p => p.name == "Get" && p.type == AnimatorControllerParameterType.Trigger))
                throw new InvalidOperationException("The player Animator needs a Get trigger.");

            var target = dealer.GetComponent<InteractionTarget>();
            if (target == null) target = Undo.AddComponent<InteractionTarget>(dealer);
            Undo.RecordObject(target, "Configure dealer interaction");
            target.stableId = "street.dealer";
            target.displayName = "Torbacı";
            target.kind = InteractionKind.Action;
            target.description = "Etkileşim tamamlandı.";
            target.available = true;
            target.unavailableMessage = "Bu etkileşim zaten gerçekleşti.";
            EditorUtility.SetDirty(target);

            var once = dealer.GetComponent<DealerGetOnce>();
            if (once == null) once = Undo.AddComponent<DealerGetOnce>(dealer);
            var onceData = new SerializedObject(once);
            onceData.FindProperty("playerAnimator").objectReferenceValue = animator;
            onceData.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("DEALER_GET_READY: E interaction triggers player Get once.");
        }
    }
}
