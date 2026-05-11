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
            woodieComp.overlayController.active = true;

            if (woodieComp && !woodieComp.SetSkills)
            {
                woodieComp.SetSkills = true;

                woodieComp.WoodieSkills = new OverrideSkillDef()
                {
                    primary = skillLocator.primary,
                    secondary = skillLocator.secondary,
                    utility = skillLocator.utility,
                    special = skillLocator.special,
                };

                woodieComp.MooseSkills = new OverrideSkillDef()
                {
                    primary = skillLocator.FindSkill("GAME_MOOSE_PRIMARY"),
                    secondary = skillLocator.FindSkill("GAME_MOOSE_SECONDARY"),
                    utility = skillLocator.FindSkill("GAME_MOOSE_UTILITY"),
                };
            }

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
                    GetModelAnimator().avatar = WoodieAssets.WoodieAvatar;

                    //Set woodie layer to 1 and moose layer to 0
                    GetModelAnimator().SetLayerWeight(0, 1);
                    GetModelAnimator().SetLayerWeight(1, 0);

                    OverrideSkills(woodieComp.WoodieSkills);

                    outer.SetNextStateToMain();
                }
                //If we are normal going to moose form
                else
                {
                    childLoc.FindChild("Moose").gameObject.SetActive(true);
                    childLoc.FindChild("Man").gameObject.SetActive(false);
                    childLoc.FindChild("Beaver").gameObject.SetActive(false);
                    childLoc.FindChild("Goose").gameObject.SetActive(false);

                    OverrideSkills(woodieComp.MooseSkills);

                    woodieComp.currentForm = CurrentWereform.Moose;

                    GetModelAnimator().SetInteger("transformIndex", 1);
                    GetModelAnimator().avatar = WoodieAssets.MooseAvatar;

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

        public void OverrideSkills(OverrideSkillDef overrideDef)
        {
            skillLocator.primary = overrideDef.primary;
            skillLocator.secondary = overrideDef.secondary;
            skillLocator.utility = overrideDef.utility;
        }

        public override void OnExit()
        {
            base.OnExit();
            //selectorUI.SetActive(true);
            woodieComp.overlayController.active = false;
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Stun;
        }
    }
}
