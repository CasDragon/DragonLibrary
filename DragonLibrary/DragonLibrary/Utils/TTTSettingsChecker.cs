namespace DragonLibrary.Utils
{
    public class TTTSettingChecker
    {
        public static bool CheckSpellsFixes(string key)
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.Fixes.Spells.IsEnabled(key);
        }
        public static bool CheckFighterAdvancedWeaponTraining(string key)
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.AddedContent.FighterAdvancedWeaponTraining.IsEnabled(key);
        }
        public static bool CheckFighterAdvancedArmorTraining(string key)
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.AddedContent.FighterAdvancedArmorTraining.IsEnabled(key);
        }
        public static bool CheckFighterAdvancedWeaponTrainingEnabled()
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.Fixes.Fighter.Base.IsEnabled("AdvancedWeaponTraining");
        }
        public static bool CheckFighterAdvancedArmorTrainingEnabled()
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.Fixes.Fighter.Base.IsEnabled("AdvancedArmorTraining");
        }
    }
}
