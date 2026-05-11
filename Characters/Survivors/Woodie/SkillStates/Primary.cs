using EntityStates;
using RoR2;
using RoR2.HudOverlay;
using UnityEngine;
using WoodieMod.Modules.BaseStates;

namespace WoodieMod.Survivors.Woodie.SkillStates
{
    public  class Primary : BaseMeleeAttack
    {
        public float procCoef = 1;
        public float damageCoef = WoodieStaticValues.axeCoef;

        public GenericSkill initialSecondary;

        public override void OnEnter()
        {
            hitboxGroupName = "AxeGroup" + (1+swingIndex);

            damageType = DamageTypeCombo.GenericPrimary;
            damageCoefficient = damageCoef;
            procCoefficient = procCoef;
            pushForce = 300f;
            bonusForce = Vector3.zero;
            duration = 0.45f;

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
            muzzleString = "swingMuzzle" + (1+swingIndex);
            playbackRateParam = "Swing.PlayBackRate";
            //swingEffectPrefab = HenryAssets.swordSwingEffect;
            //hitEffectPrefab = HenryAssets.swordHitImpactEffect;

            //impactSound = HenryAssets.swordHitSoundEvent.index;

            if (skillLocator.secondary != null)
            {
                //Override with the axe throw while we are in this state
                initialSecondary = skillLocator.secondary;
                skillLocator.secondary = skillLocator.FindSkill("GAME_PRIMARY_HOLDER");
            }

            base.OnEnter();
        }

        protected override void PlayAttackAnimation()
        {
            PlayCrossfade("Gesture, Override", "Swing" + (1 + swingIndex), playbackRateParam, duration, 0.1f * duration);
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
            if(fixedAge >= duration * 0.5f)
            {
                if (skillLocator.secondary != null)
                {
                    //then unset it
                    skillLocator.secondary = initialSecondary;
                }
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            if (skillLocator.secondary != null)
            {
                //then unset it
                skillLocator.secondary = initialSecondary;
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
