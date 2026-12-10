public enum CaravanTutorial
{
    Unset = 0,
    Pending = 1,
    Roles = 2,
    Practice = 3,
    Journal = 4,
    Delivery = 5,
    Completed = 6,
    Skipped = 7
}

public sealed partial class CaravanModel
{
    private bool IsTutorialEncounter => State.index == 0 && Customer.id == "elf";
    private bool HasOpenLesson => IsTutorialEncounter && State.tutorial is
        CaravanTutorial.Pending or CaravanTutorial.Roles or CaravanTutorial.Practice or
        CaravanTutorial.Journal or CaravanTutorial.Delivery;

    public bool TutorialActive => HasOpenLesson && State.phase is "requested" or "accepted";
    public bool ShowTutorialClosingLine => IsTutorialEncounter && State.phase == "reaction" &&
        State.tutorial == CaravanTutorial.Completed;
    public bool HasBrewIngredients => !string.IsNullOrEmpty(State.effect) && !string.IsNullOrEmpty(State.target);
    public int CurrentPotionRow => State.bottledRow != 0 ? State.bottledRow : State.brewedRow;
    public bool CurrentPotionFitsRequest => MatchesOrder(Recipe(CurrentPotionRow),
        State.bottledRow != 0 ? State.bottledTemporary : State.brewedTemporary);

    public bool CanServe => State.phase == "accepted" && State.bottledRow != 0 &&
        (!TutorialActive || State.tutorial == CaravanTutorial.Delivery && CurrentPotionFitsRequest);

    public int TutorialJournalRow
    {
        get
        {
            if (!TutorialActive || State.phase != "accepted" || State.tutorial != CaravanTutorial.Journal) return 0;
            if (CurrentPotionFitsRequest && State.discoveries.Contains(CurrentPotionRow)) return CurrentPotionRow;
            return State.discoveries.FindLast(row => MatchesOrder(Recipe(row), true));
        }
    }

    private bool MatchesOrder(CaravanRecipe potion, bool temporary) => potion != null &&
        !potion.failed && potion.name == Customer.acceptedEffect && (!Customer.requireTemporary || temporary);

    private void RestoreTutorialProgress()
    {
        if (State.tutorial != CaravanTutorial.Unset) return;
        // Existing players who accepted an order already started playing under the ordinary timer.
        bool beforeFirstOrder = IsTutorialEncounter && State.settlements.Count == 0 &&
            State.phase is "arrival" or "notice" or "waiting" or "dialogue" or "requested";
        State.tutorial = beforeFirstOrder ? CaravanTutorial.Pending : CaravanTutorial.Skipped;
        NoteTutorialPotion();
    }

    private void StartRoleLesson()
    {
        if (TutorialActive && State.phase == "accepted" && State.view == "brewing" &&
            State.tutorial == CaravanTutorial.Pending)
        {
            State.tutorial = HasBrewIngredients ? CaravanTutorial.Practice : CaravanTutorial.Roles;
        }
    }

    private void NoteTutorialPotion()
    {
        if (!HasOpenLesson) return;
        if (CurrentPotionFitsRequest && State.tutorial is
            CaravanTutorial.Pending or CaravanTutorial.Roles or CaravanTutorial.Practice)
            State.tutorial = CaravanTutorial.Journal;
        else if (State.tutorial == CaravanTutorial.Roles && CurrentPotionRow != 0)
            State.tutorial = CaravanTutorial.Practice;
    }

    public void AcknowledgeIngredientRoles()
    {
        if (!TutorialActive || State.tutorial != CaravanTutorial.Roles) return;
        State.tutorial = CaravanTutorial.Practice;
        Save();
    }

    public void InspectTutorialRecipe(int row)
    {
        if (!HasOpenLesson || State.tutorial != CaravanTutorial.Journal ||
            !State.discoveries.Contains(row) || !MatchesOrder(Recipe(row), true)) return;
        State.tutorial = CaravanTutorial.Delivery;
        Save();
    }

    public void SkipTutorial()
    {
        if (!TutorialActive) return;
        State.tutorial = CaravanTutorial.Skipped;
        Save();
    }

    public bool CanRestockForTutorial(string material) => TutorialActive && State.phase == "accepted" &&
        State.view == "brewing" && Stock(material) == 0;

    private void FinishTutorial(string outcome)
    {
        if (TutorialActive)
            State.tutorial = outcome == "correct" ? CaravanTutorial.Completed : CaravanTutorial.Skipped;
    }
}
