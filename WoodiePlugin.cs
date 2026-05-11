using BepInEx;
using WoodieMod.Survivors.Woodie;
using R2API.Utils;
using RoR2;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;

[module: UnverifiableCode]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

namespace WoodieMod
{
    //[BepInDependency("com.rune580.riskofoptions", BepInDependency.DependencyFlags.SoftDependency)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
    [BepInPlugin(MODUID, MODNAME, MODVERSION)]
    public class WoodiePlugin : BaseUnityPlugin
    {
        public const string MODUID = "com.HasteReapr.WoodieMod";
        public const string MODNAME = "WoodieMod";
        public const string MODVERSION = "0.0.1";

        public const string DEVELOPER_PREFIX = "HASTEREAPR";

        public static WoodiePlugin instance;

        void Awake()
        {
            instance = this;

            Log.Init(Logger);

            Modules.Language.Init();

            new WoodieSurvivor().Initialize();

            new Modules.ContentPacks().Initialize();

            Hook();
        }

        private void Hook()
        {
            On.RoR2.CharacterBody.RecalculateStats += CharacterBody_RecalculateStats;
        }

        private void CharacterBody_RecalculateStats(On.RoR2.CharacterBody.orig_RecalculateStats orig, CharacterBody self)
        {
            if (self)
            {
                if (self.HasBuff(WoodieBuffs.woodieMoveLimit))
                {
                    self.moveSpeed = 8;
                    
                }
            }
            orig(self);
        }
    }
}
