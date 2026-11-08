using BlueprintCore.Blueprints.Configurators.Classes.Selection;
using BlueprintCore.Blueprints.CustomConfigurators.Classes.Spells;
using BlueprintCore.Blueprints.References;
using BlueprintCore.Utils;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.UnitLogic.Abilities.Blueprints;

namespace DragonLibrary.Utils;

public class SpellHelpers
{
    
    private static readonly List<Blueprint<BlueprintReference<BlueprintParametrizedFeature>>> SpellSpecializations =
    [
        ParametrizedFeatureRefs.SpellSpecializationFirst,
        ParametrizedFeatureRefs.SpellSpecialization1,
        ParametrizedFeatureRefs.SpellSpecialization2,
        ParametrizedFeatureRefs.SpellSpecialization3,
        ParametrizedFeatureRefs.SpellSpecialization4,
        ParametrizedFeatureRefs.SpellSpecialization5,
        ParametrizedFeatureRefs.SpellSpecialization6,
        ParametrizedFeatureRefs.SpellSpecialization7,
        ParametrizedFeatureRefs.SpellSpecialization8,
        ParametrizedFeatureRefs.SpellSpecialization9,
        ParametrizedFeatureRefs.SpellSpecialization10,
        ParametrizedFeatureRefs.SpellSpecialization11,
        ParametrizedFeatureRefs.SpellSpecialization12,
        ParametrizedFeatureRefs.SpellSpecialization13,
        ParametrizedFeatureRefs.SpellSpecialization14,
        ParametrizedFeatureRefs.SpellSpecialization15,
        ParametrizedFeatureRefs.SpellSpecialization16,
        ParametrizedFeatureRefs.SpellSpecialization17,
        ParametrizedFeatureRefs.SpellSpecialization18,
        ParametrizedFeatureRefs.SpellSpecialization19,
        ParametrizedFeatureRefs.SpellSpecialization20
    ];
    
    internal static void AddToSpellSpecialization(BlueprintAbility spell)
    {
        foreach (var selection in SpellSpecializations)
            AddToParametrizedFeature(spell, selection);
    }
    internal static void AddToSpellSpecialization(Blueprint<BlueprintReference<BlueprintAbility>> spell)
    {
        foreach (var selection in SpellSpecializations)
            AddToParametrizedFeature(spell.Reference.Get(), selection);
    }

    private static void AddToParametrizedFeature(
        BlueprintAbility spell, Blueprint<BlueprintReference<BlueprintParametrizedFeature>> feature)
    {
        ParametrizedFeatureConfigurator.For(feature)
            .AddToBlueprintParameterVariants(spell.ToReference<AnyBlueprintReference>())
            .Configure();
    }
    private static readonly Blueprint<BlueprintReference<BlueprintSpellList>>[] thass = [
        SpellListRefs.ThassilonianTransmutationSpellList, SpellListRefs.ThassilonianAbjurationSpellList,
        SpellListRefs.ThassilonianConjurationSpellList, SpellListRefs.ThassilonianEnchantmentSpellList,
        SpellListRefs.ThassilonianEvocationSpellList, SpellListRefs.ThassilonianIllusionSpellList,
        SpellListRefs.ThassilonianNecromancySpellList
    ];

    public static void AddToThassilonian(BlueprintAbility spell, int level)
    {
        var x = new SpellLevelList(level);
        x.m_Spells.Add(spell.ToReference<BlueprintAbilityReference>());
        foreach (var thas in thass)
            SpellListConfigurator.For(thas)
                .AddToSpellsByLevel(x)
                .Configure();
    }

    public static void AddToThassilonian(Blueprint<BlueprintReference<BlueprintAbility>> spell, int level)
    {
        var x = new SpellLevelList(level);
        x.m_Spells.Add(spell.Reference.Get().ToReference<BlueprintAbilityReference>());
        foreach (var thas in thass)
            SpellListConfigurator.For(thas)
                .AddToSpellsByLevel(x)
                .Configure();
    }
}