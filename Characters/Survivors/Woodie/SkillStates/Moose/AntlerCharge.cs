using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace WoodieMod.Survivors.Woodie.Moose.SkillStates
{
    internal class AntlerCharge : BaseState
    {
        public float duration = 5f;
        public float stopTime = 3.5f;
        public static float initialSpeedCoefficient = 4f;
        public static float finalSpeedCoefficient = 0f;

        public static float dodgeFOV = 3f;

        public string dodgeSoundString = "";

        private float rollSpeed;
        private Vector3 forwardDirection;
        private Vector3 previousPosition;

        private OverlapAttack impactAttack;

        public override void OnEnter()
        {
            base.OnEnter();

            if (isAuthority && inputBank && characterDirection)
            {
                forwardDirection = ((inputBank.moveVector == Vector3.zero) ? characterDirection.forward : inputBank.moveVector).normalized;
            }

            Vector3 rhs = characterDirection ? characterDirection.forward : forwardDirection;
            Vector3 rhs2 = Vector3.Cross(Vector3.up, rhs);

            float num = Vector3.Dot(forwardDirection, rhs);
            float num2 = Vector3.Dot(forwardDirection, rhs2);

            RecalculateRollSpeed();

            if (characterMotor && characterDirection)
            {
                characterMotor.velocity.y = 0f;
                characterMotor.velocity = forwardDirection * rollSpeed;
            }

            Vector3 b = characterMotor ? characterMotor.velocity : Vector3.zero;
            previousPosition = transform.position - b;

            GetModelAnimator().SetBool("chargeLoop", true);
            PlayAnimation("FullBody, Override", "Moose_Charge");
            Util.PlaySound(dodgeSoundString, gameObject);

            CreateImpactAttack();

            if (NetworkServer.active)
            {
                characterBody.AddTimedBuff(RoR2Content.Buffs.HiddenInvincibility, 0.5f * stopTime);
            }
        }

        private void RecalculateRollSpeed()
        {
            rollSpeed = moveSpeedStat * Mathf.Lerp(initialSpeedCoefficient, finalSpeedCoefficient, fixedAge / stopTime);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            RecalculateRollSpeed();

            impactAttack.Fire();

            if (characterDirection) characterDirection.forward = forwardDirection;
            if (cameraTargetParams) cameraTargetParams.fovOverride = Mathf.Lerp(dodgeFOV, 60f, fixedAge / stopTime);

            Vector3 normalized = (transform.position - previousPosition).normalized;
            if (characterMotor && characterDirection && normalized != Vector3.zero)
            {
                Vector3 vector = normalized * rollSpeed;
                float d = Mathf.Max(Vector3.Dot(vector, forwardDirection), 0f);
                vector = forwardDirection * d;
                vector.y = 0f;

                characterMotor.velocity = vector;
            }
            previousPosition = transform.position;

            if(fixedAge >= stopTime)
            {
                GetModelAnimator().SetBool("chargeLoop", false);
            }

            if (isAuthority && fixedAge >= duration)
            {
                outer.SetNextStateToMain();
                return;
            }
        }
        private void CreateImpactAttack()
        {
            impactAttack = new OverlapAttack();
            impactAttack.damageType = DamageType.Generic;
            impactAttack.attacker = gameObject;
            impactAttack.inflictor = gameObject;
            impactAttack.teamIndex = GetTeam();
            impactAttack.damage = WoodieStaticValues.punchCoef;
            impactAttack.procCoefficient = 1;
            //impactAttack.hitEffectPrefab = hitEffectPrefab;
            impactAttack.forceVector = Vector3.up;
            impactAttack.pushAwayForce = 500;
            impactAttack.hitBoxGroup = FindHitBoxGroup("ChargeGroup");
            impactAttack.isCrit = RollCrit();
            //impactAttack.impactSound = impactSound;
        }

        public override void OnExit()
        {
            base.OnExit();

            characterMotor.disableAirControlUntilCollision = false;
            //in case we are forced to exit for whatever reaosn just reset it
            GetModelAnimator().SetBool("chargeLoop", false);
        }
        public override void OnSerialize(NetworkWriter writer)
        {
            base.OnSerialize(writer);
            writer.Write(forwardDirection);
        }

        public override void OnDeserialize(NetworkReader reader)
        {
            base.OnDeserialize(reader);
            forwardDirection = reader.ReadVector3();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Taunt;
        }
    }

    internal class UpperCut
    {

    }
}
