using BepInEx.Configuration;
using WoodieMod.Modules;
using WoodieMod.Modules.Characters;
using WoodieMod.Survivors.Woodie.SkillStates;
using RoR2;
using RoR2.Skills;
using R2API;
using System;
using System.Collections.Generic;
using UnityEngine;
using WoodieMod.Woodie.SkillStates;
using WoodieMod.Woodie.Components;
using WoodieMod.Survivors.Woodie.Moose.SkillStates;

namespace WoodieMod.Survivors.Woodie
{
    public class WoodieSurvivor : SurvivorBase<WoodieSurvivor>
    {

        public override string assetBundleName => "Woodiebundle";

        public override string bodyName => "WoodieBody";

        public override string masterName => "WoodieMonsterMaster";

        public override string modelPrefabName => "mdlWoodie";
        public override string displayPrefabName => "displayWoodie";

        public const string Woodie_PREFIX = WoodiePlugin.DEVELOPER_PREFIX + "_Woodie_";

        public override string survivorTokenPrefix => Woodie_PREFIX;
        
        public override BodyInfo bodyInfo => new BodyInfo
        {
            bodyName = bodyName,
            bodyNameToken = Woodie_PREFIX + "NAME",
            subtitleNameToken = Woodie_PREFIX + "SUBTITLE",

            characterPortrait = assetBundle.LoadAsset<Texture>("woodson"),
            bodyColor = Color.white,
            sortPosition = 100,

            crosshair = Asset.LoadCrosshair("Standard"),
            //podPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/NetworkedObjects/SurvivorPod"),
            podPrefab = null,

            maxHealth = 150f,
            healthRegen = 1.5f,

            jumpCount = 1,
            moveSpeed = 8,
            moveSpeedGrowth = 0,


            attackSpeed = 1,
        };

        public override CustomRendererInfo[] customRendererInfos => new CustomRendererInfo[]
        {
            new CustomRendererInfo
            {
                childName = "Man",
                material = assetBundle.LoadMaterial("Woodie"),
            },
            new CustomRendererInfo
            {
                childName = "Moose",
                material = assetBundle.LoadMaterial("Moose"),
            },
            new CustomRendererInfo
            {
                childName = "Goose",
                material = assetBundle.LoadMaterial("Goose"),
            },
            new CustomRendererInfo
            {
                childName = "Beaver",
                material = assetBundle.LoadMaterial("Beaver"),
            },
        };

        public override UnlockableDef characterUnlockableDef => WoodieUnlockables.characterUnlockableDef;
        
        public override ItemDisplaysBase itemDisplays => new WoodieItemDisplays();

        //set in base classes
        public override AssetBundle assetBundle { get; protected set; }

        public override GameObject bodyPrefab { get; protected set; }
        public override CharacterBody prefabCharacterBody { get; protected set; }
        public override GameObject characterModelObject { get; protected set; }
        public override CharacterModel prefabCharacterModel { get; protected set; }
        public override GameObject displayPrefab { get; protected set; }

        public override void Initialize()
        {
            //uncomment if you have multiple characters
            //ConfigEntry<bool> characterEnabled = Config.CharacterEnableConfig("Survivors", "Woodie");

            //if (!characterEnabled.Value)
            //    return;

            base.Initialize();
        }

        public override void InitializeCharacter()
        {
            //need the character unlockable before you initialize the survivordef
            WoodieUnlockables.Init();

            base.InitializeCharacter();

            WoodieConfig.Init();
            WoodieStates.Init();
            WoodieTokens.Init();

            WoodieAssets.Init(assetBundle);
            WoodieBuffs.Init(assetBundle);

            InitializeEntityStateMachines();
            InitializeSkills();
            InitializeSkins();
            InitializeCharacterMaster();

            AdditionalBodySetup();

            AddHooks();
        }

        private void AdditionalBodySetup()
        {
            bodyPrefab.AddComponent<WoodieComponent>();

            Prefabs.SetupHitBoxGroup(characterModelObject, "AxeGroup1", "PrimaryHitbox1");
            Prefabs.SetupHitBoxGroup(characterModelObject, "AxeGroup2", "PrimaryHitbox2");
            Prefabs.SetupHitBoxGroup(characterModelObject, "AxeGroup3", "PrimaryHitbox3");
            Prefabs.SetupHitBoxGroup(characterModelObject, "SpinGroup", "SpinHitbox");

            Prefabs.SetupHitBoxGroup(characterModelObject, "PunchGroup", "MoosePunch");
            Prefabs.SetupHitBoxGroup(characterModelObject, "LungeGroup", "MooseLunge");
            Prefabs.SetupHitBoxGroup(characterModelObject, "ChargeGroup", "MooseCharge");
            Prefabs.SetupHitBoxGroup(characterModelObject, "UppercutGroup", "MooseUppercut");
        }

        public override void InitializeEntityStateMachines() 
        {
            Prefabs.ClearEntityStateMachines(bodyPrefab);

            Prefabs.AddMainEntityStateMachine(bodyPrefab, "Body", typeof(WoodieMain), typeof(SpawnState));

            Prefabs.AddEntityStateMachine(bodyPrefab, "Woodie");
        }

        #region skills
        public override void InitializeSkills()
        {
            Skills.ClearGenericSkills(bodyPrefab);
            //Skills.CreateSkillFamilies(bodyPrefab);

            AddPassives();
            AddPrimarySkills();
            AddSecondarySkills();
            AddUtiitySkills();
            AddSpecialSkills();
        }

        private void AddPassives()
        {
            GenericSkill passiveGenericSkill = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "PassiveSkill");
            passiveGenericSkill.skillName = "Passive";

            SkillDef passiveDef = Skills.CreateSkillDef(new SkillDefInfo()
            {
                skillName = "Passive",
                skillNameToken = Woodie_PREFIX + "PASSIVE_NAME",
                skillDescriptionToken = Woodie_PREFIX + "PASSIVE_DESCRIPTION",
                skillIcon = assetBundle.LoadAsset<Sprite>("Passive-Cursed"),

                keywordTokens = [ "KEYWORD_ATTACKSPEED", "KEYWORD_MOVESPEED" ],
            });

            Skills.AddSkillToFamily(passiveGenericSkill.skillFamily, passiveDef);
        }

        private void AddPrimarySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Primary);
            GenericSkill PrimaryHolder = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_PRIMARY_HOLDER", "PrimaryHolder", true);
            PrimaryHolder.hideInCharacterSelect = true;
            PrimaryHolder.SetHideInLoadout(true);

            SteppedSkillDef primarySkillDef = Skills.CreateSkillDef<SteppedSkillDef>(new SkillDefInfo
            {
                skillName = "WoodieSwingPrimary",
                skillNameToken = Woodie_PREFIX + "PUNCH_NAME",
                skillDescriptionToken = Woodie_PREFIX + "PUNCH_DESC",
                skillIcon = assetBundle.LoadAsset<Sprite>("SKILL 01 png"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(Primary)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
                requiredStock = 0,
                stockToConsume = 0

            });
            Skills.AddPrimarySkills(bodyPrefab, primarySkillDef);

            SteppedSkillDef throwSkillDef = Skills.CreateSkillDef<SteppedSkillDef>(new SkillDefInfo
            {
                skillName = "WoodieThrowPrimary",
                skillNameToken = Woodie_PREFIX + "THROW_NAME",
                skillDescriptionToken = Woodie_PREFIX + "PUNCH_NAME",
                skillIcon = assetBundle.LoadAsset<Sprite>("SKILL Primary+Secondary png"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(ThrowIntro)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
                requiredStock = 0,
                stockToConsume = 0

            });
            Skills.AddSkillToFamily(PrimaryHolder.skillFamily, throwSkillDef);

            #region WereForms
            GenericSkill MoosePrimary = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_MOOSE_PRIMARY", "PrimaryMoose", true);
            MoosePrimary.hideInCharacterSelect = true;
            MoosePrimary.SetHideInLoadout(true);

            SteppedSkillDef MoosePunchDef = Skills.CreateSkillDef<SteppedSkillDef>(new SkillDefInfo
            {
                skillName = "WoodiePunchPrimary",
                skillNameToken = Woodie_PREFIX + "PUNCH_NAME",
                skillDescriptionToken = Woodie_PREFIX + "PUNCH_DESC",
                skillIcon = assetBundle.LoadAsset<Sprite>("moose primary png"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(PunchCombo)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
                requiredStock = 0,
                stockToConsume = 0

            });
            Skills.AddSkillToFamily(MoosePrimary.skillFamily, MoosePunchDef);

            //GenericSkill GoosePrimary = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_GOOSE_PRIMARY", "PrimaryGoose", true);
            //GoosePrimary.hideInCharacterSelect = true;
            //GoosePrimary.SetHideInLoadout(true);
            
            //GenericSkill BeaverPrimary = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_BEAVER_PRIMARY", "PrimaryBeaver", true);
            //BeaverPrimary.hideInCharacterSelect = true;
            //BeaverPrimary.SetHideInLoadout(true);
            #endregion
        }

        private void AddSecondarySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Secondary);

            SkillDef secondarySkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "WoodieSpin",
                skillNameToken = Woodie_PREFIX + "SPIN_NAME",
                skillDescriptionToken = Woodie_PREFIX + "SPIN_DESC",
                skillIcon = assetBundle.LoadAsset<Sprite>("Skill Secondary"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(Secondary)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 4f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = false,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
            });

            Skills.AddSecondarySkills(bodyPrefab, secondarySkillDef1);

            #region WereForms
            GenericSkill MooseSecondary = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_MOOSE_SECONDARY", "SecondaryMoose", true);
            MooseSecondary.hideInCharacterSelect = true;
            MooseSecondary.SetHideInLoadout(true);

            SkillDef MooseLungeDef = Skills.CreateSkillDef<SkillDef>(new SkillDefInfo
            {
                skillName = "MooseLunge",
                skillNameToken = Woodie_PREFIX + "SPIN_NAME",
                skillDescriptionToken = Woodie_PREFIX + "SPIN_DESC",
                skillIcon = assetBundle.LoadAsset<Sprite>("moose_lunge"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(LungingPunch)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 4f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = false,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
            });
            Skills.AddSkillToFamily(MooseSecondary.skillFamily, MooseLungeDef);

            //GenericSkill GooseSecondary = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_GOOSE_SECONDARY", "SecondaryGoose", true);
            //GooseSecondary.hideInCharacterSelect = true;
            //GooseSecondary.SetHideInLoadout(true);

            //GenericSkill BeaverSecondary = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_BEAVER_SECONDARY", "SecondaryBeaver", true);
            //BeaverSecondary.hideInCharacterSelect = true;
            //BeaverSecondary.SetHideInLoadout(true);
            #endregion
        }

        private void AddUtiitySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Utility);

            SkillDef RollDef = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "WoodieRoll",
                skillNameToken = Woodie_PREFIX + "ROLL_NAME",
                skillDescriptionToken = Woodie_PREFIX + "ROLL_DESC",
                keywordTokens = new string[] { "KEYWORD_AGILE" },
                skillIcon = assetBundle.LoadAsset<Sprite>("skill utility"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(Roll)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.Pain,

                baseRechargeInterval = 8f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = true,
                canceledFromSprinting = true,
                cancelSprintingOnActivation = true,
                forceSprintDuringState = false,
            });

            Skills.AddUtilitySkills(bodyPrefab, RollDef);

            #region WereForms
            GenericSkill MooseUtility = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_MOOSE_UTILITY", "UtilityMoose", true);
            MooseUtility.hideInCharacterSelect = true;
            MooseUtility.SetHideInLoadout(true);

            GenericSkill MooseAerialUtility = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_AIR_MOOSE_UTILITY", "AirUtilityMoose", true);
            MooseAerialUtility.hideInCharacterSelect = true;
            MooseAerialUtility.SetHideInLoadout(true);

            SkillDef MooseChargeDef = Skills.CreateSkillDef<SkillDef>(new SkillDefInfo
            {
                skillName = "MooseCharge",
                skillNameToken = Woodie_PREFIX + "SPIN_NAME",
                skillDescriptionToken = Woodie_PREFIX + "SPIN_DESC",
                skillIcon = assetBundle.LoadAsset<Sprite>("moose utility"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(AntlerCharge)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 6f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = false,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
            });
            Skills.AddSkillToFamily(MooseUtility.skillFamily, MooseChargeDef);

            SkillDef MooseUppercutDef = Skills.CreateSkillDef<SkillDef>(new SkillDefInfo
            {
                skillName = "MooseCharge",
                skillNameToken = Woodie_PREFIX + "SPIN_NAME",
                skillDescriptionToken = Woodie_PREFIX + "SPIN_DESC",
                skillIcon = assetBundle.LoadAsset<Sprite>("Moose In-Air Utilty"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(UpperCut)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 6f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = false,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,
            });
            Skills.AddSkillToFamily(MooseAerialUtility.skillFamily, MooseUppercutDef);

            //GenericSkill GooseUtility = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_GOOSE_UTILITY", "UtilityGoose", true);
            //GooseUtility.hideInCharacterSelect = true;
            //GooseUtility.SetHideInLoadout(true);

            //GenericSkill BeaverUtility = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "GAME_BEAVER_UTILITY", "UtilityBeaver", true);
            //BeaverUtility.hideInCharacterSelect = true;
            //BeaverUtility.SetHideInLoadout(true);
            #endregion
        }

        private void AddSpecialSkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Special);

            SkillDef specialSkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "WoodieForms",
                skillNameToken = Woodie_PREFIX + "SPECIAL_NAME",
                skillDescriptionToken = Woodie_PREFIX + "SPECIAL_DESC",
                keywordTokens = ["KEYWORD_STUNNING"],
                skillIcon = assetBundle.LoadAsset<Sprite>("skill special (1)"),

                activationState = new EntityStates.SerializableEntityStateType(typeof(ChooseForm)),
                activationStateMachineName = "Woodie",
                interruptPriority = EntityStates.InterruptPriority.Taunt,

                baseRechargeInterval = 8f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = true,
                canceledFromSprinting = true,
                cancelSprintingOnActivation = true,
                forceSprintDuringState = false,
            });

            Skills.AddSpecialSkills(bodyPrefab, specialSkillDef1);
        }
        #endregion skills

        #region skins
        public override void InitializeSkins()
        {
            ModelSkinController skinController = prefabCharacterModel.gameObject.AddComponent<ModelSkinController>();
            ChildLocator childLocator = prefabCharacterModel.GetComponent<ChildLocator>();

            CharacterModel.RendererInfo[] defaultRendererinfos = prefabCharacterModel.baseRendererInfos;

            List<SkinDef> skins = new List<SkinDef>();

            #region DefaultSkin
            //this creates a SkinDef with all default fields
            SkinDef defaultSkin = Modules.Skins.CreateSkinDef("DEFAULT_SKIN",
                assetBundle.LoadAsset<Sprite>("texMainSkin"),
                defaultRendererinfos,
                prefabCharacterModel.gameObject);

            //these are your Mesh Replacements. The order here is based on your CustomRendererInfos from earlier
                //pass in meshes as they are named in your assetbundle
            //currently not needed as with only 1 skin they will simply take the default meshes
                //uncomment this when you have another skin
            //defaultSkin.meshReplacements = Modules.Skins.getMeshReplacements(assetBundle, defaultRendererinfos,
            //    "meshWoodieSword",
            //    "meshWoodieGun",
            //    "meshWoodie");

            //add new skindef to our list of skindefs. this is what we'll be passing to the SkinController
            skins.Add(defaultSkin);
            #endregion

            //uncomment this when you have a mastery skin
            #region MasterySkin
            
            ////creating a new skindef as we did before
            //SkinDef masterySkin = Modules.Skins.CreateSkinDef(Woodie_PREFIX + "MASTERY_SKIN_NAME",
            //    assetBundle.LoadAsset<Sprite>("texMasteryAchievement"),
            //    defaultRendererinfos,
            //    prefabCharacterModel.gameObject,
            //    WoodieUnlockables.masterySkinUnlockableDef);

            ////adding the mesh replacements as above. 
            ////if you don't want to replace the mesh (for example, you only want to replace the material), pass in null so the order is preserved
            //masterySkin.meshReplacements = Modules.Skins.getMeshReplacements(assetBundle, defaultRendererinfos,
            //    "meshWoodieSwordAlt",
            //    null,//no gun mesh replacement. use same gun mesh
            //    "meshWoodieAlt");

            ////masterySkin has a new set of RendererInfos (based on default rendererinfos)
            ////you can simply access the RendererInfos' materials and set them to the new materials for your skin.
            //masterySkin.rendererInfos[0].defaultMaterial = assetBundle.LoadMaterial("matWoodieAlt");
            //masterySkin.rendererInfos[1].defaultMaterial = assetBundle.LoadMaterial("matWoodieAlt");
            //masterySkin.rendererInfos[2].defaultMaterial = assetBundle.LoadMaterial("matWoodieAlt");

            ////here's a barebones example of using gameobjectactivations that could probably be streamlined or rewritten entirely, truthfully, but it works
            //masterySkin.gameObjectActivations = new SkinDef.GameObjectActivation[]
            //{
            //    new SkinDef.GameObjectActivation
            //    {
            //        gameObject = childLocator.FindChildGameObject("GunModel"),
            //        shouldActivate = false,
            //    }
            //};
            ////simply find an object on your child locator you want to activate/deactivate and set if you want to activate/deacitvate it with this skin

            //skins.Add(masterySkin);
            
            #endregion

            skinController.skins = skins.ToArray();
        }
        #endregion skins

        public override void InitializeCharacterMaster()
        {
            WoodieAI.Init(bodyPrefab, masterName);
        }

        private void AddHooks()
        {
            R2API.RecalculateStatsAPI.GetStatCoefficients += RecalculateStatsAPI_GetStatCoefficients;
        }

        private void RecalculateStatsAPI_GetStatCoefficients(CharacterBody sender, R2API.RecalculateStatsAPI.StatHookEventArgs args)
        {
            if (sender.HasBuff(WoodieBuffs.woodieMoveLimit))
            {
                args.armorAdd += 150f;
            }
        }
    }
}