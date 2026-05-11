using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using WoodieMod.Modules;
using WoodieMod.Woodie.Components;

namespace WoodieMod.Survivors.Woodie.SkillStates
{
    internal class ChooseForm : BaseSkillState
    {
        public WoodieComponent woodieComp;
        public GameObject selectorUI;
        public ChildLocator childLoc;
        public override void OnEnter()
        {
            base.OnEnter();

            //makes the ui pop up
            woodieComp = GetComponent<WoodieComponent>();
            //selectorUI = woodieComp.overlayPrefab.gameObject;
            woodieComp.overlayPrefab.SetActive(true);

            childLoc = GetModelChildLocator();

            PlayAnimation("FullBody, Override", "BeginTransform");

            //selectorUI = childLoc.FindChild("WereFormUI").gameObject;
            //selectorUI.SetActive(true);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            //Moose
            if (inputBank.skill1.justPressed)
            {
                inputBank.skill1.hasPressBeenClaimed = true;
                //We are just gonna hide everything that isn't the Moose, and then set the Moose to visible, unless we are currently the Moose.
                
                //If we are in the Moose form
                if(woodieComp.currentForm == CurrentWereform.Moose)
                {
                    childLoc.FindChild("Man").gameObject.SetActive(true);
                    childLoc.FindChild("Moose").gameObject.SetActive(false);
                    woodieComp.currentForm = CurrentWereform.None;

                    PlayAnimation("FullBody, Override", "Moose_Exit");
                    GetModelAnimator().SetInteger("transformIndex", 0);

                    //Set woodie layer to 1 and moose layer to 0
                    GetModelAnimator().SetLayerWeight(0, 1);
                    GetModelAnimator().SetLayerWeight(1, 0);

                    Skills.OverrideStateSkills(woodieComp.WoodieSkills, skillLocator);

                    outer.SetNextStateToMain();
                }
                //If we are normal going to moose form
                else
                {
                    childLoc.FindChild("Moose").gameObject.SetActive(true);
                    childLoc.FindChild("Man").gameObject.SetActive(false);
                    childLoc.FindChild("Beaver").gameObject.SetActive(false);
                    childLoc.FindChild("Goose").gameObject.SetActive(false);

                    Skills.OverrideStateSkills(woodieComp.MooseSkills, skillLocator);

                    woodieComp.currentForm = CurrentWereform.Moose;

                    GetModelAnimator().SetInteger("transformIndex", 1);

                    //Set moose layer to 1 and woodie layer to 0
                    GetModelAnimator().SetLayerWeight(0, 0);
                    GetModelAnimator().SetLayerWeight(1, 1);

                    outer.SetNextStateToMain();
                }
            }
            //Beaver
            if (inputBank.skill2.justPressed)
            {
                outer.SetNextStateToMain();
            }
            //Goose
            if (inputBank.skill3.justPressed)
            {
                outer.SetNextStateToMain();
            }
            //Cancel
            if (inputBank.skill4.justPressed && !inputBank.skill4.hasPressBeenClaimed)
            {
                outer.SetNextStateToMain();
                PlayAnimation("FullBody, Override", "TransformEnd");
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            //selectorUI.SetActive(true);
            woodieComp.overlayPrefab.SetActive(false);
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Stun;
        }
    }
}
