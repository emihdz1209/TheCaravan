using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class CaravanGame
{
    static readonly Color StationInk = new Color32(48, 30, 48, 255);
    static readonly Color StationPaper = new Color32(246, 227, 192, 255);
    static readonly Color StationPlum = new Color32(49, 36, 64, 250);
    static readonly Color StationTeal = new Color32(39, 86, 84, 255);
    static readonly Color StationGold = new Color32(244, 203, 134, 255);
    string shelf = "Effect";
    Text stationClock;
    int stationSecond = -1;
    CaravanModel warnedJourney;
    int warnedCustomer = -1;

    void UpdateStation()
    {
        if (model == null || (view != "counter" && view != "brew")) return;
        if (model.Tick(Time.unscaledDeltaTime))
        {
            PlaySettlement();
            Show("counter");
            return;
        }
        if (stationClock == null || model.State.phase != "accepted") return;
        if (model.State.remaining <= 10 && (warnedJourney != model || warnedCustomer != model.VisitIndex))
        {
            sound.Play(CaravanCue.TimerWarning);
            warnedJourney = model;
            warnedCustomer = model.VisitIndex;
        }
        int second = Mathf.Max(0, Mathf.CeilToInt(model.State.remaining));
        if (second == stationSecond) return;
        stationSecond = second;
        stationClock.text = $"Service   {second / 60}:{second % 60:00}";
        stationClock.color = second <= 10 ? new Color32(255, 172, 157, 255) : StationPaper;
    }

    void ChangeStation(string next)
    {
        model.Go(next == "brew" ? "brewing" : "counter");
        if (view != next) sound.Play(CaravanCue.StationTransition);
        if (view != next && model.TutorialActive) sound.Play(CaravanCue.BookOpen);
        Show(next);
    }

    void StationHeader(bool lab)
    {
        Panel(32, 28, 415, 71, StationPlum);
        Label("Day " + model.DayNumber + (lab ? "   /   Brewing room" : "   /   The counter"), 51, 31, 380, 61, 32, StationPaper);
        Panel(1500, 28, 388, 71, StationPlum);
        Cut("money (coins)", 1521, 45, 67, 34);
        Label($"{model.State.gold} gold", 1605, 34, 257, 57, 34, StationGold, TextAnchor.MiddleRight);

        stationClock = null;
        stationSecond = -1;
        if (model.TutorialActive) return;
        if (model.State.phase != "accepted") return;
        Panel(800, 28, 320, 71, StationPlum);
        Cut("hourglass", 816, 37, 41, 49);
        int second = Mathf.CeilToInt(model.State.remaining);
        stationClock = Label($"Service   {second / 60}:{second % 60:00}", 868, 35, 230, 55, 32, StationPaper);
    }

    string StationPotionName(int row, bool temporary)
    {
        var recipe = model.Recipe(row);
        if (recipe == null) return "Empty";
        string name = recipe.failed ? "Failed Potion" : recipe.name;
        return temporary && !recipe.failed ? name + " · temporary" : name;
    }

    void OrderTicket()
    {
        var state = model.State;
        Cut("order", 1450, 114, 448, 642);
        Panel(1515, 271, 319, 368, StationPaper);
        bool settled = state.phase == "reaction" && state.settlements.Count > 0;
        Label(settled ? "Receipt" : "Order ticket", 1533, 274, 282, 55, 33, StationInk, TextAnchor.MiddleCenter);
        Panel(1543, 333, 262, 2, StationInk);
        if (settled)
        {
            var receipt = state.settlements[state.settlements.Count - 1];
            string grade = receipt.grade == CaravanServiceGrade.Refused ? "Service refused" : receipt.grade + " service";
            Label(grade, 1532, 339, 286, 46, 30, StationTeal, TextAnchor.MiddleCenter).font = displayFont;
            Label(model.Character.name, 1532, 385, 286, 36, 25, StationInk, TextAnchor.MiddleCenter);
            var entries = new List<string>();
            if (receipt.perfectElement) entries.Add("Perfect Element");
            else if (receipt.fastBrew) entries.Add("Fast brew");
            if (receipt.payment > 0) entries.Add($"Payment   +{receipt.payment}");
            if (receipt.refund > 0) entries.Add($"Refund   −{receipt.refund}");
            if (receipt.fine > 0) entries.Add($"Fine   −{receipt.fine}");
            if (receipt.tip > 0) entries.Add($"Tip   +{receipt.tip}");
            if (!string.IsNullOrEmpty(receipt.reward)) entries.Add(receipt.reward);
            if (entries.Count == 0) entries.Add("No charge");
            Label(string.Join("\n", entries), 1534, 426, 281, 192, 27, StationInk, TextAnchor.UpperCenter);
            return;
        }
        bool hasOrder = state.phase == "accepted" || state.phase == "requested";
        Label(hasOrder ? model.Character.name : "No active order", 1531, 347, 286, 57, 27, StationInk, TextAnchor.MiddleCenter);
        if (hasOrder)
            Label(model.Customer.request, 1535, 405, 280, 132, 25, StationInk, TextAnchor.UpperCenter);
        string bottle = state.bottledRow > 0 ? StationPotionName(state.bottledRow, state.bottledTemporary) : "Empty";
        Label("Bottle", 1531, 535, 286, 36, 23, StationInk, TextAnchor.MiddleCenter);
        Label(bottle, 1530, 571, 288, 58, 24, StationInk, TextAnchor.UpperCenter);
    }

    void DrawVisitor()
    {
        var pose = model.Profile;
#if UNITY_EDITOR
        if (pose.id == "rehearsal-post")
        {
            Cut("order", 650, 62, 750, 825);
            Panel(745, 227, 436, 420, StationPaper);
            Label("By special delivery", 755, 257, 416, 57, 31, PageAccent, Centered).fontStyle = FontStyle.Italic;
            Heading(model.Character.name, 753, 322, 420, 108, 52);
            Panel(809, 448, 305, 3, PageAccent);
            Cut("Feather", 903, 466, 120, 90);
            Label(model.UnderDecree ? "Royal decree" : model.Customer.price + " gold",
                779, 557, 368, 60, 34, StationTeal, Centered);
            return;
        }
#endif
        string art = model.State.phase switch
        {
            "dialogue" => pose.introduction,
            "reaction" => model.State.lastOutcome switch
            {
                "correct" => pose.correct,
                "refused" => pose.refused,
                _ => pose.failed
            },
            _ => pose.request
        };
        CharacterArt(art, pose.x, pose.y, pose.width, pose.height, model.VisitIndex);
    }

    void Counter()
    {
        var state = model.State;
        string phase = state.phase;
        Art(model.Customer.background, 0, 0, 1920, 1080);
        Art("curtain", 0, 0, 1920, 1080);
        if (phase != "waiting") DrawVisitor();
        CharacterArt("book_sprites_talking", 17, 170, 270*2, 441*2, 3);
        Art("counter", 0, 0, 1920, 1080);
        Button("Recipe book", 116, 628, 284, 61, OpenBook, cue: CaravanCue.None);
        Hotspot("Open the talking book", 57, 670, 270*2, 408*2, OpenBook, cue: CaravanCue.None);
        Cut("crucible to potion making", 56, 765, 232, 205);
        Button("Brewing room", 37, 977, 275, 65, () => ChangeStation("brew"), cue: CaravanCue.None).interactable =
            phase != "reaction";
        if (phase != "reaction") Hotspot("Enter the brewing room", 56, 765, 232, 205, () => ChangeStation("brew"),
            cue: CaravanCue.None);

        OrderTicket();
        Cut("dialogue", 297, 694, 1233, 383);
        string dialogue = phase switch
        {
            "waiting" => "The counter is yours. Welcome the next visitor, or take a moment to experiment in the brewing room.",
            "dialogue" => model.Customer.dialogue[state.dialogueIndex],
            "requested" => state.reconsidering ? model.Customer.secondRequest : model.Customer.request,
            "accepted" when model.CanServe => "Your bottle is ready. Will you give it to this customer?",
            "accepted" => "The order is open. Prepare a potion in the brewing room, then bring the bottle to the counter.",
            "reaction" => state.reaction,
            _ => ""
        };
        // The scroll curls at both ends. Keep text and choices within its painted body.
        string speaker = phase == "waiting" ? "Prof. Glossaric" : model.Character.name;
        int separator = phase == "dialogue" ? dialogue.IndexOf("  ·  ", StringComparison.Ordinal) : -1;
        if (separator >= 0)
        {
            speaker = dialogue.Substring(0, separator);
            dialogue = dialogue.Substring(separator + 5);
        }
        Label(speaker, 521, 775, 780, 48, 34, StationInk).font = displayFont;
        var line = Label(dialogue, 521, 824, 778, 122, 30, StationInk, TextAnchor.UpperLeft);
        line.resizeTextForBestFit = true;
        line.resizeTextMinSize = 23;
        line.resizeTextMaxSize = 30;
        CounterChoices(phase);
        StationHeader(false);
    }

    void CounterChoices(string phase)
    {
        void AdvanceCustomer()
        {
            model.Advance();
            var cue = phase switch
            {
                "waiting" => CaravanCue.CustomerArrival,
                "dialogue" => CaravanCue.DialogueAdvance,
                "reaction" when model.State.phase == "summary" && model.State.satisfied > 0 => CaravanCue.OrderComplete,
                "reaction" => CaravanCue.CustomerDeparture,
                _ => CaravanCue.None
            };
            sound.Play(cue);
            Show(model.State.phase is "summary" or "ending" ? model.State.phase : "counter");
        }
        switch (phase)
        {
            case "waiting":
            case "dialogue":
            case "reaction":
                string next = phase == "waiting" ? "Welcome visitor" : "Continue";
                Button(next, 704, 951, 360, 59, AdvanceCustomer, cue: CaravanCue.None);
                break;
            case "requested":
                Button(model.UnderDecree ? "Obey the decree" : "Take order", model.UnderDecree ? 704 : 529, 951, 342, 59, () => { model.Accept(); ChangeStation("brew"); },
                    cue: CaravanCue.None);
                if (!model.UnderDecree)
                    Button("Decline", 887, 951, 342, 59, () => SettleCustomer(model.Refuse), cue: CaravanCue.None);
                break;
            case "accepted":
                if (model.CanServe)
                    Button("Give potion", 529, 951, 342, 59, () => SettleCustomer(model.Serve),
                        cue: CaravanCue.None);
                else
                    Button("Prepare potion", 529, 951, 342, 59, () => ChangeStation("brew"),
                        cue: CaravanCue.None);
                if (!model.UnderDecree)
                    Button("Withhold service", 887, 951, 342, 59, () => SettleCustomer(model.Refuse), cue: CaravanCue.None);
                break;
        }
    }

    void SettleCustomer(Action settle)
    {
        int previousCount = model.State.settlements.Count;
        settle();
        if (model.State.settlements.Count > previousCount) PlaySettlement();
        Show("counter");
    }

    void PlaySettlement()
    {
        var settlements = model.State.settlements;
        var receipt = settlements[settlements.Count - 1];
        bool female = model.Profile.voice == "female";
        if (model.Profile.id != "rehearsal-post") sound.Play(receipt.outcome switch
        {
            "correct" => female ? CaravanCue.HappyFemale : CaravanCue.HappyMale,
            "wrong" or "failed" => female ? CaravanCue.AngryFemale : CaravanCue.AngryMale,
            _ => CaravanCue.Refused
        });
        if (receipt.refund > 0 || receipt.fine > 0)
            sound.Play(CaravanCue.CoinPenalty, .25f);
        else if (receipt.payment > 0 || receipt.tip > 0)
            sound.Play(CaravanCue.CoinReceive, .25f);
        if (!string.IsNullOrEmpty(receipt.reward))
            sound.Play(CaravanCue.RewardIngredient, .55f);
    }

    string heldMaterial, heldSource, stationMessage;
    CaravanModel workbenchOwner;

    void Brewery()
    {
        if (workbenchOwner != model)
        {
            workbenchOwner = model;
            heldMaterial = heldSource = stationMessage = null;
            shelf = "Effect";
        }
        Art("table", 0, 0, 1920, 1080);
        var state = model.State;
        bool mixed = state.brewedRow > 0 || state.bottledRow > 0 || !CanUseStation();
        Cut("fire", 255, 575, 175, 152);
        var cauldron = Cut("crucible", 80, 401, 568, 241);
        Cut("bellow", 75, 626, 198, 77);
        if (!mixed)
        {
            var add = Hotspot("Add to cauldron", 82, 398, 560, 249,
                () => DropHeld(CaravanModel.Cauldron), cauldron, CaravanCue.None);
            add.gameObject.AddComponent<CaravanDropZone>().destination = CaravanModel.Cauldron;
        }
        PreparationTool("Dry", model.ToolOutput("Dry") != null ? "dryer (working)" : "dryer (empty)", 42, mixed);
        PreparationTool("Crush", "mortar", 257, mixed);
        PreparationTool("Extract", "extraction", 472, mixed);

        // The ingredient cupboard stays clear of the order ticket at all three shelf sizes.
        Panel(718, 134, 714, 584, StationPlum);
        Label("Ingredient cupboard", 749, 147, 379, 56, 40, StationPaper).font = displayFont;
        if (!model.TutorialActive)
            Button(state.infiniteIngredients ? "Infinite stock · On" : "Infinite stock · Off", 1137, 148, 264, 54, () =>
            {
                heldMaterial = heldSource = null;
                stationMessage = model.SetInfiniteIngredients(!state.infiniteIngredients)
                    ? null : "Clear the workbench before switching to limited stock.";
                Show("brew");
            }, 26);
        string visibleShelf = model.TutorialActive ? CurrentLessonFocus switch
        {
            LessonFocus.Target => "Target",
            LessonFocus.Element => "Element",
            _ => "Effect"
        } : shelf;
        for (int i = 0; i < 3; i++)
        {
            string category = i == 0 ? "Effect" : i == 1 ? "Target" : "Element";
            float x = 748 + i * 219;
            Button(category, x, 216, 207, 62, () => { shelf = category; Show("brew"); });
            if (visibleShelf == category) Panel(x + 12, 273, 183, 5, StationGold);
        }
        int slot = 0;
        foreach (string material in model.Materials(visibleShelf))
        {
            IngredientCard(material, slot++, mixed, visibleShelf);
        }
        OrderTicket();
        Button("Recipe book", 1531, 745, 287, 62, OpenBook, cue: CaravanCue.None);
        Cut("counter to caravan", 52, 815, 173, 168);
        Button("To counter", 38, 984, 246, 66, () => ChangeStation("counter"), cue: CaravanCue.None);
        Hotspot("Return to counter", 52, 815, 173, 160, () => ChangeStation("counter"), cue: CaravanCue.None);
        BrewStatus();
        StationHeader(true);
    }

    void HoldItem(string material, string source)
    {
        bool release = heldMaterial == material && heldSource == source;
        heldMaterial = release ? null : material;
        heldSource = release ? null : source;
        sound.Play(release ? CaravanCue.Cancel : CaravanCue.IngredientPickup);
        stationMessage = null;
        Show("brew");
    }

    void DropHeld(string destination)
    {
        if (string.IsNullOrEmpty(heldMaterial))
        {
            stationMessage = "Choose an ingredient first, or drag one here.";
            sound.Play(CaravanCue.Cancel);
            Show("brew");
            return;
        }
        DropItem(heldMaterial, heldSource, destination);
    }

    void DropItem(string material, string source, string destination)
    {
        stationMessage = model.MoveIngredient(material, source, destination);
        if (string.IsNullOrEmpty(stationMessage))
        {
            heldMaterial = heldSource = null;
            if (source != destination)
            {
                sound.Play(destination switch
                {
                    "Dry" => CaravanCue.Dry,
                    "Crush" => CaravanCue.Crush,
                    "Extract" => CaravanCue.Extract,
                    _ => CaravanCue.IngredientDrop
                });
            }
        }
        else sound.Play(CaravanCue.Cancel);
        Show("brew");
    }

    static string PortionArt(CaravanPortion portion)
    {
        if (portion.place == "Extract") return "Extraction";
        if (portion.prep == "Crush") return "Powder";
        if (portion.prep == "Dry") return portion.material + "_dried";
        return portion.extracted ? "Extraction" : portion.material;
    }

    void Draggable(string name, Image icon, float x, float y, float w, float h, string material, string source)
    {
        var hit = Hotspot(name, x, y, w, h, () => HoldItem(material, source), icon, CaravanCue.None);
        var drag = hit.gameObject.AddComponent<CaravanIngredientDrag>();
        drag.Configure(icon, destination => DropItem(material, source, destination),
            () => sound.Play(CaravanCue.IngredientPickup));
    }

    void PreparationTool(string action, string art, float x, bool locked)
    {
        var tool = Cut(art, x + 10, 111, 176, 132);
        Panel(x, 243, 195, 46, StationPlum);
        Label(action, x + 5, 244, 185, 42, 27, StationPaper, TextAnchor.MiddleCenter);
        if (!locked)
        {
            var hit = Hotspot(action, x, 112, 195, 176, () => DropHeld(action), tool, CaravanCue.None);
            hit.gameObject.AddComponent<CaravanDropZone>().destination = action;
        }

        var portion = model.ToolOutput(action);
        if (portion == null) return;
        bool held = heldSource == action && heldMaterial == portion.material;
        Panel(x, 296, 195, 96, held ? StationGold : StationPaper);
        var icon = Cut(PortionArt(portion), x + 5, 302, 63, 81);
        string finish = action == "Dry" ? "Dried" : action == "Crush" ? "Crushed" : "Extract";
        Label(finish, x + 71, 299, 119, 30, 21, StationTeal);
        Label(portion.material, x + 71, 328, 119, 60, 25, StationInk);
        if (!locked)
            Draggable("Collect " + action + " output", icon, x, 295, 195, 98, portion.material, action);
    }

    void IngredientCard(string material, int slot, bool locked, string visibleShelf)
    {
        float x = 748 + (slot % 3) * 219;
        float y = 296 + (slot / 3) * 202;
        int stock = model.Available(material);
        bool held = material == heldMaterial && heldSource == CaravanModel.Cupboard;
        bool needsRestock = !locked && model.CanRestockForTutorial(material);
        Panel(x, y, 205, 187, held ? StationGold : StationPaper);
        var icon = Cut(material, x + 38, y + 10, 126, needsRestock ? 74 : 92);
        Label(model.State.infiniteIngredients ? "∞" : stock.ToString(), x + 160, y + 4, 34, 36, 23, StationInk, TextAnchor.MiddleRight);
        Label(material, x + 6, y + (needsRestock ? 80 : 102), 193, 40, 26, StationInk, TextAnchor.MiddleCenter);
        if (visibleShelf != "Element")
            Label(model.Role(material), x + 6, y + (needsRestock ? 112 : 144), 193, 32, 21, StationTeal, TextAnchor.MiddleCenter);
        if (needsRestock)
        {
            var buy = Button($"Buy 1  ·  {model.RestockPrice} gold", x + 10, y + 145, 185, 32, () =>
            {
                if (model.Restock(material)) sound.Play(CaravanCue.CoinSpend);
                Show("brew");
            }, 20, CaravanCue.None);
            buy.name = "Restock " + material;
            buy.interactable = model.State.gold >= model.RestockPrice;
        }
        if (!locked && stock > 0)
            Draggable("Select " + material, icon, x, y, 205, 187, material, CaravanModel.Cupboard);
    }

    void BrewStatus()
    {
        var s = model.State;
        Panel(311, 747, 1121, 299, StationPlum);
        if (!CanUseStation())
        {
            Label("The customer is waiting to speak with you.", 359, 801, 1016, 66, 38, StationPaper);
            Button("Return to conversation", 605, 923, 519, 66, () => ChangeStation("counter"), cue: CaravanCue.None);
            return;
        }
        bool bottled = s.bottledRow > 0;
        bool brewed = s.brewedRow > 0;
        if (brewed || bottled)
        {
            int row = bottled ? s.bottledRow : s.brewedRow;
            Cut(bottled ? "bottles" : "crucible", 345, 798, 140, 131);
            Label(StationPotionName(row, bottled ? s.bottledTemporary : s.brewedTemporary),
                504, 777, 886, 69, 40, StationPaper);
            string result = model.Recipe(row).failed ? "The mixture failed." : "Formula recorded in your recipe book.";
            Label(result, 504, 854, 875, 47, 28, StationGold);
            if (bottled)
                Button("Take to counter", 522, 943, 368, 66, () => ChangeStation("counter"),
                    cue: CaravanCue.None);
            else
                Button("Bottle potion", 522, 943, 368, 66, () =>
                {
                    if (model.Bottle()) sound.Play(CaravanCue.Bottle);
                    Show("brew");
                }, cue: CaravanCue.None);
            Button("Discard", 909, 943, 310, 66, () => { model.Discard(); Show("brew"); },
                cue: CaravanCue.Cancel);
            return;
        }
        Label("In the crucible", 343, 759, 966, 49, 34, StationGold);
        int column = 0;
        foreach (string material in new[] {s.effect, s.target, s.element})
        {
            float x = 344 + column * 346;
            string role = column == 0 ? "Effect" : column == 1 ? "Target" : "Element · optional";
            column++;
            var portion = s.portions.Find(p => p.place == CaravanModel.Cauldron && p.material == material);
            if (portion == null)
            {
                Label(role, x + 4, 817, 321, 71, 26, StationPaper);
                continue;
            }
            Cut(PortionArt(portion), x + 3, 812, 83, 77);
            Label(material, x + 96, 810, 235, 47, 28, StationPaper);
            string prep = portion.prep == "Dry" ? "Dried" : portion.prep == "Crush" ? "Crushed" : "";
            if (portion.extracted) prep += prep.Length == 0 ? "Extract" : " · Extract";
            Label(prep, x + 97, 856, 230, 32, 21, StationGold);
        }
        string hint = stationMessage;
        if (string.IsNullOrEmpty(hint))
        {
            if (!string.IsNullOrEmpty(heldMaterial))
                hint = heldMaterial + " selected. Click a tool or the crucible.";
            else if (s.portions.Exists(p => p.place != CaravanModel.Cauldron))
                hint = "Drag the finished item beneath its tool into the crucible.";
            else if (s.portions.Count > 0)
                hint = "Adding another ingredient from the same shelf replaces the one in the crucible.";
            else hint = "Drag an ingredient to a tool or the crucible. You can also click an item, then its destination.";
        }
        Label(hint, 343, 906, 663, 112, 25, StationPaper);
        if (s.portions.Count > 0)
            Button("Clear workbench", 1065, 877, 309, 47, () => {
                model.ClearWorkbench();
                heldMaterial = heldSource = stationMessage = null;
                Show("brew");
            }, 23, CaravanCue.Cancel);
        var brew = Button("Brew potion", 1051, 935, 340, 76, BrewPotion, cue: CaravanCue.None);
        brew.interactable = model.HasBrewIngredients;
    }

    void BrewPotion()
    {
        int discovered = model.State.discoveries.Count;
        if (model.Brew())
        {
            sound.Play(CaravanCue.BrewStart);
            var recipe = model.Recipe(model.State.brewedRow);
            var result = recipe.failed ? CaravanCue.BrewFailed :
                model.State.discoveries.Count > discovered ? CaravanCue.RecipeDiscovered :
                model.State.brewedTemporary ? CaravanCue.BrewTemporary : CaravanCue.BrewSucceeded;
            sound.Play(result, .55f);
        }
        Show("brew");
    }

    bool CanUseStation() => model.CanBrew;
}

// A single hit area covers each illustrated processor and its label.
public sealed class CaravanDropZone : MonoBehaviour
{
    public string destination;
}

public sealed class CaravanIngredientDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Image source;
    Action<string> drop;
    Action pickup;
    Image ghost;

    public void Configure(Image image, Action<string> onDrop, Action onPickup)
    {
        source = image;
        drop = onDrop;
        pickup = onPickup;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        eventData.eligibleForClick = false;
        pickup();
        var go = new GameObject("Carried ingredient", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ghost = go.GetComponent<Image>();
        ghost.transform.SetParent(source.canvas.transform, false);
        ghost.sprite = source.sprite;
        ghost.preserveAspect = true;
        ghost.raycastTarget = false;
        ghost.rectTransform.sizeDelta = new Vector2(110, 110);
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghost == null) return;
        var canvas = (RectTransform)ghost.transform.parent;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(canvas, eventData.position, eventData.pressEventCamera, out var point))
            ghost.rectTransform.position = point;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        RemoveGhost();
        var hit = eventData.pointerCurrentRaycast.gameObject;
        var zone = hit ? hit.GetComponentInParent<CaravanDropZone>() : null;
        if (zone != null) drop(zone.destination);
    }

    void OnDisable() => RemoveGhost();

    void RemoveGhost()
    {
        if (ghost != null) Destroy(ghost.gameObject);
        ghost = null;
    }
}
