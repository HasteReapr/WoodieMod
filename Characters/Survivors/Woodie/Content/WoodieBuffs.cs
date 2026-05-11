using RoR2;
using UnityEngine;

namespace WoodieMod.Survivors.Woodie
{
    public static class WoodieBuffs
    {
        // armor buff gained during roll
        public static BuffDef woodieMoveLimit;
        public static void Init(AssetBundle assetBundle)
        {
            woodieMoveLimit = Modules.Content.CreateAndAddBuff("WoodieTurretBuff",
                LegacyResourcesAPI.Load<BuffDef>("BuffDefs/HiddenInvincibility").iconSprite,
                Color.yellow,
                false,
                false);
        }
    }
}
