using EntityStates;
using RoR2;
using RoR2.HudOverlay;
using RoR2.UI;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using WoodieMod.Modules;
using WoodieMod.Survivors.Woodie;

namespace WoodieMod.Woodie.Components
{
    public enum CurrentWereform
    {
        None,
        Moose,
        Goose,
        Beaver
    }

    internal class WoodieMain : GenericCharacterMain
    {
        public WoodieComponent woodieComp;
        public bool overrideCharge = false;

        public override void OnEnter()
        {
            base.OnEnter();

            woodieComp = GetComponent<WoodieComponent>();
            overrideCharge = false;
        }

        public override void ProcessJump()
        {
            base.ProcessJump();
            if (woodieComp.currentForm == CurrentWereform.Moose && !isGrounded && !overrideCharge)
            {
                overrideCharge = true;
                skillLocator.utility = skillLocator.FindSkill("GAME_AIR_MOOSE_UTILITY");
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if(woodieComp.currentForm == CurrentWereform.Moose && overrideCharge)
            {
                if (characterMotor.isGrounded)
                {
                    overrideCharge = false;
                    skillLocator.utility = skillLocator.FindSkill("GAME_MOOSE_UTILITY");
                }
            }
        }
    }

    internal class WoodieComponent : NetworkBehaviour
    {
        [SerializeField]
        [Header("UI")]
        public GameObject overlayPrefab;

        [SerializeField]
        public string overlayChildLocatorEntry = "CrosshairExtras";

        public CurrentWereform currentForm;

        private const float MAX_METER = 100;

        private float _wereMeter;
        private float _prevWereMeter;

        public OverlayController overlayController;
        private HGTextMeshProUGUI uiTensionPerc;
        private ChildLocator overlayInstanceChildLocator;
        private List<ImageFillController> fillUIList = new List<ImageFillController>();

        public OverrideSkillDef WoodieSkills;
        public OverrideSkillDef MooseSkills;
        public OverrideSkillDef GooseSkills;
        public OverrideSkillDef BeaverSkills;

        public bool SetSkills = false;

        private SkillLocator locator;

        private void OnEnable()
        {
            overlayPrefab = WoodieAssets.WereMeters;
            //overlayPrefab.SetActive(false);
            overlayController = HudOverlayManager.AddOverlay(gameObject, new OverlayCreationParams
            {
                prefab = overlayPrefab,
                childLocatorEntry = overlayChildLocatorEntry
            });
            overlayController.onInstanceAdded += OverlayController_onInstanceAdded;
            overlayController.onInstanceRemove += OverlayController_onInstanceRemove;

            overlayController.active = false;

            currentForm = CurrentWereform.None;
        }

        private void OnDisable()
        {
            
        }

        private void OverlayController_onInstanceRemove(OverlayController arg1, GameObject arg2)
        {
            fillUIList.Remove(arg2.GetComponent<ImageFillController>());
        }

        private void OverlayController_onInstanceAdded(OverlayController arg1, GameObject arg2)
        {
            fillUIList.Add(arg2.GetComponent<ImageFillController>());
            overlayInstanceChildLocator = arg2.GetComponent<ChildLocator>();
            uiTensionPerc = arg2.GetComponentInChildren<HGTextMeshProUGUI>();
        }

        private void OnEnter()
        {
            locator = GetComponent<SkillLocator>();
        }

        private void FixedUpdate()
        {
            //float num = (this.charBody.outOfCombat ? this.tensionGainedPerSecond : this.tensionGainedPerSecondInCombat);
            //UpdateUI();

            //int mult = (int)  .skillLocator.secondary.maxStock - 1; ;

            //Check increase in stock and increase tension based on the things like backup mag, hardlight, and the void thing.
            //ADDITIONAL_TENSION = BadguyStaticValues.tensionPerStock * mult;
        }

        private void UpdateUI()
        {
            //foreach (ImageFillController imageFillCTRL in fillUIList)
            //{
            //    imageFillCTRL.SetTValue(this.meter / MAX_METER);
            //}
            if (uiTensionPerc)
            {
                StringBuilder stringBuilder = HG.StringBuilderPool.RentStringBuilder();
                //We always divide by the base 100 so when increasing tension past the default max will show as like 120%
                stringBuilder.AppendInt(Mathf.FloorToInt(meter / 100), 1U, 3U).Append("%");
                this.uiTensionPerc.SetText(stringBuilder);
                HG.StringBuilderPool.ReturnStringBuilder(stringBuilder);
            }
            if (this.overlayInstanceChildLocator)
            {
                //this.overlayInstanceChildLocator.FindChild("RomanCancelThreshold").rotation = Quaternion.Euler(0, 0, -360 * tensionFraction);
            }
        }

        /// <summary>
        /// Automatically calculates the UI state and toggles it. Can be set to manually override it and explicitly set
        /// </summary>
        public void ToggleUI(bool? toggle = null)
        {
            if (toggle != null)
            {
                overlayPrefab.SetActive(toggle.Value);
            }
            else
                overlayPrefab.SetActive(!overlayPrefab.activeSelf);
        }

        [Server]
        public void AddMeter(float amount)
        {
            if (!NetworkServer.active)
            {
                Debug.LogWarning("[Server] function 'System.Void BadguyMod.BadguyTensionController::AddTension(System.Single)' called on client.");
                return;
            }
            this.Network_tension = Mathf.Clamp(this.meter + amount, 0, MAX_METER);
        }

        [Command]
        public void CmdAddMeter(float amount)
        {
            AddMeter(amount);
        }

        public float Network_tension
        {
            get
            {
                return this._wereMeter;
            }
            [param: In]
            set
            {
                if (NetworkServer.localClientActive && !base.syncVarHookGuard)
                {
                    base.syncVarHookGuard = true;

                    base.syncVarHookGuard = false;
                }
                base.SetSyncVar<float>(value, ref this._wereMeter, 1U);
            }
        }

        public float meter
        {
            get
            {
                return this._wereMeter;
            }
        }

        public float meterFraction
        {
            get
            {
                return this._wereMeter / MAX_METER;
            }
        }

        public float meterPercent
        {
            get
            {
                return this.meterFraction * 100;
            }
        }
    }
}
