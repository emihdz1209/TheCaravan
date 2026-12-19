using System;
using System.Collections.Generic;

// A cast entry can exist before artwork arrives. Only a visit requires a finished profile.
public sealed class CaravanRegistry
{
    readonly Dictionary<string, CaravanCharacter> cast = new Dictionary<string, CaravanCharacter>();
    readonly Dictionary<string, CaravanPortrait> profiles = new Dictionary<string, CaravanPortrait>();

    public IReadOnlyCollection<CaravanCharacter> Characters => cast.Values;
    public IReadOnlyCollection<CaravanPortrait> Profiles => profiles.Values;

    public CaravanRegistry(IEnumerable<CaravanCharacter> characters, IEnumerable<CaravanPortrait> portraits)
    {
        foreach (var p in portraits)
        {
            if (p == null || string.IsNullOrWhiteSpace(p.id) || !profiles.TryAdd(p.id, p))
                throw new ArgumentException("Missing or duplicate visual profile: " + p?.id);
            if (p.width <= 0 || p.height <= 0 || p.voice is not ("male" or "female") ||
                string.IsNullOrWhiteSpace(p.introduction) || string.IsNullOrWhiteSpace(p.request) ||
                string.IsNullOrWhiteSpace(p.correct) || string.IsNullOrWhiteSpace(p.failed) || string.IsNullOrWhiteSpace(p.refused))
                throw new ArgumentException("Incomplete visual profile: " + p.id);
        }
        foreach (var person in characters)
        {
            if (person == null || string.IsNullOrWhiteSpace(person.id) || string.IsNullOrWhiteSpace(person.name) ||
                person.kind is not ("regular" or "lore") || !cast.TryAdd(person.id, person))
                throw new ArgumentException("Invalid or duplicate character: " + person?.id);
            if (!string.IsNullOrEmpty(person.profileId) && !profiles.ContainsKey(person.profileId))
                throw new ArgumentException("Unknown default profile for " + person.id);
        }
        var validated = new HashSet<string>();
        var path = new HashSet<string>();
        foreach (var person in cast.Values) ValidateRequirements(person);

        void ValidateRequirements(CaravanCharacter person)
        {
            if (validated.Contains(person.id)) return;
            if (!path.Add(person.id)) throw new ArgumentException("Circular relationship requirement: " + person.id);
            if (person.kind != "lore" && (person.villain || person.requiresSatisfied?.Length > 0))
                throw new ArgumentException("Regulars cannot have loyalty or relationship requirements: " + person.id);
            foreach (var id in person.requiresSatisfied ?? Array.Empty<string>())
            {
                var required = Character(id);
                if (required.kind != "lore") throw new ArgumentException("Expected a lore prerequisite: " + id);
                ValidateRequirements(required);
            }
            path.Remove(person.id);
            validated.Add(person.id);
        }
    }

    public CaravanCharacter Character(string id) => id != null && cast.TryGetValue(id, out var person)
        ? person : throw new ArgumentException("Unknown character: " + id);

    public CaravanPortrait Profile(CaravanEncounter visit)
    {
        var person = Character(visit.characterId);
        string id = string.IsNullOrEmpty(visit.profileId) ? person.profileId : visit.profileId;
        if (string.IsNullOrEmpty(id) || !profiles.TryGetValue(id, out var profile))
            throw new ArgumentException($"Missing profile '{id}' for {person.id} on visit {visit.id}");
        return profile;
    }
}
