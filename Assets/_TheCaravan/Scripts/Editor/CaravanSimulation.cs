using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

internal enum CaravanStrategy { Beginner, Expert, Completionist, Profit, Ethical, DarkMagician, Random }

internal sealed class CaravanSimulation
{
    readonly CaravanDrafts data;
    readonly CaravanStrategy strategy;
    readonly int seed, estimatePrice;
    readonly bool finite;
    readonly CaravanRecipe[] valid;
    readonly Dictionary<string, CaravanRecipe[]> choices;
    readonly Dictionary<string, int> seen = new Dictionary<string, int>();
    readonly int[] endings = new int[4];
    readonly long[] traffic = new long[10];
    readonly int[] opened = new int[10];
    long balance, earned, loyal, shortages, discoveries, refused, forgone;
    int dark, darkSchedule;
    public int Runs { get; private set; }

    public CaravanSimulation(CaravanDrafts data, CaravanStrategy strategy, int seed, bool finite, int estimatePrice)
    {
        if (data.Invalid || data.Campaign == null) throw new ArgumentException("Fix content errors first.");
        this.data = data;
        this.strategy = strategy;
        this.seed = seed;
        this.finite = finite;
        this.estimatePrice = estimatePrice;
        valid = data.Catalog.recipes.Where(r => !r.failed).OrderBy(r => r.element != "").ThenBy(r => r.prep != "").ToArray();
        choices = valid.GroupBy(r => r.name).ToDictionary(g => g.Key, g => g.ToArray());
        foreach (var day in data.Days)
            foreach (var visit in day.customers) seen.Add(day.id + " / " + visit.id, 0);
    }

    bool Available(CaravanSession game, CaravanRecipe r) => !finite || (game.Available(r.effect) > 0 &&
        game.Available(r.target) > 0 && (r.element == "" || game.Available(r.element) > 0));

    static void Make(CaravanSession game, CaravanRecipe recipe, bool extract)
    {
        void Add(string material, string tool)
        {
            string from = CaravanSession.Cupboard;
            if (!string.IsNullOrEmpty(tool))
            {
                string prep = game.MoveIngredient(material, from, tool);
                if (prep != "") throw new InvalidOperationException(prep);
                from = tool;
            }
            string error = game.MoveIngredient(material, from, CaravanSession.Cauldron);
            if (error != "") throw new InvalidOperationException(error);
        }
        Add(recipe.effect, recipe.prep);
        Add(recipe.target, extract ? "Extract" : "");
        if (recipe.element != "") Add(recipe.element, "");
        if (!game.Brew() || game.State.brewedRow != recipe.row || !game.Bottle())
            throw new InvalidOperationException("Could not brew workbook row " + recipe.row);
    }

    void Order(CaravanSession game, Random rng)
    {
        var order = game.Customer;
        bool villain = game.Character.villain;
        var key = game.State.dayId + " / " + order.id;
        if (seen.ContainsKey(key)) seen[key]++;
        if (strategy == CaravanStrategy.Completionist)
        {
            var extra = valid.FirstOrDefault(r => !game.State.discoveries.Contains(r.row) && Available(game, r));
            if (extra != null) { Make(game, extra, false); game.Discard(); }
        }
        game.Advance();
        while (game.State.phase == "dialogue") game.Advance();
        double roll = rng.NextDouble();
        bool decline = strategy switch {
            CaravanStrategy.Ethical => villain,
            CaravanStrategy.Profit => order.price + order.tip < 25,
            CaravanStrategy.Random => roll < .2,
            _ => false
        };
        if (!decline)
        {
            bool mistake = strategy == CaravanStrategy.Beginner && roll < .35 ||
                strategy == CaravanStrategy.Random && roll < .5;
            bool fast = strategy switch {
                CaravanStrategy.Beginner => roll > .95,
                CaravanStrategy.DarkMagician => villain,
                CaravanStrategy.Ethical or CaravanStrategy.Completionist => false,
                CaravanStrategy.Random => roll > .75,
                _ => true
            };
            bool Perfect(CaravanRecipe r) => order.perfectRows != null && Array.IndexOf(order.perfectRows, r.row) >= 0;
            var recipe = mistake
                ? valid.FirstOrDefault(r => r.name != order.acceptedEffect && !Perfect(r) && Available(game, r))
                : choices[order.acceptedEffect].FirstOrDefault(r => Available(game, r)) ??
                    valid.FirstOrDefault(r => Perfect(r) && Available(game, r));
            if (recipe == null) { shortages++; decline = true; }
            else
            {
                game.Accept();
                game.Go("brewing");
                if (game.TutorialActive) game.SkipTutorial();
                if (!fast) game.Tick(game.State.remaining * .8f);
                Make(game, recipe, order.requireTemporary);
                game.Serve();
            }
        }
        if (decline)
        {
            game.Refuse();
            if (game.UnderDecree)
            {
                game.Accept();
                var recipe = choices[order.acceptedEffect].FirstOrDefault(r => Available(game, r));
                if (recipe == null) game.Tick(game.State.remaining + 1);
                else { Make(game, recipe, order.requireTemporary); game.Serve(); }
            }
            else
            {
                if (game.State.phase == "requested") game.Refuse();
                refused++;
                forgone += order.price;
            }
        }
        if (game.State.phase != "reaction") throw new InvalidOperationException("Unsettled order " + key);
        game.Advance();
    }

    internal void Run()
    {
        int sample = unchecked(seed + Runs * 7919);
        var game = new CaravanSession(data.Campaign, data.Campaign.Begin(new Random(sample)), 1);
        var rng = new Random(sample ^ 0x5134);
        game.SetInfiniteIngredients(!finite);
        game.Advance();
        game.Advance();
        for (int n = 0; n < 10; n++)
        {
            opened[n]++;
            if (n == 9 && game.State.dayId == data.Days[10].id) darkSchedule++;
            while (game.State.phase == "waiting")
            {
                Order(game, rng);
                traffic[n]++;
            }
            if (game.State.phase == "ending") break;
            if (game.State.phase != "summary") throw new InvalidOperationException("Unexpected state " + game.State.phase);
            game.FinishDay();
            if (game.CanStartNextDay) game.StartNextDay();
        }
        if (game.Ending == null) throw new InvalidOperationException("No terminal outcome");
        endings[game.Ending.stars]++;
        if (game.Relationships.DarkReputation) dark++;
        loyal += game.Relationships.LoyalVillains;
        discoveries += game.State.discoveries.Count;
        long beforeBank = (long)game.State.gold + game.State.debtPaid;
        balance += beforeBank;
        earned += beforeBank - data.Days[0].startingGold;
        Runs++;
    }

    public string Report()
    {
        if (Runs == 0) return "No completed journeys.";
        string Mean(long value) => ((double)value / Runs).ToString("0.00");
        string Rate(int value) => (100.0 * value / Runs).ToString("0.0") + "%";
        var text = new StringBuilder();
        text.AppendLine($"{strategy}   •   {Runs} journeys   •   seed {seed}   •   {(finite ? "finite, no restocking" : "infinite stock")}");
        if (data.Estimates.Count > 0)
            text.AppendLine($"TEST ESTIMATES   {data.Estimates.Count} schedules use the flower order. Regular 25, lore {estimatePrice} gold. No added random visitors on estimated days.");
        if (data.Trials.Count > 0) text.AppendLine($"REHEARSAL   {data.Trials.Count} provisional orders. {data.Letters.Count} postal identities.");
        text.AppendLine($"Debt paid   {Rate(endings[2]+endings[3])}     Dark Day 10   {Rate(darkSchedule)}     Final dark reputation   {Rate(dark)}");
        foreach (var ending in data.Plan.endings)
            text.AppendLine($"{ending.title}    {endings[ending.stars]}   ({Rate(endings[ending.stars])})");
        text.AppendLine("\nPer journey");
        text.AppendLine($"Earnings   {Mean(earned)}     Gold before bank   {Mean(balance)}     Loyal villains   {Mean(loyal)}");
        text.AppendLine($"Discoveries   {Mean(discoveries)}     Stock shortages   {Mean(shortages)}");
        text.AppendLine($"Refusals   {Mean(refused)}     Base payments declined   {Mean(forgone)}");
        text.AppendLine("\nCustomers per opened day");
        for (int i = 0; i < opened.Length; i++)
            text.AppendLine($"Day {i+1}    {(opened[i] == 0 ? "—" : ((double)traffic[i]/opened[i]).ToString("0.00"))}    ({opened[i]} journeys)");
        text.AppendLine("\nScheduled visits seen in under 5% of journeys. A zero here is a sample result.");
        foreach (var slot in seen.Where(p => p.Value < Runs * .05))
            text.AppendLine($"{slot.Key}    {slot.Value}   ({Rate(slot.Value)})");
        return text.ToString();
    }
}
