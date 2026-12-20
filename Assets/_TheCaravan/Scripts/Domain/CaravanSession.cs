using System;

// Command boundary for a journey. The host supplies content, lesson length and an
// optional checkpoint callback. Nothing in the rules assembly needs an Editor or disk.
public class CaravanSession
{
    public const string Cupboard = "Cupboard", Cauldron = "Cauldron";

    readonly CaravanCampaign campaign;
    CaravanDay day;
    CaravanVisitFlow flow;
    readonly CaravanInventory inventory;
    readonly CaravanWorkbench bench;
    readonly CaravanLesson lesson;
    readonly Action<CaravanSave> checkpoint;
    float secondsSinceSave;

    public CaravanSave State { get; }
    public CaravanEncounter Customer => flow.Current;
    public CaravanCharacter Character => campaign.Character(Customer.characterId);
    public CaravanPortrait Profile => campaign.Registry.Profile(Customer);
    public CaravanPortrait LastProfile(CaravanRelationship person) =>
        campaign.Registry.Profile(campaign.Day(person.Last.dayId).Visit(person.Last.encounterId));
    public CaravanRelationships Relationships { get; }
    public CaravanArticle Newspaper => day.Newspaper(Relationships);
    public int DayNumber => day.number;
    public bool FinalDay => campaign.Story != null && DayNumber == 10;
    public bool CanStartNextDay => campaign.Story != null && !FinalDay && State.phase == "news";
    public CaravanEnding Ending => campaign.Story?.Ending(State.endingId);
    public int VisitIndex => flow.Index;
    public int VisitsCompleted => flow.Completed;
    public int RestockPrice => day.restockPrice;
    public bool TutorialActive => lesson.Active;
    public bool HasBrewIngredients => !string.IsNullOrEmpty(State.effect) && !string.IsNullOrEmpty(State.target);
    public bool CanServe => State.phase == "accepted" && State.bottledRow != 0;
    public bool UnderDecree => State.reconsidering && Customer.compulsory;
    public bool CanBrew => State.phase is "accepted" or "waiting";
    bool CanSelect => CanBrew && State.brewedRow == 0 && State.bottledRow == 0;

    public CaravanSession(CaravanCampaign campaign, CaravanSave state, int lessonPages, Action<CaravanSave> checkpoint = null)
    {
        this.campaign = campaign;
        State = state;
        this.checkpoint = checkpoint;
        day = campaign.Day(state.dayId) ?? throw new ArgumentException("Unknown day " + state.dayId);
        Relationships = new CaravanRelationships(campaign, state);
        flow = new CaravanVisitFlow(day, state, campaign.Schedule(day, state), Relationships);
        inventory = new CaravanInventory(state);
        bench = new CaravanWorkbench(state, campaign.Recipes, inventory);
        lesson = new CaravanLesson(state, lessonPages, flow.Index == 0 && day == campaign.FirstDay);
    }

    public void Save()
    {
        checkpoint?.Invoke(State);
        secondsSinceSave = 0;
    }

    bool Commit(bool changed)
    {
        if (changed) Save();
        return changed;
    }

    public string[] Materials(string category) => campaign.Recipes.InCategory(category);
    public string Role(string material) => campaign.Recipes.Role(material);
    public CaravanRecipe Recipe(int row) => campaign.Recipes.Row(row);
    public int Stock(string material) => inventory.Stock(material);
    public int Available(string material) => inventory.Available(material);
    public CaravanPortion ToolOutput(string tool) => bench.ToolOutput(tool);
    public void Advance()
    {
        // Allow the disappointed visitor's last line, then interrupt even a busy day.
        if (State.phase == "reaction" && campaign.Story?.Arrested(State) == true)
            EndJourney();
        else Commit(flow.Advance());
    }

    public void Go(string view)
    {
        if (view is not ("counter" or "brewing") || State.view == view || TutorialActive) return;
        if (State.phase is not ("waiting" or "accepted" or "dialogue" or "requested")) return;
        State.view = view;
        lesson.OnStationChanged();
        Save();
    }

    public void TurnTutorialPage(bool forward) => Commit(lesson.Turn(forward));
    public void SkipTutorial() => Commit(lesson.Skip());

    public void Accept()
    {
        if (!flow.Accept()) return;
        lesson.OnStationChanged();
        Save();
    }

    public bool Tick(float seconds)
    {
        if (State.phase != "accepted" || seconds <= 0 || TutorialActive) return false;
        if (flow.Elapse(seconds)) return Commit(CaravanOrders.Resolve(State, day, Customer, "timeout"));
        secondsSinceSave += seconds;
        if (secondsSinceSave >= 5) Save();
        return false;
    }

    public string MoveIngredient(string material, string source, string destination)
    {
        if (!CanSelect) return "Finish the current potion first.";
        string error = bench.Move(material, source, destination);
        if (error == "" && source != destination) Save();
        return error;
    }

    public void ClearWorkbench()
    {
        if (!CanSelect) return;
        bench.Clear();
        Save();
    }

    public bool Brew()
    {
        if (!CanSelect || !bench.Brew()) return false;
        State.fastBrew = State.phase == "accepted" && State.remaining >= day.tipThreshold;
        Save();
        return true;
    }
    public bool Bottle() => Commit(CanBrew && bench.Bottle());

    public void Discard()
    {
        if (!CanBrew) return;
        State.fastBrew = false;
        bench.Discard();
        Save();
    }

    public void Serve()
    {
        if (!CanServe) return;
        if (!CaravanOrders.Deliver(State, day, Customer, Recipe(State.bottledRow))) return;
        bench.Discard();
        Save();
    }

    public void Refuse()
    {
        if (State.phase is not ("accepted" or "requested") || UnderDecree || TutorialActive) return;
        if (!State.reconsidering && !string.IsNullOrWhiteSpace(Customer.secondRequest))
        {
            State.reconsidering = true;
            State.phase = "requested";
            State.view = "counter";
            State.remaining = 0;
            State.fastBrew = false;
            Save();
            return;
        }
        Commit(CaravanOrders.Resolve(State, day, Customer, "refused"));
    }

    public bool SetInfiniteIngredients(bool enabled) => Commit(inventory.SetInfinite(enabled));

    public bool CanRestockForTutorial(string material) => !State.infiniteIngredients && day == campaign.FirstDay && VisitIndex == 0 &&
        State.tutorial == CaravanTutorial.Completed && State.phase == "accepted" &&
        State.view == "brewing" && Stock(material) == 0;

    public bool Restock(string material) => Commit((State.phase == "summary" || CanRestockForTutorial(material)) &&
        inventory.Buy(material, RestockPrice));

    public void FinishDay()
    {
        if (State.phase != "summary") return;
        if (FinalDay) { EndJourney(); return; }
        State.phase = "news";
        Save();
    }

    public void StartNextDay()
    {
        if (!CanStartNextDay) return;
        var next = campaign.NextDay(DayNumber, Relationships.DarkReputation);
        var visits = campaign.Schedule(next, State);
        day = next;
        State.dayId = day.id;
        State.visitId = visits[0].id;
        State.phase = "waiting";
        State.view = "counter";
        State.remaining = 0;
        State.fastBrew = false;
        State.lastOutcome = State.reaction = "";
        State.income = State.spent = State.served = State.satisfied = 0;
        if (State.tutorial == CaravanTutorial.Pending) State.tutorial = CaravanTutorial.Skipped;
        flow = new CaravanVisitFlow(day, State, visits, Relationships);
        Save();
    }

    void EndJourney()
    {
        var story = campaign.Story;
        var ending = story.Resolve(State, Relationships);
        State.endingId = ending.id;
        State.debtPaid = ending.id is "magician" or "dark-magician" ? story.debt : 0;
        State.gold -= State.debtPaid;
        State.phase = "ending";
        Save();
    }
}
