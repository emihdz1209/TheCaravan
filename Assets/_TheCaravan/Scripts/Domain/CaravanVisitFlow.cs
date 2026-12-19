using System;
using System.Linq;

// Only choose a following visit once the current one has settled. A decision in this
// encounter can therefore unlock or suppress another visit on the same day.
internal sealed class CaravanVisitFlow
{
    readonly CaravanDay day;
    readonly CaravanSave state;
    public int Index { get; private set; }
    public CaravanEncounter Current => day.customers[Index];
    public int Completed => state.settlements.Count(s => s.dayId == day.id);

    public CaravanVisitFlow(CaravanDay day, CaravanSave state)
    {
        this.day = day;
        this.state = state;
        Index = Array.FindIndex(day.customers, visit => visit.id == state.visitId);
        if (Index < 0) throw new ArgumentException("Unknown active visit " + state.visitId);
    }

    public bool Advance()
    {
        switch (state.phase)
        {
            case "arrival": state.phase = "notice"; break;
            case "notice": state.phase = "waiting"; break;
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
                state.dialogueIndex = 0;
                state.phase = "summary";
                for (int next = Index + 1; next < day.customers.Length; next++)
                {
                    var visit = day.customers[next];
                    if (!CaravanCondition.Matches(visit.when, state.flags) ||
                        state.settlements.Exists(s => s.dayId == day.id && s.encounterId == visit.id)) continue;
                    Index = next;
                    state.visitId = visit.id;
                    state.phase = "waiting";
                    break;
                }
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
