using RoR2;
using WoodieMod.Modules.Achievements;

namespace WoodieMod.Survivors.Woodie.Achievements
{
    //automatically creates language tokens "ACHIEVMENT_{identifier.ToUpper()}_NAME" and "ACHIEVMENT_{identifier.ToUpper()}_DESCRIPTION" 
    [RegisterAchievement(identifier, unlockableIdentifier, null, 10, null)]
    public class WoodieMasteryAchievement : BaseMasteryAchievement
    {
        public const string identifier = WoodieSurvivor.Woodie_PREFIX + "masteryAchievement";
        public const string unlockableIdentifier = WoodieSurvivor.Woodie_PREFIX + "masteryUnlockable";

        public override string RequiredCharacterBody => WoodieSurvivor.instance.bodyName;

        //difficulty coeff 3 is monsoon. 3.5 is typhoon for grandmastery skins
        public override float RequiredDifficultyCoefficient => 3;
    }
}