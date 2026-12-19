using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class CaravanCharacter
{
    public string id, name, kind, profileId;
}

[Serializable]
public class CaravanPortrait
{
    public string id, voice;
    public string introduction, request, correct, refused, failed;
    public float x, y, width, height;
}

[Serializable]
public class CaravanCondition
{
    public string[] all, none;

    public static bool Unconditional(CaravanCondition rule) =>
        rule == null || ((rule.all == null || rule.all.Length == 0) && (rule.none == null || rule.none.Length == 0));

    public static bool Matches(CaravanCondition rule, List<string> flags) =>
        rule == null || ((rule.all == null || rule.all.All(flags.Contains)) &&
                         (rule.none == null || !rule.none.Any(flags.Contains)));
}

[Serializable]
public class CaravanConsequence
{
    public string outcome, reward;
    public string[] flags;
}

[Serializable]
public class CaravanArticle
{
    public CaravanCondition when;
    public string headline, art, body;
}

[Serializable]
public class CaravanEncounter
{
    // id identifies this authored visit. characterId can occur many times in the schedule.
    public string id, characterId, profileId, background, request, acceptedEffect;
    public CaravanEncounter ForVisit(string visitId)
    {
        var visit = (CaravanEncounter)MemberwiseClone();
        visit.id = visitId;
        return visit;
    }
    public int[] perfectRows;
    public bool requireTemporary, payBeforeTest;
    public int price, fine, tip;
    public string[] dialogue;
    public string success, wrong, failure, refusal, timeout;
    public CaravanCondition when;
    public CaravanConsequence[] consequences;

    internal CaravanConsequence Consequence(string outcome) =>
        consequences?.FirstOrDefault(c => c.outcome == outcome);

    internal string Reaction(string outcome) => outcome switch
    {
        "correct" => success,
        "wrong" => wrong,
        "failed" => failure,
        "refused" => refusal,
        "timeout" => timeout,
        _ => throw new ArgumentException("Unknown service outcome " + outcome)
    };
}

[Serializable]
public class CaravanDay
{
    public string id;
    public int number, startingGold, startingStock, restockPrice;
    public float timeLimit, tipThreshold;
    public CaravanEncounter[] customers;
    public CaravanRegularPool regularPool;
    public CaravanArticle[] news;

    public CaravanEncounter Visit(string visitId) => Array.Find(customers, c => c.id == visitId);
    public CaravanArticle Newspaper(CaravanSave state) => news.First(article => CaravanCondition.Matches(article.when, state.flags));
}
