namespace DragonLibrary.Utils
{
    public class TTTSettingChecker
    {
        public static bool CheckSpellsFixes(string key)
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.Fixes.Spells.IsEnabled(key) && 
                   !TabletopTweaks.Base.Main.TTTContext.Fixes.Spells.DisableAll;
        }
        public static bool CheckFighterAdvancedWeaponTraining(string key)
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.AddedContent.FighterAdvancedWeaponTraining.IsEnabled(key) 
                   && !TabletopTweaks.Base.Main.TTTContext.AddedContent.FighterAdvancedWeaponTraining.DisableAll;
        }
        public static bool CheckFighterAdvancedArmorTraining(string key)
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.AddedContent.FighterAdvancedArmorTraining.IsEnabled(key) &&
                   !TabletopTweaks.Base.Main.TTTContext.AddedContent.FighterAdvancedArmorTraining.DisableAll;
        }
        public static bool CheckFighterAdvancedWeaponTrainingEnabled()
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.Fixes.Fighter.Base.IsEnabled("AdvancedWeaponTraining") 
                   && !TabletopTweaks.Base.Main.TTTContext.Fixes.Fighter.Base.DisableAll;
        }
        public static bool CheckFighterAdvancedArmorTrainingEnabled()
        {
            if (!ModCompat.tttbase) return false;
            return TabletopTweaks.Base.Main.TTTContext.Fixes.Fighter.Base.IsEnabled("AdvancedArmorTraining") 
                   && !TabletopTweaks.Base.Main.TTTContext.Fixes.Fighter.Base.DisableAll;
        }
    }
}
