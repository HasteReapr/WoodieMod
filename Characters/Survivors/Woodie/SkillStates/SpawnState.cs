using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Networking;
using RoR2;

namespace WoodieMod.Survivors.Woodie.SkillStates
{
    internal class SpawnState : BaseState
    {
        public float duration = 3;

        public override void OnEnter()
        {
            base.OnEnter();
            if (NetworkServer.active) characterBody.AddTimedBuff(RoR2Content.Buffs.HiddenInvincibility, duration * 1.5f);

            PlayAnimation("FullBody, Override", "Spawn");

            //Set yaw and pitch to unusable
            GetModelAnimator().SetLayerWeight(6, 0);
            GetModelAnimator().SetLayerWeight(7, 0);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if(fixedAge >= duration)
            {
                outer.SetNextStateToMain();
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            //Set yaw and pitch to normal
            GetModelAnimator().SetLayerWeight(6, 1);
            GetModelAnimator().SetLayerWeight(7, 1);
        }
    }
}
