using WoodieMod.Survivors.Woodie.SkillStates;
using WoodieMod.Woodie.SkillStates;

namespace WoodieMod.Survivors.Woodie
{
    public static class WoodieStates
    {
        public static void Init()
        {
            Modules.Content.AddEntityState(typeof(Primary));
            Modules.Content.AddEntityState(typeof(ThrowIntro));
            Modules.Content.AddEntityState(typeof(ThrowRelease));

            Modules.Content.AddEntityState(typeof(Secondary));
            Modules.Content.AddEntityState(typeof(Roll));
            Modules.Content.AddEntityState(typeof(ChooseForm));
        }
    }
}
