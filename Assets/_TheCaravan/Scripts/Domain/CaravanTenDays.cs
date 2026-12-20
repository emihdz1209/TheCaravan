using System;
using System.Linq;

[Serializable]
public sealed class CaravanDayPlan
{
    public string resource;
    public string[] roster;
}

[Serializable]
public sealed class CaravanEnding
{
    public string id, title, body;
    public int stars;
}

// The release calendar owns the order and final fork. Demo campaigns have no calendar.
[Serializable]
public sealed class CaravanTenDays
{
    public int poorLimit, debt;
    public CaravanDayPlan[] days;
    public CaravanDayPlan darkFinale;
    public CaravanEnding[] endings;

    public CaravanDay[] Bind(Func<string, CaravanDay> read)
    {
        if (days == null || days.Length != 10 || darkFinale == null)
            throw new ArgumentException("Supply ten days and the alternate final day.");
        return days.Append(darkFinale).Select(plan =>
        {
            if (plan == null || string.IsNullOrWhiteSpace(plan.resource))
                throw new ArgumentException("Missing day resource in calendar.");
            return read(plan.resource);
        }).ToArray();
    }

    internal void Validate(CaravanDay[] schedule)
    {
        if (poorLimit < 0 || debt <= 0 || days?.Length != 10 || darkFinale == null || schedule.Length != 11)
            throw new ArgumentException("Incomplete ten-day calendar or invalid ending thresholds.");
        for (int i = 0; i < schedule.Length; i++)
        {
            var plan = i == 10 ? darkFinale : days[i];
            if (schedule[i].number != Math.Min(10, i + 1) || plan?.roster == null ||
                !plan.roster.SequenceEqual(schedule[i].customers.Select(v => v.characterId)))
                throw new ArgumentException("Day number or scheduled cast differs from the plan for " + plan?.resource);
        }

        var ids = new[] { "scammer", "tramp", "dark-magician", "magician" };
        if (endings?.Length != ids.Length || endings.Any(e => e == null))
            throw new ArgumentException("Supply all four endings.");
        for (int stars = 0; stars < ids.Length; stars++)
        {
            var ending = Ending(ids[stars]);
            if (ending == null || ending.stars != stars || string.IsNullOrWhiteSpace(ending.title) ||
                string.IsNullOrWhiteSpace(ending.body))
                throw new ArgumentException("Incomplete ending or incorrect stars for " + ids[stars]);
        }
    }

    public CaravanEnding Ending(string id) => endings.FirstOrDefault(e => e.id == id);

    public bool Arrested(CaravanSave state) =>
        state.settlements.Count(s => s.grade == CaravanServiceGrade.Poor) > poorLimit;

    // Evaluate once at settlement. The saved ending remains fixed after the bank takes its payment.
    internal CaravanEnding Resolve(CaravanSave state, CaravanRelationships relationships) =>
        Ending(Arrested(state) ? "scammer" : state.gold < debt ? "tramp" :
            relationships.DarkReputation ? "dark-magician" : "magician");
}
