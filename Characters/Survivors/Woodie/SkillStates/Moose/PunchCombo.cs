using EntityStates;
using RoR2;
using RoR2.HudOverlay;
using UnityEngine;
using WoodieMod.Modules.BaseStates;

namespace WoodieMod.Survivors.Woodie.Moose.SkillStates
{
    internal class PunchCombo : BaseMeleeAttack
    {
        public float procCoef = 1;
        public float damageCoef = WoodieStaticValues.punchCoef;

        public override void OnEnter()
        {
            hitboxGroupName = "PunchGroup" + (1 + swingIndex);

            damageType = DamageTypeCombo.GenericPrimary;
            damageCoefficient = damageCoef;
            procCoefficient = procCoef;
            pushForce = 300f;
            bonusForce = Vector3.zero;
            duration = 0.6f;

            //0-1 multiplier of baseduration, used to time when the hitbox is out (usually based on the run time of the animation)
            //for example, if attackStartPercentTime is 0.5, the attack will start hitting halfway through the ability. if baseduration is 3 seconds, the attack will start happening at 1.5 seconds
            attackStartPercentTime = 0.0f;
            attackEndPercentTime = 0.6f;

            //this is the point at which the attack can be interrupted by itself, continuing a combo
            earlyExitPercentTime = 0.8f;

            hitStopDuration = 0.1f;
            attackRecoil = 0.5f;
            hitHopVelocity = 4f;

            swingSoundString = "HenrySwordSwing";
            hitSoundString = "";
            muzzleString = "swingMuzzle" + (1 + swingIndex);
            playbackRateParam = "Swing.PlayBackRate";
            //swingEffectPrefab = HenryAssets.swordSwingEffect;
            //hitEffectPrefab = HenryAssets.swordHitImpactEffect;

            //impactSound = HenryAssets.swordHitSoundEvent.index;

            base.OnEnter();
        }

        protected override void PlayAttackAnimation()
        {
            PlayCrossfade("Gesture, Override", "Moose_Punch-" + (1 + swingIndex), playbackRateParam, duration, 0.1f * duration);
        }

        protected override void PlaySwingEffect()
        {
            base.PlaySwingEffect();
        }

        protected override void OnHitEnemyAuthority()
        {
            base.OnHitEnemyAuthority();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
