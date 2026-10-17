using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.PubSubSystem;
using Kingmaker.RuleSystem;
using Kingmaker.RuleSystem.Rules.Damage;
using Kingmaker.UnitLogic;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.UnitLogic.Buffs.Blueprints;
using Kingmaker.UnitLogic.Mechanics;
using UnityEngine;

namespace DragonLibrary.NewComponents;

[AllowMultipleComponents]
[AllowedOn(typeof(BlueprintFeature), false)]
[AllowedOn(typeof(BlueprintBuff), false)]
[AllowedOn(typeof(BlueprintUnitFact), false)]
[AllowedOn(typeof(BlueprintUnit), false)]
[TypeId("D16B478D-71A3-4BA3-B4DE-3CD32E7381B4")]
[Serializable]
public class ContextIncreaseSpellDamage : UnitFactComponentDelegate, IInitiatorRulebookHandler<RuleCalculateDamage>, IRulebookHandler<RuleCalculateDamage>, ISubscriber, IInitiatorRulebookSubscriber
{
    [SerializeField]
    public bool SpellsOnly = true;
    [SerializeField]
    public ContextValue Value;
    [SerializeField]
    public bool OnlyFirstDamage;
    

    public void OnEventAboutToTrigger(RuleCalculateDamage evt)
    {
        MechanicsContext context = evt.Reason.Context;
        if (context?.SourceAbility == null ||  (!context.SourceAbility.IsSpell && SpellsOnly) 
            || context.SourceAbility.Type == AbilityType.Physical) return;
        
        foreach (BaseDamage item in evt.DamageBundle)
        {
            if (item.Precision) continue;
            DiceFormula modifiedValue = item.Dice.ModifiedValue;
            int bonus = Value.Calculate(context) * modifiedValue.Rolls;
            item.AddModifier(bonus, Fact);
            if (OnlyFirstDamage) break;
        }
    }

    public void OnEventDidTrigger(RuleCalculateDamage evt)
    {
    }
}