internal static class CaravanOrders
{
    internal static readonly string[] Outcomes = { "correct", "wrong", "failed", "refused", "timeout" };

    public static bool Deliver(CaravanSave state, CaravanDay day, CaravanEncounter visit, CaravanRecipe potion)
    {
        if (potion.failed) return Resolve(state, day, visit, "failed");
        bool perfect = !string.IsNullOrEmpty(potion.element) && visit.perfectRows != null &&
            System.Array.IndexOf(visit.perfectRows, potion.row) >= 0;
        bool matches = (potion.name == visit.acceptedEffect || perfect) &&
            (!visit.requireTemporary || state.bottledTemporary);
        return Resolve(state, day, visit, matches ? "correct" : "wrong", perfect);
    }

    // One posted transaction per visit, even when the same character returns later.
    public static bool Resolve(CaravanSave state, CaravanDay day, CaravanEncounter visit, string outcome, bool perfect = false)
    {
        if (state.settlements.Exists(s => s.dayId == day.id && s.encounterId == visit.id)) return false;
        var receipt = new CaravanSettlement {
            dayId = day.id, encounterId = visit.id, characterId = visit.characterId, outcome = outcome
        };
        receipt.GradeService(state.fastBrew, perfect);
        // A bottle kept after refusal or timeout cannot carry speed credit to the next visit.
        state.fastBrew = false;
        if (outcome is "correct" or "wrong" or "failed")
        {
            state.served++;
            if (outcome == "correct")
            {
                state.satisfied++;
                if (!visit.compulsory || !state.reconsidering)
                {
                    receipt.payment = visit.price;
                    receipt.tip = state.remaining >= day.tipThreshold ? visit.tip : 0;
                }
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
