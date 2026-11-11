using System.Collections;
using UnityEngine;

namespace Undertow.Player
{
    /// <summary>Lets the reversed lying-down clip finish before returning day-two/three control.</summary>
    public static class PlayerWakeAnimation
    {
        private static readonly int Up = Animator.StringToHash("Base Layer.Up");
        private static readonly int Idle = Animator.StringToHash("Base Layer.idle");

        public static Animator Begin(Transform player)
        {
            var driver = player.GetComponent<BlockoutFirstPerson>();
            if (driver != null) driver.enabled = false;
            var avatar = player.GetComponentInChildren<Animator>();
            if (avatar == null || !avatar.isActiveAndEnabled || !avatar.HasState(0, Up)) return null;
            avatar.ResetTrigger("GettingUp");
            avatar.SetBool("IsWalking", false);
            // Up already reverses Lying Down through its state speed. Start its state timeline at zero.
            avatar.Play(Up, 0, 0f);
            return avatar;
        }

        public static IEnumerator WaitForEnd(Animator avatar)
        {
            if (avatar == null) yield break;
            // Let Mecanim evaluate Play before inspecting the state.
            yield return null;
            while (avatar != null && avatar.isActiveAndEnabled)
            {
                var state = avatar.GetCurrentAnimatorStateInfo(0);
                if (state.fullPathHash != Up) break;
                if (state.normalizedTime >= 1 && !avatar.IsInTransition(0))
                {
                    if (avatar.HasState(0, Idle)) avatar.CrossFadeInFixedTime(Idle, .1f, 0);
                }
                yield return null;
            }
        }
    }
}

