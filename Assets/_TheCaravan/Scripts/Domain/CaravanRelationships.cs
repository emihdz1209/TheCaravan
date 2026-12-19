using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public sealed class CaravanLoyaltyRules
{
    public int good = 4, incredible = 2, villains = 5;
}

// A snapshot of a single identity, regardless of which visual profile appeared.
public sealed class CaravanRelationship
{
    public CaravanCharacter Character { get; }
    public CaravanSettlement Last { get; }
    public int Visits { get; }
    public int Good { get; }
    public int Incredible { get; }
    public bool Lost { get; }
    public bool Satisfied => !Lost && Good + Incredible > 0;
    public bool Loyal { get; }

    internal CaravanRelationship(CaravanCharacter character, IEnumerable<CaravanSettlement> history, CaravanLoyaltyRules rules)
    {
        Character = character;
        foreach (var visit in history)
        {
            Visits++;
            Last = visit;
            switch (visit.grade)
            {
                case CaravanServiceGrade.Good: Good++; break;
                case CaravanServiceGrade.Incredible: Incredible++; break;
                case CaravanServiceGrade.Poor:
                case CaravanServiceGrade.Refused: Lost = true; break;
            }
        }
        Loyal = !Lost && (Good >= rules.good || Incredible >= rules.incredible);
    }
}

// Receipts are the persistent history. No second copy of the counts can drift on Continue.
public sealed class CaravanRelationships
{
    readonly CaravanCampaign campaign;
    readonly CaravanSave state;

    public CaravanRelationships(CaravanCampaign campaign, CaravanSave state)
    {
        this.campaign = campaign;
        this.state = state;
    }

    public CaravanRelationship For(string id)
    {
        var person = campaign.Character(id);
        return person.kind == "lore"
            ? new CaravanRelationship(person, state.settlements.Where(s => s.characterId == id), campaign.Loyalty)
            : null;
    }

    public IEnumerable<CaravanRelationship> Met => state.settlements
        .GroupBy(s => s.characterId).Where(group => campaign.Character(group.Key).kind == "lore")
        .Select(group => new CaravanRelationship(campaign.Character(group.Key), group, campaign.Loyalty));
    public int LoyalVillains => Met.Count(bond => bond.Character.villain && bond.Loyal);
    public bool DarkReputation => LoyalVillains >= campaign.Loyalty.villains;

    bool Satisfied(string id) => For(id).Satisfied;

    public bool CanVisit(string id)
    {
        var bond = For(id);
        if (bond == null) return true;
        var required = bond.Character.requiresSatisfied;
        return !bond.Lost && (required == null || required.All(Satisfied));
    }

    public bool Matches(CaravanCondition rule)
    {
        if (rule == null) return true;
        return (rule.all == null || rule.all.All(state.flags.Contains)) &&
            (rule.none == null || !rule.none.Any(state.flags.Contains)) &&
            (rule.satisfied == null || rule.satisfied.All(Satisfied)) &&
            (rule.loyal == null || rule.loyal.All(id => For(id).Loyal)) &&
            (rule.lost == null || rule.lost.All(id => For(id).Lost)) &&
            (string.IsNullOrEmpty(rule.reputation) || rule.reputation == (DarkReputation ? "dark" : "normal"));
    }
}
