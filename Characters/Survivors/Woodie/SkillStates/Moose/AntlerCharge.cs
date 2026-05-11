using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;
using WoodieMod.Modules.BaseStates;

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
        private Vector3 wishDirection;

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
        private void SteerCharge()
        {
            if (characterDirection && inputBank)
            {
                //strip the Y value
                Vector2 moveVector = Util.Vector3XZToVector2XY(inputBank.moveVector);
                Vector2 lookVector = Util.Vector3XZToVector2XY(inputBank.aimDirection);

                Vector2 lerpedVector = (moveVector + lookVector) / 2;

                // if the input bank isnt 0, set out desired direction to the move vector
                if (lerpedVector != Vector2.zero)
                {
                    lerpedVector.Normalize();
                    wishDirection = new Vector3(lerpedVector.x, 0f, lerpedVector.y).normalized;
                }
            }
        }

        private void RecalculateRollSpeed()
        {
            rollSpeed = moveSpeedStat * Mathf.Lerp(initialSpeedCoefficient, finalSpeedCoefficient, fixedAge / stopTime);
        }

        private Vector3 CalculateVelocity()
        {
            // Multiply the direction we're facing by our movespeed and the speed of the charge.
            return wishDirection * characterBody.moveSpeed * rollSpeed;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            RecalculateRollSpeed();
            SteerCharge();

            impactAttack.Fire();

            if (characterDirection) characterDirection.forward = forwardDirection;
            if (cameraTargetParams) cameraTargetParams.fovOverride = Mathf.Lerp(dodgeFOV, 60f, fixedAge / stopTime);

            //Vector3 normalized = (transform.position - previousPosition).normalized;
            //if (characterMotor && characterDirection && normalized != Vector3.zero)
            //{
            //    Vector3 vector = normalized * rollSpeed;
            //    float d = Mathf.Max(Vector3.Dot(vector, forwardDirection), 0f);
            //    vector = forwardDirection * d;
            //    //vector = new Vector3(vector.x * wishDirection.x, vector.y, vector.z * wishDirection.z);

            //    characterMotor.velocity = vector;
            //}
            //previousPosition = transform.position;

            if (characterDirection)
            {
                characterDirection.moveVector = wishDirection;
                if (characterMotor && !characterMotor.disableAirControlUntilCollision)
                {
                    characterMotor.rootMotion += CalculateVelocity() * Time.fixedDeltaTime;
                }
            }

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
            impactAttack.damage = WoodieStaticValues.chargeCoef * damageStat;
            impactAttack.procCoefficient = 1;
            impactAttack.forceVector = Vector3.up;
            impactAttack.pushAwayForce = 500;
            impactAttack.hitBoxGroup = FindHitBoxGroup("ChargeGroup");
            impactAttack.isCrit = RollCrit();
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

    internal class UpperCut : BaseMeleeAttack
    {
        private float initialXSpeed = 2f;
        private float finalSpeed = 1f;
        private float launchSpeed = 36; //48

        private float slideSpeed;
        private Vector3 forwardDirection;
        private Vector3 previousPosition;
        private Transform fist;
        public int initialLayer;

        private HurtBoxGroup hurtboxGroup;

        public override void OnEnter()
        {
            //This is for the melee attack
            hitboxGroupName = "UppercutGroup";
            damageType = DamageType.IgniteOnHit;
            damageCoefficient = WoodieStaticValues.uppercutCoef;
            procCoefficient = 1f;
            pushForce = 0;
            bonusForce = new Vector3(0, 24, 0);
            baseDuration = 0.6f;
            attackStartPercentTime = 0;
            attackEndPercentTime = 1f;
            earlyExitPercentTime = 1f;
            hitStopDuration = 0.4f;
            attackRecoil = 0f;
            hitHopVelocity = 0f;
            hitSoundString = "Play_Backstab";

            duration = baseDuration;

            base.characterBody.SetAimTimer(duration);

            base.OnEnter();

            //This bit is for the movement stuff
            if (isAuthority && inputBank && characterDirection)
            {
                forwardDirection = ((inputBank.moveVector == Vector3.zero) ? characterDirection.forward : inputBank.moveVector).normalized;
            }

            RecalcSpeed();

            Vector3 direction = GetAimRay().direction;

            initialLayer = gameObject.layer;
            gameObject.layer = LayerIndex.fakeActor.intVal;
            characterMotor.Motor.RebuildCollidableLayers();
            //RebuildColliders();

            if (characterMotor && characterDirection)
            {
                characterMotor.Motor.ForceUnground(0.2f);
                direction.z *= 0;
                direction.x *= 0;
                //direction.y = Mathf.Max(direction.y, 0.01f);
                Vector3 aimVel = direction.normalized * this.moveSpeedStat;
                Vector3 forVel = new Vector3(forwardDirection.x, 0, forwardDirection.z).normalized * slideSpeed;
                Vector3 upVel = Vector3.up * launchSpeed;
                characterMotor.velocity = forVel + upVel + aimVel;
            }

            PlayAnimation("FullBody, Override", "Moose_Uppercut", "playback", duration);

            characterBody.bodyFlags |= CharacterBody.BodyFlags.IgnoreFallDamage;
            attack.physForceFlags |= PhysForceFlags.massIsOne | PhysForceFlags.resetVelocity;
        }

        private void RecalcSpeed()
        {
            slideSpeed = moveSpeedStat * Mathf.Lerp(initialXSpeed, finalSpeed, fixedAge / duration);
        }

        public override void OnExit()
        {
            base.OnExit();
            gameObject.layer = initialLayer;
            characterMotor.Motor.RebuildCollidableLayers();

            base.characterBody.bodyFlags &= ~CharacterBody.BodyFlags.IgnoreFallDamage;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            RecalcSpeed();
            Vector3 normalized = (transform.position - previousPosition).normalized;
            if (characterMotor && characterDirection && normalized != Vector3.zero)
            {
                Vector3 vector = normalized * slideSpeed;
                float d = Mathf.Max(Vector3.Dot(vector, forwardDirection), 0f);
                vector = forwardDirection * d;

                characterMotor.velocity.x = vector.x;
                characterMotor.velocity.z = vector.z;
            }
            previousPosition = base.transform.position;

            if (base.fixedAge >= duration && isAuthority)
            {
                outer.SetNextStateToMain();
                return;
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Death;
        }
    }
}
