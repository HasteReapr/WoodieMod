using WoodieMod.Survivors.Woodie.Moose.SkillStates;
using WoodieMod.Survivors.Woodie.SkillStates;
using WoodieMod.Woodie.Components;
using WoodieMod.Woodie.SkillStates;

namespace WoodieMod.Survivors.Woodie
{
    public static class WoodieStates
    {
        public static void Init()
        {
            Modules.Content.AddEntityState(typeof(WoodieMain));

            Modules.Content.AddEntityState(typeof(Primary));
            Modules.Content.AddEntityState(typeof(ThrowIntro));
            Modules.Content.AddEntityState(typeof(ThrowRelease));

            Modules.Content.AddEntityState(typeof(Secondary));
            Modules.Content.AddEntityState(typeof(Roll));
            Modules.Content.AddEntityState(typeof(ChooseForm));

            Modules.Content.AddEntityState(typeof(PunchCombo));
            Modules.Content.AddEntityState(typeof(LungingPunch));
            Modules.Content.AddEntityState(typeof(AntlerCharge));
            Modules.Content.AddEntityState(typeof(UpperCut));
        }
    }
}
