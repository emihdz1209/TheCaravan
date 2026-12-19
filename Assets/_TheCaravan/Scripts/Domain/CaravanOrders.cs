internal static class CaravanOrders
{
    internal static readonly string[] Outcomes = { "correct", "wrong", "failed", "refused", "timeout" };

    public static string Evaluate(CaravanEncounter visit, CaravanRecipe potion, bool temporary)
    {
        if (potion.failed) return "failed";
        return potion.name == visit.acceptedEffect && (!visit.requireTemporary || temporary) ? "correct" : "wrong";
    }

    // One posted transaction per visit, even when the same character returns later.
    public static bool Resolve(CaravanSave state, CaravanDay day, CaravanEncounter visit, string outcome)
    {
        if (state.settlements.Exists(s => s.dayId == day.id && s.encounterId == visit.id)) return false;
        var receipt = new CaravanSettlement {
            dayId = day.id, encounterId = visit.id, characterId = visit.characterId, outcome = outcome
        };
        if (outcome is "correct" or "wrong" or "failed")
        {
            state.served++;
            if (outcome == "correct")
            {
                state.satisfied++;
                receipt.payment = visit.price;
                receipt.tip = state.remaining >= day.tipThreshold ? visit.tip : 0;
            }
            else
            {
                if (visit.payBeforeTest) receipt.payment = receipt.refund = visit.price;
                receipt.fine = visit.fine;
            }
        }
        var consequence = visit.Consequence(outcome);
        if (consequence != null)
        {
            receipt.reward = consequence.reward;
            if (consequence.flags != null)
                foreach (string flag in consequence.flags)
                    if (!state.flags.Contains(flag)) state.flags.Add(flag);
        }
        int net = receipt.payment + receipt.tip - receipt.refund - receipt.fine;
        state.gold += net;
        state.income += net;
        state.settlements.Add(receipt);
        state.lastOutcome = outcome;
        state.reaction = visit.Reaction(outcome);
        state.phase = "reaction";
        state.view = "counter";
        return true;
    }
}
