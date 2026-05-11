using EntityStates;
using RoR2;
using RoR2.HudOverlay;
using RoR2.Projectile;
using System;
using UnityEngine;
using WoodieMod.Modules.BaseStates;
using WoodieMod.Survivors.Woodie;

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

            if (inputBank.skill2.justReleased && fixedAge >= 0.25f)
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
        private bool hasFired = false;

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            outer.SetNextStateToMain();

            if (!hasFired)
            {
                hasFired = true;
                FireProjectileInfo info = new FireProjectileInfo()
                {
                    owner = gameObject,
                    damage = WoodieStaticValues.throwCoef,
                    force = 0,
                    position = GetAimRay().origin,
                    crit = characterBody.RollCrit(),
                    projectilePrefab = WoodieAssets.ProjectileAxe,
                    rotation = Util.QuaternionSafeLookRotation(GetAimRay().direction),
                };

                ProjectileManager.instance.FireProjectileServer(info);
            }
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
