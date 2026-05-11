using WoodieMod.Survivors.Woodie.Achievements;
using RoR2;
using UnityEngine;

namespace WoodieMod.Survivors.Woodie
{
    public static class WoodieUnlockables
    {
        public static UnlockableDef characterUnlockableDef = null;
        public static UnlockableDef masterySkinUnlockableDef = null;

        public static void Init()
        {
            /*masterySkinUnlockableDef = Modules.Content.CreateAndAddUnlockbleDef(
                WoodieMasteryAchievement.unlockableIdentifier,
                Modules.Tokens.GetAchievementNameToken(WoodieMasteryAchievement.identifier),
                WoodieSurvivor.instance.assetBundle.LoadAsset<Sprite>("texMasteryAchievement"));*/
        }
    }
}
