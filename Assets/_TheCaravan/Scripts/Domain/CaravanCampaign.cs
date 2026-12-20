using System;
using System.Collections.Generic;
using System.Linq;

// Definitions are shared by all journeys. Player choices live exclusively in CaravanSave.
public sealed class CaravanCampaign
{
    readonly Dictionary<string, CaravanEncounter> templates = new Dictionary<string, CaravanEncounter>();
    public CaravanRegistry Registry { get; }
    public CaravanLoyaltyRules Loyalty { get; }
    public IReadOnlyCollection<CaravanEncounter> RegularOrders => templates.Values;
    readonly Dictionary<string, CaravanDay> days = new Dictionary<string, CaravanDay>();
    public CaravanRecipes Recipes { get; }
    public CaravanDay FirstDay { get; }
    public CaravanTenDays Story { get; }
    readonly CaravanDay[] calendar;

    public CaravanCampaign(CaravanCatalog catalog, CaravanRegistry registry, CaravanDay[] schedule,
        IEnumerable<CaravanEncounter> regularOrders, CaravanLoyaltyRules loyalty = null, CaravanTenDays story = null)
    {
        Recipes = new CaravanRecipes(catalog);
        Registry = registry ?? throw new ArgumentNullException(nameof(registry));
        Loyalty = loyalty ?? new CaravanLoyaltyRules();
        if (Loyalty.good < 1 || Loyalty.incredible < 1 || Loyalty.villains < 1)
            throw new ArgumentException("Loyalty thresholds must be positive.");
        if (schedule == null || schedule.Length == 0)
            throw new ArgumentException("A campaign needs characters and an opening day.");

        foreach (var order in regularOrders)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.id) || !templates.TryAdd(order.id, order))
                throw new ArgumentException("Missing or duplicate regular order: " + order?.id);
            ValidateVisit(order);
            if (Character(order.characterId).kind != "regular" || order.price != 25 || order.tip != 0 ||
                order.fine != 0 || !CaravanCondition.Unconditional(order.when) || order.consequences?.Length > 0)
                throw new ArgumentException("Regular orders need a regular character, 25 gold and no story effects: " + order.id);
        }

        foreach (var day in schedule)
        {
            if (day == null || string.IsNullOrWhiteSpace(day.id) || !days.TryAdd(day.id, day))
                throw new ArgumentException("Missing or duplicate day: " + day?.id);
            ValidateDay(day);
        }
        FirstDay = schedule[0];
        story?.Validate(schedule);
        Story = story;
        calendar = schedule;
    }

    // Both final days have number 10 and distinct stable IDs. Only choose on leaving Day 9.
    internal CaravanDay NextDay(int current, bool dark) =>
        calendar[current == 9 && dark ? 10 : current];

    public CaravanCharacter Character(string id) => Registry.Character(id);
    public CaravanDay Day(string id) => id != null && days.TryGetValue(id, out var day) ? day : null;

    public CaravanSave Begin(Random random = null)
    {
        var state = new CaravanSave {
            dayId = FirstDay.id, visitId = FirstDay.customers[0].id, gold = FirstDay.startingGold,
            fullCampaign = Story != null
        };
        random ??= new Random();
        foreach (var day in days.Values) day.regularPool?.Draw(day.id, state, random, templates);
        foreach (var material in Recipes.Materials)
            state.inventory.Add(new CaravanStock { name = material.name, quantity = FirstDay.startingStock });
        return state;
    }

    public CaravanEncounter[] Schedule(CaravanDay day, CaravanSave state)
    {
        if (state.regularVisits.Count == 0) return day.customers;
        var ids = new HashSet<string>(day.customers.Select(c => c.id));
        var slots = new Dictionary<string, List<CaravanEncounter>>();
        foreach (var item in state.regularVisits)
        {
            if (item == null || Day(item.dayId) == null) throw new ArgumentException("Invalid regular visit day");
            if (item.dayId != day.id) continue;
            if (day.Visit(item.afterVisit) == null || string.IsNullOrEmpty(item.orderId) ||
                !templates.TryGetValue(item.orderId, out var template) || string.IsNullOrEmpty(item.visitId) ||
                !item.visitId.StartsWith("regular-", StringComparison.Ordinal) || !ids.Add(item.visitId))
                throw new ArgumentException("Invalid saved regular visit: " + item.visitId);
            if (!slots.TryGetValue(item.afterVisit, out var group))
                slots.Add(item.afterVisit, group = new List<CaravanEncounter>());
            group.Add(template.ForVisit(item.visitId));
        }
        var result = new List<CaravanEncounter>();
        foreach (var visit in day.customers)
        {
            result.Add(visit);
            if (slots.TryGetValue(visit.id, out var group)) result.AddRange(group);
        }
        return result.ToArray();
    }

    void ValidateDay(CaravanDay day)
    {
        if (day.customers == null || day.customers.Length == 0 || day.timeLimit <= 0 ||
            day.startingStock < 0 || day.restockPrice < 0 || day.number < 1)
            throw new ArgumentException("Invalid schedule or shop settings: " + day.id);
        var visits = new HashSet<string>();
        foreach (var visit in day.customers)
        {
            if (visit == null || string.IsNullOrWhiteSpace(visit.id) || !visits.Add(visit.id))
                throw new ArgumentException("Missing or duplicate visit in " + day.id + ": " + visit?.id);
            if (visit.id.StartsWith("regular-", StringComparison.Ordinal))
                throw new ArgumentException("Reserved generated visit prefix: " + visit.id);
            ValidateVisit(visit);
        }
        day.regularPool?.Validate(day, templates);
        if (day.news == null || day.news.Length == 0 || day.news.Any(n => n == null ||
            string.IsNullOrWhiteSpace(n.headline) || string.IsNullOrWhiteSpace(n.body)) ||
            !CaravanCondition.Unconditional(day.news[day.news.Length - 1].when))
            throw new ArgumentException("Supply newspaper articles ending with an unconditional fallback for " + day.id);
        foreach (var article in day.news) article.when?.Validate(Registry);
    }

    void ValidateVisit(CaravanEncounter visit)
    {
        if (visit.compulsory && string.IsNullOrWhiteSpace(visit.secondRequest))
            throw new ArgumentException("Compulsory return requires an explanation on " + visit.id);
        Registry.Profile(visit);
        visit.when?.Validate(Registry);
        if (visit.dialogue == null || visit.dialogue.Length == 0 || visit.dialogue.Any(string.IsNullOrWhiteSpace) ||
            string.IsNullOrWhiteSpace(visit.request) || CaravanOrders.Outcomes.Any(o => string.IsNullOrWhiteSpace(visit.Reaction(o))))
            throw new ArgumentException("Missing dialogue, request or reaction for " + visit.id);
        if (!Recipes.CanProduce(visit.acceptedEffect))
            throw new ArgumentException("No matching recipe for " + visit.id + ": " + visit.acceptedEffect);
        foreach (int row in visit.perfectRows ?? Array.Empty<int>())
        {
            var recipe = Recipes.Row(row);
            if (recipe == null || recipe.failed || string.IsNullOrEmpty(recipe.element))
                throw new ArgumentException($"Perfect match for {visit.id} needs a valid Element recipe at row {row}.");
        }
        if (visit.consequences == null) return;
        var outcomes = new HashSet<string>();
        foreach (var effect in visit.consequences)
            if (effect == null || !CaravanOrders.Outcomes.Contains(effect.outcome) || !outcomes.Add(effect.outcome) ||
                (effect.flags != null && effect.flags.Any(string.IsNullOrWhiteSpace)))
                throw new ArgumentException("Invalid or duplicate consequence for " + visit.id);
    }
}
