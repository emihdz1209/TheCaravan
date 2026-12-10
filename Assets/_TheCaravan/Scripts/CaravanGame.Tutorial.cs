using UnityEngine;
using UnityEngine.UI;

public partial class CaravanGame
{
    private enum LessonControl { None, Accept, Brewery, Brew, Discard, Journal, Bottle, Counter, Serve, CloseBook }

    private (string line, LessonControl control) TutorialPrompt()
    {
        if (model.ShowTutorialClosingLine)
            return ("A flower and a satisfied customer. I’ll try not to look impressed.", LessonControl.None);
        if (!model.TutorialActive) return (null, LessonControl.None);

        var state = model.State;
        if (view == "book")
            return ("The left page explains ingredients. The right keeps your discoveries. Close the book to continue.", LessonControl.CloseBook);
        if (state.phase == "requested")
            return ("A customer, a plant, and a problem. Take the order and head to the brewing room.", LessonControl.Accept);

        var potion = model.Recipe(model.CurrentPotionRow);
        bool fits = model.CurrentPotionFitsRequest;
        if (state.tutorial == CaravanTutorial.Journal && (potion == null || fits))
            return ("Open the recipe book to see the formula you discovered for the Elf’s order.", LessonControl.Journal);
        if (state.tutorial == CaravanTutorial.Delivery && fits)
        {
            if (state.bottledRow == 0)
                return view == "brew" ? ("Bottle it so you can carry it to the Elf.", LessonControl.Bottle)
                    : ("Return to the brewing room to bottle your potion.", LessonControl.Brewery);
            return view == "brew" ? ("Take the bottle to the counter. The Elf is waiting.", LessonControl.Counter)
                : ("Give the Elf the potion and watch what happens to his flower.", LessonControl.Serve);
        }
        if (view == "counter")
            return ("Back to the brewing room. We still need a potion that helps the plant.", LessonControl.Brewery);
        if (potion != null)
        {
            return potion.failed
                ? ("Failed Potion. Discard it and try another pair. Only named potions earn a journal entry.", LessonControl.Discard)
                : ("I’ve recorded that one. It won’t help this flower. Discard it and try another pair.", LessonControl.Discard);
        }
        if (state.tutorial == CaravanTutorial.Roles)
            return ("An Effect decides the kind of change. A Target decides what it acts on.", LessonControl.None);
        if (model.HasBrewIngredients)
            return ("Try that pair. Brew the potion and see what it does.", LessonControl.Brew);
        return ("Read the roles on the cards. Add one Effect and one Target that might help the flower.", LessonControl.None);
    }

    private Button GuideButton(Button button, LessonControl control)
    {
        if (TutorialPrompt().control == control)
        {
            var edge = button.targetGraphic.GetComponent<Outline>();
            edge.effectColor = StationGold;
            edge.effectDistance = new Vector2(3f, -3f);
        }
        return button;
    }

    private void DrawTutorialGuide()
    {
        var (line, _) = TutorialPrompt();
        if (line == null) return;
        bool reading = view == "book";
        bool roles = view == "brew" && model.State.tutorial == CaravanTutorial.Roles &&
            model.CurrentPotionRow == 0;
        float y = reading ? 5 : 14;
        float height = reading ? 79 : 98;
        Panel(465, y, 1004, height, StationPlum);
        Panel(465, y + height - 2, 1004, 2, StationGold);
        string heading = model.TutorialActive ? "The Book  ·  Timer paused" : "The Book";
        if (reading) heading += "  ·  " + model.Customer.request;
        Label(heading, 485, y + 2, 755, 33, 28, StationGold).font = displayFont;
        Label(line, 485, y + 33, roles ? 752 : 963, height - 36, 29, StationPaper);

        if (!model.TutorialActive) return;
        Button("Skip tutorial", 1268, y + 4, 181, 32, () =>
        {
            model.SkipTutorial();
            Show(reading ? bookReturn : view);
        }, 22, CaravanCue.Cancel);
        if (roles)
            Button("Got it", 1268, y + 47, 181, 39, () => { model.AcknowledgeIngredientRoles(); Show(view); }, 25);
    }
}
