public enum CaravanTutorial
{
    Unset = 0,
    Pending = 1,
    // Values 2 through 5 belonged to the original guided Elf order.
    Completed = 6,
    Skipped = 7,
    Reading = 8
}

internal sealed class CaravanLesson
{
    readonly CaravanSave state;
    readonly int pages;
    public bool Active => state.tutorial == CaravanTutorial.Reading;

    public CaravanLesson(CaravanSave state, int pages, bool openingVisit)
    {
        if (pages < 1) throw new System.ArgumentOutOfRangeException(nameof(pages));
        this.state = state;
        this.pages = pages;
        if (state.tutorial == CaravanTutorial.Unset)
        {
            bool newApprentice = openingVisit && state.phase is "arrival" or "notice" or "waiting" or "dialogue" or "requested";
            state.tutorial = newApprentice ? CaravanTutorial.Pending : CaravanTutorial.Skipped;
        }
        else if ((int)state.tutorial is >= 2 and <= 5)
        {
            state.tutorial = CaravanTutorial.Pending;
        }
        state.tutorialLine = System.Math.Clamp(state.tutorialLine, 0, Active ? pages - 1 : pages);
        OnStationChanged();
    }

    public void OnStationChanged()
    {
        if (state.tutorial == CaravanTutorial.Pending && state.view == "brewing")
            state.tutorial = CaravanTutorial.Reading;
    }

    public bool Turn(bool forward)
    {
        if (!Active) return false;
        state.tutorialLine = System.Math.Max(0, state.tutorialLine + (forward ? 1 : -1));
        if (state.tutorialLine == pages) state.tutorial = CaravanTutorial.Completed;
        return true;
    }

    public bool Skip()
    {
        if (!Active) return false;
        state.tutorial = CaravanTutorial.Skipped;
        return true;
    }
}
