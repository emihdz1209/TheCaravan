using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

internal enum LessonFocus { Opening, Categories, Target, Effect, Element, Oven, Mortar, Extractor, Journal, Farewell }

internal static class CaravanBrewingLesson
{
    internal static readonly (LessonFocus focus, string text)[] Lines =
    {
        (LessonFocus.Opening, "Before you start throwing things into the cauldron, a brief reminder. Apparently, your education has sprung a leak."),
        (LessonFocus.Opening, "Every potion needs <b>at least one Target ingredient and one Effect ingredient</b>. Both. This is alchemy, not soup."),
        (LessonFocus.Target, "The <b>Target</b> determines <b>what your potion acts on</b>. The body, the mind, someone’s voice… Nature, if your patient happens to be a shrub."),
        (LessonFocus.Effect, "The <b>Effect</b> determines <b>what kind of change you make</b>. Transformation, enhancement, restoration, or a curse."),
        (LessonFocus.Categories, "What are you affecting, and what are you doing to it? Two questions. Surely we can manage two."),
        (LessonFocus.Element, "Now, <b>Elements</b>. Optional additions for making something a little more… particular."),
        (LessonFocus.Element, "An Element can turn a basic formula into a more specific potion. Customers sometimes appreciate the extra effort. Occasionally, they even express that appreciation with money. A charming custom."),
        (LessonFocus.Element, "But check the request before getting ambitious. An Element changes the brew. It does not simply make everything better."),
        (LessonFocus.Element, "Add one carelessly and you may produce a perfectly respectable potion that is completely useless to the person paying for it."),
        (LessonFocus.Element, "Be certain before you become impressive."),
        (LessonFocus.Oven, "The <b>oven dries ingredients</b>. Drying applies the <b>Additive preparation</b>, which can change the formula’s result."),
        (LessonFocus.Oven, "It is a deliberate preparation step. Leaving something in there while you wander off is merely a fire hazard."),
        (LessonFocus.Mortar, "The <b>mortar crushes ingredients</b>. Grinding applies the <b>Enchantment preparation</b>, which can produce a different result from the unprocessed formula."),
        (LessonFocus.Mortar, "Yes, the same materials can behave differently depending on how you prepare them. That was rather the point of those lessons you slept through."),
        (LessonFocus.Extractor, "The <b>extractor makes a valid potion’s effect temporary</b>. It changes how long the magic lasts, rather than replacing it with a different effect."),
        (LessonFocus.Extractor, "Useful when someone wants a change without committing to it for the rest of their miserable existence."),
        (LessonFocus.Extractor, "It will not rescue a failed brew. You cannot distil competence."),
        (LessonFocus.Journal, "Read the ingredient notes. Consider the request. Then make an educated attempt."),
        (LessonFocus.Journal, "When you successfully brew a potion, I’ll record its formula. Even if it happens to be the wrong potion for your customer. A discovery is a discovery; an order is an order."),
        (LessonFocus.Journal, "And no, I will not whisper the answer. I am your teacher, not your accomplice."),
        (LessonFocus.Farewell, "Well? The cauldron is ready. I should like to see whether you are.")
    };
}

public partial class CaravanGame
{
    LessonFocus CurrentLessonFocus => CaravanBrewingLesson.Lines[model.State.tutorialLine].focus;

    void BreweryWithLesson()
    {
        if (!model.TutorialActive) { Brewery(); return; }

        var root = page;
        page = Place("Workbench behind the lesson", 0, 0, 1920, 1080);
        var background = page.gameObject.AddComponent<CanvasGroup>();
        background.interactable = false;
        background.blocksRaycasts = false;
        Brewery();
        page = root;

        var focus = CurrentLessonFocus;
        Rect spot = focus switch
        {
            LessonFocus.Target or LessonFocus.Effect or LessonFocus.Element => new Rect(715, 132, 720, 588),
            LessonFocus.Categories => new Rect(732, 204, 672, 87),
            LessonFocus.Oven => new Rect(32, 104, 214, 196),
            LessonFocus.Mortar => new Rect(247, 104, 214, 196),
            LessonFocus.Extractor => new Rect(462, 104, 214, 196),
            _ => Rect.zero
        };
        ShadeAround(spot);
        if (focus == LessonFocus.Journal)
        {
            // Display the player's actual two pages without changing the station or unlocking a recipe.
            page = Place("Open tutorial journal", 528, -45, 1920, 1080);
            page.localScale = new Vector3(.75f, .75f, 1);
            DrawJournalPages(false);
            page = root;
        }

        var book = CharacterArt("book_sprites_talking", 125, 304, 395, 510, 3);
        if (model.State.tutorialLine == 0) book.Flutter();
        if (focus == LessonFocus.Element) book.lean = -6;

        Cut("dialogue", 246, 695, 1428, 380).preserveAspect = false;
        Label("Prof. Glossaric", 508, 759, 480, 50, 40, StationInk).font = displayFont;
        int index = model.State.tutorialLine;
        int count = CaravanBrewingLesson.Lines.Length - 1;
        string folio = (model.State.phase == "accepted" ? "Timer paused   ·   " : "") + $"{index + 1} / {count}";
        Label(folio, 1010, 765, 385, 42, 27, PageAccent, TextAnchor.MiddleRight);
        var line = Label(CaravanBrewingLesson.Lines[index].text, 508, 813, 894, 124, 34, StationInk, TextAnchor.MiddleLeft);
        line.supportRichText = true;
        if (index > 0)
            Button("Back", 511, 943, 166, 56, () => TurnLesson(false), 27, CaravanCue.PageTurn);
        bool last = index + 1 == count;
        var next = Button(last ? "Back to the table" : "Next", 1144, 943, 254, 56,
            () => TurnLesson(true), 29, CaravanCue.DialogueAdvance);
        Label("Skip tutorial", 819, 943, 224, 56, 26, PageAccent, TextAnchor.MiddleCenter);
        Hotspot("Skip tutorial", 819, 943, 224, 56, () => { model.SkipTutorial(); Show("brew"); }, cue: CaravanCue.Cancel);
        EventSystem.current.SetSelectedGameObject(next.gameObject);
    }

    void TurnLesson(bool forward)
    {
        var previous = CurrentLessonFocus;
        model.TurnTutorialPage(forward);
        if (model.TutorialActive && previous != LessonFocus.Journal && CurrentLessonFocus == LessonFocus.Journal)
            sound.Play(CaravanCue.BookOpen);
        Show("brew");
        if (model.State.tutorial == CaravanTutorial.Completed)
        {
            // The shelf, processors and cauldron are already usable as the Book signs off.
            Cut("dialogue", 1427, 815, 480, 246).preserveAspect = false;
            Label("Prof. Glossaric", 1504, 853, 295, 37, 27, StationInk).font = displayFont;
            Label(CaravanBrewingLesson.Lines[model.State.tutorialLine].text, 1504, 889, 303, 109, 27, StationInk);
        }
    }

    void ShadeAround(Rect spot)
    {
        var shade = new Color(.055f, .032f, .089f, .76f);
        if (spot.width == 0) { Panel(0, 0, 1920, 1080, shade); return; }
        Panel(0, 0, 1920, spot.yMin, shade);
        Panel(0, spot.yMax, 1920, 1080 - spot.yMax, shade);
        Panel(0, spot.yMin, spot.xMin, spot.height, shade);
        Panel(spot.xMax, spot.yMin, 1920 - spot.xMax, spot.height, shade);
        foreach (float x in new[] { spot.xMin, spot.xMax - 3 })
            Panel(x, spot.yMin, 3, spot.height, StationGold);
        foreach (float y in new[] { spot.yMin, spot.yMax - 3 })
            Panel(spot.xMin, y, spot.width, 3, StationGold);
    }
}
