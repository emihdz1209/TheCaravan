using System;
using System.Linq;

// Only choose a following visit once the current one has settled. A decision in this
// encounter can therefore unlock or suppress another visit on the same day.
internal sealed class CaravanVisitFlow
{
    readonly CaravanDay day;
    readonly CaravanEncounter[] visits;
    readonly CaravanSave state;
    readonly CaravanRelationships relationships;
    public int Index { get; private set; }
    public CaravanEncounter Current => visits[Index];
    public int Completed => state.settlements.Count(s => s.dayId == day.id);

    public CaravanVisitFlow(CaravanDay day, CaravanSave state, CaravanEncounter[] visits, CaravanRelationships relationships)
    {
        this.day = day;
        this.state = state;
        this.visits = visits;
        this.relationships = relationships;
        Index = Array.FindIndex(visits, visit => visit.id == state.visitId);
        if (Index < 0) throw new ArgumentException("Unknown active visit " + state.visitId);
        if (state.phase == "waiting") Seek(Index);
    }

    // Evaluate only on entering a slot. A just-settled lore guest must still
    // finish their reaction even when the result prevents a future visit.
    void Seek(int start)
    {
        state.reconsidering = false;
        state.dialogueIndex = 0;
        for (int next = start; next < visits.Length; next++)
        {
            var visit = visits[next];
            if (!relationships.CanVisit(visit.characterId) || !relationships.Matches(visit.when) ||
                state.settlements.Exists(s => s.dayId == day.id && s.encounterId == visit.id)) continue;
            Index = next;
            state.visitId = visit.id;
            state.phase = "waiting";
            return;
        }
        state.phase = "summary";
    }

    public bool Advance()
    {
        switch (state.phase)
        {
            case "arrival": state.phase = "notice"; break;
            case "notice": Seek(0); break;
            case "waiting":
                state.phase = "dialogue";
                state.view = "counter";
                state.dialogueIndex = 0;
                break;
            case "dialogue":
                if (state.dialogueIndex + 1 < Current.dialogue.Length) state.dialogueIndex++;
                else state.phase = "requested";
                break;
            case "reaction":
                Seek(Index + 1);
                break;
            default: return false;
        }
        return true;
    }

    public bool Accept()
    {
        if (state.phase != "requested") return false;
        state.phase = "accepted";
        state.remaining = day.timeLimit;
        return true;
    }

    public bool Elapse(float seconds)
    {
        state.remaining = Math.Max(0, state.remaining - seconds);
        return state.remaining <= 0;
    }
}
