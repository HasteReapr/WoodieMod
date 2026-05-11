using EntityStates;
using RoR2;
using RoR2.HudOverlay;
using UnityEngine;
using WoodieMod.Modules.BaseStates;

namespace WoodieMod.Woodie.SkillStates
{
    //This is kinda just a fancy wrapper for the intro animation and stuff
    public class ThrowIntro : BaseSkillState
    {
        public override void OnEnter()
        {
            base.OnEnter();

            PlayAnimation("Gesture, Override", "ThrowStart");

            GetModelAnimator().SetBool("endAim", false);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (inputBank.skill2.justReleased && !inputBank.skill2.hasPressBeenClaimed)
            {
                outer.SetNextState(new ThrowRelease());
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            GetModelAnimator().SetBool("endAim", true);
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Pain;
        }
    }

    public class ThrowRelease : BaseSkillState
    {
        public float duration = 0.4f;


        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            outer.SetNextStateToMain();
        }

        public override void OnExit()
        {
            base.OnExit();
            PlayAnimation("Gesture, Override", "ThrowCatch");
        }
        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Pain;
        }
    }
}
