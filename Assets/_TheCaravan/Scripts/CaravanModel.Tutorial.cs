public enum CaravanTutorial
{
    Unset = 0,
    Pending = 1,
    // Values 2 through 5 belonged to the original guided Elf order.
    Completed = 6,
    Skipped = 7,
    Reading = 8
}

public sealed partial class CaravanModel
{
    public bool TutorialActive => State.tutorial == CaravanTutorial.Reading;
    public bool HasBrewIngredients => !string.IsNullOrEmpty(State.effect) && !string.IsNullOrEmpty(State.target);
    public bool CanServe => State.phase == "accepted" && State.bottledRow != 0;

    private bool MatchesOrder(CaravanRecipe potion, bool temporary) => potion != null &&
        !potion.failed && potion.name == Customer.acceptedEffect && (!Customer.requireTemporary || temporary);

    private void RestoreTutorialProgress()
    {
        if (State.tutorial == CaravanTutorial.Unset)
        {
            bool newApprentice = State.index == 0 && State.phase is "arrival" or "notice" or "waiting" or "dialogue" or "requested";
            State.tutorial = newApprentice ? CaravanTutorial.Pending : CaravanTutorial.Skipped;
        }
        else if ((int)State.tutorial is >= 2 and <= 5)
        {
            State.tutorial = CaravanTutorial.Pending;
        }
        State.tutorialLine = UnityEngine.Mathf.Clamp(State.tutorialLine, 0, TutorialActive ? CaravanBrewingLesson.Lines.Length - 2 : CaravanBrewingLesson.Lines.Length - 1);
        StartBreweryLesson();
    }

    private void StartBreweryLesson()
    {
        if (State.tutorial == CaravanTutorial.Pending && State.view == "brewing")
            State.tutorial = CaravanTutorial.Reading;
    }

    public void TurnTutorialPage(bool forward)
    {
        if (!TutorialActive) return;
        State.tutorialLine = System.Math.Max(0, State.tutorialLine + (forward ? 1 : -1));
        if (State.tutorialLine == CaravanBrewingLesson.Lines.Length - 1)
            State.tutorial = CaravanTutorial.Completed;
        Save();
    }

    public void SkipTutorial()
    {
        if (!TutorialActive) return;
        State.tutorial = CaravanTutorial.Skipped;
        Save();
    }

    public bool CanRestockForTutorial(string material) => State.index == 0 && State.tutorial == CaravanTutorial.Completed &&
        State.phase == "accepted" && State.view == "brewing" && Stock(material) == 0;
}
