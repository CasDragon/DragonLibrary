using System.Reflection;
using HarmonyLib;
using Kingmaker.Localization;
using Kingmaker.Localization.Shared;
using Newtonsoft.Json;
using UnityModManagerNet;

namespace DragonLibrary.Utils
{
    [AttributeUsage(AttributeTargets.Field)]
    public class DragonLocalizedString(string key, string eNvalue, bool template = false, string cNvalue = "", bool autoTemplate = true)
        : Attribute
    {
        public string Key => key;

        public string English => eNvalue;

        public string Chinese => cNvalue;

        public bool Template => template;
        
        public bool AutoTemplate => autoTemplate;
    }

    [HarmonyPatch]
    public static class LocalizedStringHelper
    {
        [DragonLocalizedString(disabledcontentstring, "Disabled Content")]
        public const string disabledcontentstring = "dragonlibrary.disabled";

        public static void CreateLocalizationFile(string path, UnityModManager.ModEntry entry)
        {
            var fields = entry.Assembly.GetTypes()
                .SelectMany(t => t.GetFields(BindingFlags.NonPublic | BindingFlags.Static))
                .Where(t => t.GetCustomAttribute<DragonLocalizedString>() is not null);
            List<LocString> locales = [];
            if (File.Exists(Path.Combine(path, "LocalizedStrings.json")))
            {
                var x = File.ReadAllText(Path.Combine(path, "LocalizedStrings.json"));
                var old = JsonConvert.DeserializeObject<List<LocString>>(x);
                locales = old.GroupBy(y => y.Key).Select(y => y.First()).ToList();
            }
            foreach (var field in fields)
            {
                var str = field.GetCustomAttribute<DragonLocalizedString>();
                if (locales.All(l => l.Key != str.Key))
                {
                    locales.Add(new LocString()
                    {
                        Key = str.Key,
                        ProcessTemplates = str.Template,
                        AutoTemplate = str.AutoTemplate,
                        enGB = str.English,
                        zhCN = str.Chinese,
                        
                    });
                }
            }
            string json = JsonConvert.SerializeObject(locales.ToArray(), Formatting.Indented);
            File.WriteAllText(path: Path.Combine(path, "LocalizedStrings.json"), json);
        }

        public static string GetModFolderPath(UnityModManager.ModEntry entry)
        {
            return new FileInfo(entry.Assembly.Location).Directory!.FullName;
        }

        private class LocString
        {
            public string Key;
            public bool ProcessTemplates;
            public bool AutoTemplate = true;
            public string enGB;
            public string zhCN;

        }
        
        public static List<(string key, string value, Locale lang)> ReplacementDict = [];

        public static void ReplaceString(string key, string newValue, string lang = "enGB")
        {
            if (Enum.TryParse<Locale>(lang, out var locale))
                ReplacementDict.Add(new ValueTuple<string, string, Locale>(key, newValue, locale));
            else
            {
                Main.Log.Log($"Couldn't add new value to {key} in {lang} because it wasn't parsed correctly");
            }
        }
        public static void ReplaceString(string key, string newValue, Locale lang = Locale.enGB)
        {
            ReplacementDict.Add(new ValueTuple<string, string, Locale>(key, newValue, lang));
        }

        [HarmonyPatch(typeof(LocalizationManager), nameof(LocalizationManager.OnLocaleChanged))]
        [HarmonyPostfix]
        public static void AfterLocaleChange(LocalizationManager __instance)
        {
            if (LocalizationManager.CurrentLocale == Locale.Sound || !ReplacementDict.Any()) return;
            foreach (var item in ReplacementDict)
            {
                if (LocalizationManager.CurrentLocale != item.lang) continue;
                LocalizationManager.CurrentPack!.m_Strings.TryGetValue(item.key, out var value);
                if (value.Text == null) continue;
                LocalizationManager.CurrentPack!.m_Strings[item.key] = new LocalizationPack.StringEntry()
                    { Text = item.value };
            }
        }
    }
}
