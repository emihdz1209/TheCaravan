using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public sealed class CaravanRegularVisit
{
    public string dayId, afterVisit, orderId, visitId;
}

[Serializable]
public sealed class CaravanRegularPool
{
    public int min, max;
    public string[] afterVisits, orders;

    internal void Validate(CaravanDay day, Dictionary<string, CaravanEncounter> templates)
    {
        if (min < 0 || max < min || max == int.MaxValue)
            throw new ArgumentException("Invalid regular visitor range for " + day.id);
        if (max == 0) return;
        if (orders == null || orders.Length == 0 || orders.Distinct().Count() != orders.Length ||
            orders.Any(id => string.IsNullOrEmpty(id) || !templates.ContainsKey(id)))
            throw new ArgumentException("Missing, duplicate or unknown regular order for " + day.id);
        if (afterVisits == null || afterVisits.Length == 0 || afterVisits.Distinct().Count() != afterVisits.Length ||
            afterVisits.Any(id => day.Visit(id) == null))
            throw new ArgumentException("Choose existing, distinct insertion points for " + day.id);
    }

    // Draw from the eligible orders without replacement, refilling for busy days.
    // Store the actual draw so that changing the pool cannot reroll a saved journey.
    internal void Draw(string dayId, CaravanSave state, Random random, Dictionary<string, CaravanEncounter> templates)
    {
        int count = random.Next(min, max + 1);
        var bag = new List<string>();
        var lastAt = new Dictionary<string, string>();
        for (int i = 0; i < count; i++)
        {
            string anchor = afterVisits[random.Next(afterVisits.Length)];
            if (bag.Count == 0) bag.AddRange(orders);
            lastAt.TryGetValue(anchor, out string previous);
            var options = bag.Where(id => templates[id].characterId != previous).ToList();
            if (options.Count == 0) options = bag;
            string order = options[random.Next(options.Count)];
            bag.Remove(order);
            lastAt[anchor] = templates[order].characterId;
            state.regularVisits.Add(new CaravanRegularVisit {
                dayId = dayId, afterVisit = anchor, orderId = order, visitId = "regular-" + (i + 1)
            });
        }
    }
}
