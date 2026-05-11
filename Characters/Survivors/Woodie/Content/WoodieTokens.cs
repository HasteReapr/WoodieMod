using System;
using WoodieMod.Modules;
using WoodieMod.Survivors.Woodie.Achievements;

namespace WoodieMod.Survivors.Woodie
{
    public static class WoodieTokens
    {
        public static void Init()
        {
            AddWoodieTokens();

            ////uncomment this to spit out a lanuage file with all the above tokens that people can translate
            ////make sure you set Language.usingLanguageFolder and printingEnabled to true
            //Language.PrintOutput("Woodie.txt");
            ////refer to guide on how to build and distribute your mod with the proper folders
        }

        public static void AddWoodieTokens()
        {
            string prefix = WoodieSurvivor.Woodie_PREFIX;

            string desc = "Woodie is a cursed lumberjack who uses his various were-forms to fight in combat.<color=#CCD3E0>" + Environment.NewLine + Environment.NewLine
             + "< ! > Volcanic Viper!" + Environment.NewLine + Environment.NewLine;

            string outro = "..and so he left, searching for a new identity.";
            string outroFailure = "..and so he vanished, forever a blank slate.";

            Language.Add(prefix + "NAME", "Woodie");
            Language.Add(prefix + "DESCRIPTION", desc);
            Language.Add(prefix + "SUBTITLE", "The Accursed Lumberjack");
            Language.Add(prefix + "LORE", "sample lore");
            Language.Add(prefix + "OUTRO_FLAVOR", outro);
            Language.Add(prefix + "OUTRO_FAILURE", outroFailure);


            Language.Add("KEYWORD_ATTACKSPEED", "Items affecting attack speed instead increase damage.");
            Language.Add("KEYWORD_MOVESPEED", "Items affecting move speed instead increase armor.");

            #region Skins
            Language.Add(prefix + "MASTERY_SKIN_NAME", "Alternate");
            #endregion

            #region Passive
            Language.Add(prefix + "PASSIVE_NAME", "The Accursed Lumberjack");
            Language.Add(prefix + "PASSIVE_DESCRIPTION", "The Accursed Lumberjack Woodie has different Were-Forms he can use.");
            #endregion

            #region Primary
            Language.Add(prefix + "PUNCH_NAME", "Lucy the Axe");
            Language.Add(prefix + "PUNCH_DESC", Tokens.agilePrefix + $"Woodie swings his trusty axe Lucy for <style=cIsDamage>{100f * WoodieStaticValues.axeCoef}% damage</style>.");
            Language.Add(prefix + "THROW_NAME", "Long Arm");
            #endregion

            #region Secondary
            Language.Add(prefix + "SPIN_NAME", "Roundabout Slash");
            Language.Add(prefix + "SPIN_DESC", $"Woodie winds up then spins around dealing <style=cIsDamage>{100f * WoodieStaticValues.spinCoef}% damage</style> in a large area.");
            #endregion

            #region Utility
            Language.Add(prefix + "ROLL_NAME", "Dodge Roll");
            Language.Add(prefix + "ROLL_DESC", $"Woodie does a quick dodge roll.");
            #endregion

            #region Special
            Language.Add(prefix + "SPECIAL_NAME", "Wereform Transformations");
            Language.Add(prefix + "SPECIAL_DESC", $"Open a menu to choose what Were-Form to take. Each form has it's own meter that generates based on certain actions.");
            #endregion

            #region Achievements
            Language.Add(Tokens.GetAchievementNameToken(WoodieMasteryAchievement.identifier), "Woodie: Mastery");
            Language.Add(Tokens.GetAchievementDescriptionToken(WoodieMasteryAchievement.identifier), "As Woodie, beat the game or obliterate on Monsoon.");
            #endregion
        }
    }
}
