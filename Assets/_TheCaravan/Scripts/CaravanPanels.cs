using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Illustrated story and journal pages. The model owns every persistent change.
public partial class CaravanGame
{
    static readonly Color PageInk = new Color32(52, 30, 44, 255);
    static readonly Color PageAccent = new Color32(108, 57, 78, 255);
    static readonly Color Cream = new Color32(255, 240, 207, 255);
    static readonly Color Binding = new Color32(68, 42, 76, 255);
    const TextAnchor Centered = TextAnchor.MiddleCenter;

    int ingredientPage;
    int formulaPage;
    int personPage;
    bool replaceSave;
    bool restocking;
    string shopReceipt = "";

#if UNITY_EDITOR
    CaravanCampaign rehearsal;
    CaravanSaveStore rehearsalStore;

    public void OpenRehearsal(CaravanCampaign campaign, string path)
    {
        if (model != null || campaign.Story == null || string.IsNullOrEmpty(path) ||
            System.IO.Path.GetFullPath(path) == System.IO.Path.GetFullPath(CaravanSaveStore.DefaultPath))
            throw new InvalidOperationException("Rehearse from a fresh title with a separate save.");
        rehearsal = campaign;
        rehearsalStore = new CaravanSaveStore(path);
        Show("title");
    }
#endif

    bool HasJourney()
    {
        if (model?.SavePending == true) return true;
#if UNITY_EDITOR
        if (rehearsal != null) return rehearsalStore.Read(rehearsal) != null;
#endif
        return CaravanModel.HasSave;
    }

    CaravanModel Journey(bool resume)
    {
#if UNITY_EDITOR
        if (rehearsal != null)
        {
            var state = resume ? rehearsalStore.Read(rehearsal) : rehearsal.Begin();
            if (state == null) return null;
            var journey = new CaravanModel(rehearsal, state, rehearsalStore);
            if (!resume) journey.Save();
            return journey;
        }
#endif
        return resume ? CaravanModel.Load() : CaravanModel.NewGame();
    }

    void Title()
    {
        Art("Game extra assets_20261207_231822_0000", 0, 0, 1920, 1080, false);
        if (replaceSave)
        {
            Panel(0, 0, 1920, 1080, new Color(0.08f, 0.045f, 0.13f, .78f));
            Paper(460, 320, 1000, 440);
            Heading("Begin a new journey?", 490, 372, 940, 85, 56);
            Label("This will replace the current caravan save.", 520, 476, 880, 76, 34, PageInk, Centered);
            Button("Keep my save", 570, 604, 335, 82, () => { replaceSave = false; Show("title"); }, cue: CaravanCue.Cancel);
            Button("New Game", 1015, 604, 335, 82, BeginJourney, cue: CaravanCue.None);
            return;
        }

#if UNITY_EDITOR
        if (rehearsal != null)
        {
            Panel(1270, 32, 600, 72, Binding);
            Label("Campaign rehearsal   •   10 days", 1270, 32, 600, 72, 32, Cream, Centered);
        }
#endif
        var hasSave = HasJourney();
        Hotspot("Continue", 208, 427, 638, 108, ContinueJourney, cue: CaravanCue.Confirm).interactable = hasSave;
        Hotspot("New Game", 208, 571, 638, 107, () =>
        {
            if (HasJourney()) { sound.Play(CaravanCue.Click); replaceSave = true; Show("title"); }
            else BeginJourney();
        }, cue: CaravanCue.None);
        Hotspot("Credits", 208, 712, 638, 109, () => Show("credits"));
        if (!hasSave)
        {
            // The menu lettering and button shapes are painted onto the original plate.
            Panel(343, 524, 368, 39, Binding);
            Label("No saved journey", 343, 522, 368, 43, 24, Cream, Centered);
        }
    }

    void BeginJourney()
    {
        replaceSave = false;
        restocking = false;
        shopReceipt = "";
        ingredientPage = 0;
        formulaPage = 0;
        model = Journey(false);
        sound.Play(CaravanCue.Donkey);
        Show("arrival");
    }

    void ContinueJourney()
    {
        if (model?.SavePending != true) model = Journey(true);
        if (model == null) { Show("title"); return; }
        restocking = false;
        switch (model.State.phase)
        {
            case "arrival": Show("arrival"); break;
            case "notice": Show("bank"); break;
            case "summary": Show("summary"); break;
            case "news": Show("news"); break;
            case "ending": Show("ending"); break;
            default: Show(model.State.view == "brewing" ? "brew" : "counter"); break;
        }
    }

    void Credits()
    {
        Art("forest_night", 0, 0, 1920, 1080, false);
        Paper(350, 148, 1220, 780);
        Cut("Caravan", 640, 205, 640, 290);
        Heading("Credits", 440, 512, 1040, 88, 66);
        Label("Original story, characters, artwork and alchemy design", 450, 623, 1020, 55, 32, PageInk, Centered);
        Label("The Caravan team", 450, 683, 1020, 60, 38, PageAccent, Centered);
        Button("Back to title", 790, 807, 340, 78, () => Show("title"));
    }

    void Arrival()
    {
        Art("forest_morning", 0, 0, 1920, 1080, false);
        Cut("Donkey", 474, 204, 1368, 694);
        Cut("book_sprites_talking", 122, 148, 300, 706);
        Cut("dialogue", 165, 683, 1590, 340).preserveAspect = false;
        Label("The apprentice", 444, 738, 1040, 50, 36, PageAccent).font = displayFont;
        Label("“Great! We made it to Fairy Tale Land!”", 444, 795, 1090, 60, 40, PageInk);
        Label("Your donkey comes to a halt. A scroll appears in the road.", 444, 860, 1100, 55, 30, PageInk);
        Button("Read the scroll", 1280, 945, 400, 80, () => { model.Advance(); Show("bank"); }, cue: CaravanCue.DebtNotice);
    }

    void Bank()
    {
        Art("Game extra assets_20261207_231502_0000", 0, 0, 1920, 1080, false);
        Cut("book_sprites_talking", 1460, 245, 190, 460);
        Panel(1434, 761, 424, 128, Binding);
        Label("“Good. That means you have to start working now.”", 1454, 770, 382, 108, 29, Cream, Centered);
        Button("Open the caravan", 1420, 911, 450, 84, () =>
        {
            model.Advance();
            Show(model.State.phase == "summary" ? "summary" : "counter");
        }, cue: CaravanCue.CaravanCreak);
    }

    void Paper(float x, float y, float w, float h)
    {
        Panel(x + 10, y + 13, w, h, new Color(0.13f, 0.07f, 0.12f, 0.6f));
        Panel(x, y, w, h, Binding);
        Art("table", x + 9, y + 9, w - 18, h - 18, false);
        Panel(x + 16, y + 16, w - 32, h - 32, new Color(.98f, .92f, .78f, .61f));
    }

    void Heading(string title, float x, float y, float w, float h, int size)
    {
        Label(title, x, y, w, h, size, PageInk, Centered).font = displayFont;
    }

    List<string> JournalMaterials()
    {
        var materials = new List<string>();
        foreach (var category in new[] { "Effect", "Target", "Element" })
            materials.AddRange(model.Materials(category));
        return materials;
    }

    void Journal()
    {
        Art("forest_afternoon", 0, 0, 1920, 1080, false);
        DrawJournalPages(true);
        Button("Close book", 788, 983, 344, 75, () => Show(String.IsNullOrEmpty(bookReturn) ? "counter" : bookReturn),
            cue: CaravanCue.PageTurn);
    }

    void DrawJournalPages(bool interactive)
    {
        Paper(85, 88, 1750, 904);
        Panel(944, 98, 14, 882, new Color(.42f, .27f, .23f, .26f));
        Panel(958, 98, 6, 882, PageAccent);
        var materials = JournalMaterials();
        ingredientPage = Mathf.Clamp(ingredientPage, 0, materials.Count - 1);
        string item = materials[ingredientPage];
        Heading("Ingredient notes", 165, 148, 702, 85, 60);
        Panel(220, 243, 586, 3, PageAccent);
        Cut(item, 355, 278, 310, 264);
        Heading(item, 160, 545, 700, 72, 49);
        string stock = model.State.infiniteIngredients ? "Infinite stock" : "In stock  " + model.Stock(item);
        Label(model.Role(item) + "     •     " + stock, 160, 619, 700, 53, 30, PageAccent, Centered);
        bool used = false;
        foreach (var row in model.State.discoveries)
        {
            var recipe = model.Recipe(row);
            if (recipe.effect == item || recipe.target == item || recipe.element == item) { used = true; break; }
        }
        Label(used ? Observation(item) : "My notes will fill in as I experiment.", 193, 692, 640, 118, 32, PageInk, Centered).fontStyle = FontStyle.Italic;
        if (interactive) PageSelector(180, 836, ingredientPage, materials.Count, i => ingredientPage = i);

        Heading("Recipe journal", 1030, 148, 710, 85, 60);
        Panel(1090, 243, 586, 3, PageAccent);
        var discoveries = model.State.discoveries;
        if (discoveries.Count == 0)
        {
            Cut("book_sprites_open", 1313, 320, 137, 277);
            Heading("No discoveries yet", 1040, 620, 695, 86, 44);
            Label("A named potion earns a page the moment you brew it.", 1070, 710, 635, 91, 31, PageInk, Centered);
        }
        else
        {
            formulaPage = Mathf.Clamp(formulaPage, 0, discoveries.Count - 1);
            var recipe = model.Recipe(discoveries[formulaPage]);
            Heading(recipe.name, 1035, 303, 694, 130, 46);
            string[] elements = String.IsNullOrEmpty(recipe.element)
                ? new[] { recipe.effect, recipe.target }
                : new[] { recipe.effect, recipe.target, recipe.element };
            float stride = 184;
            float first = 1385 - stride * elements.Length / 2;
            for (int i = 0; i < elements.Length; i++)
            {
                Cut(elements[i], first + i * stride + 27, 452, 130, 124);
                Label(elements[i], first + i * stride, 583, stride, 65, 26, PageInk, Centered);
            }
            string preparation = String.IsNullOrEmpty(recipe.prep) ? "No preparation" : recipe.prep;
            Label(preparation, 1050, 661, 670, 52, 32, PageAccent, Centered);
            Label(RecipeNote(recipe), 1070, 723, 630, 98, 29, PageInk, Centered).fontStyle = FontStyle.Italic;
            if (interactive) PageSelector(1054, 836, formulaPage, discoveries.Count, i => formulaPage = i);
        }
    }

    void PageSelector(float x, float y, int page, int count, Action<int> select)
    {
        Button("Previous", x, y, 197, 64, () => { select(page - 1); Show("book"); }, 25, CaravanCue.PageTurn).interactable = page > 0;
        Label((page + 1) + " / " + count, x + 203, y, 240, 64, 29, PageInk, Centered);
        Button("Next", x + 449, y, 197, 64, () => { select(page + 1); Show("book"); }, 25, CaravanCue.PageTurn).interactable = page + 1 < count;
    }

    static string Observation(string item)
    {
        switch (item)
        {
            case "Caterpillar": return "It can change itself into something completely different!";
            case "Dragon Tooth": return "It still feels warm after all this time.";
            case "Crystal Dew": return "Collected early in the morning, just before the sunrise.";
            case "Bat Wing": return "Such tiny wings hold a surprising amount of dark magic!";
            case "Rosemary": return "It has a fresh and pleasant smell.";
            case "Bone": return "I’d better not ask where it comes from.";
            case "Pearl": return "It’s so shiny and beautiful.";
            case "Crystal": return "I can see beautiful colours when light passes through it.";
            case "Shell": return "When you hold it close to your ear, you can hear sounds of ocean waves.";
            case "Moss": return "Soft, green, and always growing in dark, damp places.";
            case "Feather": return "So light and delicate, the feather seems to carry the freedom to fly.";
            case "Nightshade": return "A dark flower belongs to the quiet nights.";
            default: return "Always turning its face towards the sun.";
        }
    }

    string RecipeNote(CaravanRecipe recipe)
    {
        switch (recipe.row)
        {
            case 2: return "A magical potion that can change your physical form.";
            case 14: return "It can disguise familiar features and your appearance.";
            case 26: return "A dreamy potion that can gently influence your mind.";
            case 38: return "A magical potion that can change one kind of magic into another.";
            case 50: return "A lovely potion that can change the sound of your voice.";
            case 62: return "The sky becomes a little more willing to respond to your wish.";
            case 74: return "It fills your body with more energy.";
            case 86: return "A charming potion that can enhance your appearance and beauty.";
            case 98: return "It may brighten your thoughts and strengthen your memory.";
            case 134: return "A little encouragement for things that grow.";
            case 158: return "Restores youthful vigor.";
            default: return model.Role(recipe.effect) + " applied to " + model.Role(recipe.target).ToLowerInvariant() + ".";
        }
    }

    void Summary()
    {
        Art("forest_night", 0, 0, 1920, 1080, false);
        Paper(288, 85, 1344, 918);
        if (restocking) { RestockPage(); return; }
        Label($"Day {model.DayNumber}", 412, 150, 1096, 50, 32, PageAccent, Centered);
        Heading("Closing the caravan", 397, 214, 1126, 95, 62);
        Panel(544, 348, 832, 4, PageAccent);
        LedgerLine("Visitors served", model.State.served + " / " + model.VisitsCompleted, 392);
        LedgerLine("Satisfied customers", model.State.satisfied + " / " + model.VisitsCompleted, 470);
        LedgerLine("Day’s earnings", model.State.income + " gold", 548);
        LedgerLine("Ingredient purchases", model.State.spent + " gold", 626);
        LedgerLine("Gold on hand", model.State.gold + " gold", 704);
        if (model.State.infiniteIngredients)
            Label("Infinite stock", 417, 854, 303, 81, 32, PageAccent, Centered);
        else
            Button("Buy ingredients", 417, 854, 303, 81, () => { restocking = true; shopReceipt = ""; Show("summary"); });
        PeopleButton(747, 854, 305);
        Button(model.FinalDay ? "Meet the bank" : "Read tomorrow’s paper", 1079, 854, 424, 81, CloseDay, cue: CaravanCue.Newspaper);
    }

    void PeopleButton(float x, float y, float width)
    {
        Button("People met", x, y, width, 81, () => { personPage = 0; Show("people"); },
            cue: CaravanCue.PageTurn).interactable = model.Relationships.Met.Any();
    }

    void People()
    {
        var people = model.Relationships.Met.ToArray();
        var person = people[personPage];
        var portrait = model.LastProfile(person);
        bool paper = model.State.phase == "news";
        Art(paper ? "forest_day" : "forest_night", 0, 0, 1920, 1080, false);
        Paper(288, 85, 1344, 918);
        Label("People met", 412, 150, 1096, 50, 32, PageAccent, Centered);
        Heading(person.Character.name, 397, 210, 1126, 95, 62);
        Panel(510, 321, 900, 4, PageAccent);
        string pose = person.Last.outcome switch
        {
            "correct" => portrait.correct,
            "refused" => portrait.refused,
            _ => portrait.failed
        };
#if UNITY_EDITOR
        if (portrait.id == "rehearsal-post")
        {
            Cut("order", 489, 335, 365, 430);
            Panel(544, 443, 222, 232, StationPaper);
            Cut("Feather", 594, 472, 120, 113);
            Label("By post", 555, 590, 200, 52, 29, PageAccent, Centered);
        }
        else
#endif
            Cut(pose, 475, 355, 365, 420);
        string status = !model.Relationships.CanVisit(person.Character.id) ? "Will not return" :
            person.Loyal ? "Loyal" : "May return";
        Heading(status, 875, 365, 540, 75, 48);
        Label("Last service  •  " + person.Last.grade, 875, 442, 540, 56, 32, PageAccent, Centered);
        Panel(905, 519, 480, 2, PageAccent);
        void Count(string caption, int count, int y)
        {
            Label(caption, 925, y, 355, 54, 34, PageInk);
            Label(count.ToString(), 1285, y, 80, 54, 34, PageAccent, TextAnchor.MiddleRight);
        }
        Count("Visits", person.Visits, 540);
        Count("Good", person.Good, 610);
        Count("Incredible", person.Incredible, 680);
        if (people.Length > 1)
        {
            Button("Previous", 470, 851, 235, 78, () => { personPage--; Show("people"); },
                cue: CaravanCue.PageTurn).interactable = personPage > 0;
            Button("Next", 1215, 851, 235, 78, () => { personPage++; Show("people"); },
                cue: CaravanCue.PageTurn).interactable = personPage + 1 < people.Length;
            Label($"{personPage + 1} / {people.Length}", 805, 788, 310, 48, 26, PageAccent, Centered);
        }
        Button(paper ? "Back to paper" : "Back to ledger", 760, 851, 400, 78,
            () => Show(paper ? "news" : "summary"), cue: CaravanCue.PageTurn);
    }

    void LedgerLine(string name, string value, float y)
    {
        Label(name, 543, y, 560, 60, 36, PageInk);
        Label(value, 1080, y, 297, 60, 36, PageAccent, TextAnchor.MiddleRight);
    }

    void RestockPage()
    {
        Heading("Ingredient market", 402, 141, 1116, 87, 56);
        Label(model.RestockPrice + " gold per item     •     " + model.State.gold + " gold on hand",
            388, 235, 1144, 62, 34, PageAccent, Centered);
        var items = JournalMaterials();
        for (int i = 0; i < items.Count; i++)
        {
            string item = items[i];
            float x = 398 + (i / 7) * 578;
            float y = 323 + (i % 7) * 67;
            Cut(item, x, y, 55, 52);
            Label(item + "  ×" + model.Stock(item), x + 70, y, 325, 54, 29, PageInk);
            Button("Buy 1", x + 397, y, 137, 54, () =>
            {
                if (model.Restock(item))
                {
                    shopReceipt = "Bought one " + item + ".";
                    sound.Play(CaravanCue.CoinSpend);
                }
                Show("summary");
            }, 25, CaravanCue.None).interactable = model.State.gold >= model.RestockPrice;
        }
        Label(shopReceipt, 435, 806, 1050, 54, 27, PageAccent, Centered);
        Button("Return to ledger", 744, 881, 432, 76, () => { restocking = false; Show("summary"); });
    }

    void CloseDay()
    {
        model.FinishDay();
        restocking = false;
        Show(model.State.phase);
    }

    void Newspaper()
    {
        Art("forest_day", 0, 0, 1920, 1080, false);
        Paper(258, 67, 1404, 944);
        Heading("The Fairy Tale Gazette", 356, 134, 1208, 110, 75);
        Panel(382, 264, 1156, 5, PageInk);
        Label($"Day {model.DayNumber + 1}     •     Morning edition", 415, 280, 1090, 53, 30, PageAccent, Centered);
        Panel(382, 347, 1156, 2, PageInk);
        var article = model.Newspaper;
        Heading(article.headline, 410, 374, 1100, 117, 54);
        Cut(article.art, 466, 516, 237, 341);
        Label(article.body, 778, 525, 658, 245, 38, PageInk);
        Label("Elsewhere, townsfolk report a rise in the magical arts.", 778, 774, 658, 98, 29, PageAccent).fontStyle = FontStyle.Italic;
        if (model.CanStartNextDay)
        {
            PeopleButton(435, 890, 320);
            Button("Return to title", 800, 890, 320, 81, () => Show("title"));
            Button($"Open Day {model.DayNumber + 1}", 1165, 890, 320, 81, () =>
            {
                model.StartNextDay();
                warnedJourney = null;
                Show(model.State.phase == "summary" ? "summary" : "counter");
            }, cue: CaravanCue.PageTurn);
        }
        else
        {
            PeopleButton(510, 890, 430);
            Button("Return to title", 980, 890, 430, 81, () => Show("title"));
        }
    }

    void EndingPage()
    {
        var ending = model.Ending;
        Art("forest_night", 0, 0, 1920, 1080, false);
        Paper(288, 85, 1344, 918);
        Label($"Day {model.DayNumber}     •     {ending.stars} / 3 stars", 410, 150, 1100, 60, 34, PageAccent, Centered);
        Heading(ending.title, 397, 225, 1126, 100, 72);
        Panel(510, 350, 900, 4, PageAccent);
        Cut("book_sprites_talking", 490, 407, 225, 345);
        Label(ending.body, 775, 380, 655, 275, 38, PageInk);
        Label($"Debt paid   {model.State.debtPaid} gold", 775, 670, 655, 55, 31, PageAccent);
        Label($"Gold remaining   {model.State.gold}", 775, 730, 655, 55, 31, PageAccent);
        Button("Return to title", 745, 854, 430, 81, () => Show("title"));
    }
}
