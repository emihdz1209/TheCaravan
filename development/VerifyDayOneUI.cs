// Run through Unity Pipeline script run while DayOne is in Play Mode.
// Each click raycasts the rendered button centre, then dispatches the uGUI pointer event.
using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class VerifyDayOneUI
{
    // Start each route from the title in a fresh Play Mode session.
    public static async Task<string> TutorialRoute() => string.Join("\n",
        await Start(), await TutorialBegin(), await TutorialOven(), await TutorialJournal(),
        await TutorialServe(), await TutorialContinueDay(), await TutorialSkip());

    public static async Task<string> ServiceRoute() => string.Join("\n",
        await Start(), await Processors(), await FilledTools(), await ClearTools(), await Counter(),
        await Request(), await TextFit(), await Brew(), await Finish(), await Refusals(), await AllServed());

    static async Task Click(string name)
    {
        int previousFrame = Time.frameCount;
        while (Time.frameCount < previousFrame + 2) await Task.Yield();
        Canvas.ForceUpdateCanvases();
        var button = UnityEngine.Object.FindObjectsByType<Button>()
            .FirstOrDefault(b => b.name == name && b.IsInteractable());
        if (!button) throw new Exception("Missing enabled button " + name);
        var rect = (RectTransform)button.transform;
        var pointer = new PointerEventData(EventSystem.current) {
            position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center)),
            button = PointerEventData.InputButton.Left };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count == 0 || hits[0].gameObject.GetComponentInParent<Button>() != button)
            throw new Exception("Occluded button " + name);
        ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
    }

    static async Task ClickAll(params string[] controls) { foreach (var label in controls) await Click(label); }
    static async Task Frames(int count)
    {
        int target = Time.frameCount + count;
        while (Time.frameCount < target) await Task.Yield();
        Canvas.ForceUpdateCanvases();
    }

    static Vector2 HitCentre(string name)
    {
        var control = UnityEngine.Object.FindObjectsByType<Button>().First(b => b.name == name && b.IsInteractable());
        var rect = (RectTransform)control.transform;
        var centre = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = centre }, hits);
        if (hits.Count == 0 || hits[0].gameObject.GetComponentInParent<Button>() != control)
            throw new Exception("The pointer cannot reach " + name);
        return centre;
    }

    // Exercise the Input System and EventSystem together, including Unity's physical drag threshold.
    static async Task Drag(Mouse mouse, string source, string target)
    {
        await Frames(2);
        var start = HitCentre(source);
        var end = HitCentre(target);
        async Task Move(Vector2 position, bool pressed, Vector2 delta)
        {
            var state = new MouseState { position = position, delta = delta }.WithButton(MouseButton.Left, pressed);
            InputSystem.QueueStateEvent(mouse, state);
            await Frames(2);
        }
        await Move(start, false, Vector2.zero);
        await Move(start, true, Vector2.zero);
        var middle = Vector2.Lerp(start, end, .5f);
        await Move(middle, true, middle - start);
        await Move(end, true, end - middle);
        await Move(end, false, Vector2.zero);
    }

    public static async Task<string> Processors()
    {
        await ClickAll("Open the caravan", "Brewing room", "Skip tutorial");
        var mouse = InputSystem.AddDevice<Mouse>("CaravanQA");
        try
        {
            await Frames(2);
            var tab = UnityEngine.Object.FindObjectsByType<Button>().First(b => b.name == "Effect");
            var tabCentre = HitCentre("Effect");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = tabCentre });
            await Frames(8);
            if (tab.transform.Find("Button face").localScale.x <= 1.001f || HitCentre("Effect") != tabCentre)
                throw new Exception("Button hover did not animate above its stationary hitbox");
            var raw = UnityEngine.Object.FindObjectsByType<Image>().Single(i => i.name == "Caterpillar");
            var iconCentre = HitCentre("Select Caterpillar");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = iconCentre });
            await Frames(8);
            if (raw.rectTransform.localScale.x <= 1.001f || HitCentre("Select Caterpillar") != iconCentre)
                throw new Exception("Ingredient hover did not animate above its stationary hitbox");
            await Drag(mouse,"Select Caterpillar","Target");
            if (CaravanModel.Load().State.portions.Count != 0)
                throw new Exception("An off-target drop reserved a portion");
            await Drag(mouse,"Select Caterpillar","Add to cauldron");
            await Click("Target");
            await Drag(mouse,"Select Bone","Extract");
            await Drag(mouse,"Collect Extract output","Add to cauldron");
            await Click("Element");
            await Drag(mouse,"Select Feather","Dry");
            await Drag(mouse,"Collect Dry output","Add to cauldron");
            await Click("Brew potion");
            var game = CaravanModel.Load();
            if (game.State.brewedRow != 6 || !game.State.brewedTemporary || !game.State.infiniteIngredients || game.Stock("Feather") != 4)
                throw new Exception("Dried Wings and independent extraction failed");
            await ClickAll("Discard","Effect");
            await Drag(mouse,"Select Caterpillar","Crush");
            await Drag(mouse,"Collect Crush output","Add to cauldron");
            await Click("Target");
            await Drag(mouse,"Select Pearl","Add to cauldron");
            await Click("Brew potion");
            if (CaravanModel.Load().State.brewedRow != 16) throw new Exception("Crushed Cloak Object failed");
            await ClickAll("Discard","Effect","To counter");
        }
        finally { InputSystem.RemoveDevice(mouse); }
        return "Dragged raw materials through all three processors and into the cauldron. Temporary Wings and Cloak Object discovered.";
    }
    static async Task Welcome()
    {
        await Click("Welcome visitor");
        while (UnityEngine.Object.FindObjectsByType<Button>().Any(b=>b.name=="Continue"))
            await Click("Continue");
    }
    public static async Task<string> Start()
    {
        CaravanModel.SavePathOverride = Path.Combine(Application.temporaryCachePath, "caravan-qa-" + Guid.NewGuid() + ".json");
        await ClickAll("Credits","Back to title","New Game","Read the scroll");
        return "Bank notice";
    }

    // Run on Windows immediately after Start, with the disposable QA path.
    public static async Task<string> LockedSave()
    {
        var model = LiveModel();
        using (File.Open(CaravanModel.SavePathOverride, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            await ClickAll("Open the caravan", "Welcome visitor", "Continue");
            await Task.Delay(1500);
            if (!model.SavePending || model.State.dialogueIndex != 1 || !HasText("Saving delayed"))
                throw new Exception("Expected a deferred autosave while holding the primary file open");
        }
        await Task.Delay(900);
        await Frames(3);
        var saved = CaravanModel.Load();
        if (model.SavePending || HasText("Saving delayed") || saved.State.phase != "dialogue" ||
            saved.State.dialogueIndex != 1) throw new Exception("Delayed save did not recover the latest dialogue");
        return "Windows primary file lock, warning, continued dialogue and automatic recovery passed";
    }
    public static async Task<string> Counter()
    {
        if (CaravanModel.Load().State.phase == "notice") await Click("Open the caravan");
        await Click("Brewing room");
        if (LiveModel().TutorialActive) await Click("Skip tutorial");
        await ClickAll("Effect","Select Caterpillar","Add to cauldron","Target","Select Bone","Add to cauldron","Brew potion","Recipe book","Close book","Discard","To counter");
        await Click("Welcome visitor");
        var game = CaravanModel.Load();
        while (game.State.dialogueIndex < game.Customer.dialogue.Length - 1)
        {
            await Click("Continue");
            game = CaravanModel.Load();
        }
        return "Gardener's full dialogue visible";
    }

    public static async Task<string> Request()
    {
        await Click("Continue");
        return "Elf at counter, untimed row 2 unlocked";
    }

    public static async Task<string> FilledTools()
    {
        await ClickAll("Brewing room", "Effect", "Select Dragon Tooth", "Crush", "Select Crystal Dew", "Extract",
            "Element", "Select Sunflower", "Dry");
        var state = CaravanModel.Load();
        if (state.ToolOutput("Dry")?.material != "Sunflower" || state.ToolOutput("Crush")?.material != "Dragon Tooth"
            || state.ToolOutput("Extract")?.material != "Crystal Dew") throw new Exception("Missing prepared portion");
        return "Three outputs held on the workbench across a save/load";
    }

    public static async Task<string> ClearTools()
    {
        await ClickAll("Clear workbench", "Effect", "To counter");
        return "Workbench cleared";
    }
    public static async Task<string> Brew()
    {
        await ClickAll("Take order","Infinite stock · On","Effect","Select Dragon Tooth","Add to cauldron","Target","Select Moss","Extract","Collect Extract output","Add to cauldron","Brew potion");
        return "Temporary Growth in crucible";
    }

    static CaravanModel LiveModel()
    {
        var game = UnityEngine.Object.FindAnyObjectByType<CaravanGame>();
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        return (CaravanModel)typeof(CaravanGame).GetField("model", flags).GetValue(game);
    }

    static bool HasText(string text) => UnityEngine.Object.FindObjectsByType<Text>().Any(label => label.text.Contains(text));

    public static async Task<string> TutorialBegin()
    {
        await Click("Open the caravan");
        await Welcome();
        await Click("Take order");
        var model = LiveModel();
        float remaining = model.State.remaining;
        await Task.Delay(500);
        if (!model.TutorialActive || model.State.tutorial != CaravanTutorial.Reading ||
            model.State.remaining != remaining || !HasText("Timer paused"))
            throw new Exception("The lesson did not pause the real order clock");
        return $"Opening lesson and paused timer at {Screen.width}×{Screen.height}";
    }

    static async Task BrewRow(int row)
    {
        var recipe = LiveModel().Recipe(row);
        await ClickAll("Effect", "Select " + recipe.effect);
        if (!string.IsNullOrEmpty(recipe.prep)) await ClickAll(recipe.prep, "Collect " + recipe.prep + " output");
        await ClickAll("Add to cauldron", "Target",
            "Select " + recipe.target, "Add to cauldron");
        if (!string.IsNullOrEmpty(recipe.element)) await ClickAll("Element", "Select " + recipe.element, "Add to cauldron");
        await Click("Brew potion");
    }

    static async Task ReadTo(int page)
    {
        var model = LiveModel();
        var clock = model.State.remaining;
        while (model.State.tutorialLine <= page)
        {
            await Frames(2);
            var labels = UnityEngine.Object.FindObjectsByType<Text>();
            var line = labels.Single(t => t.supportRichText && t.alignment == TextAnchor.MiddleLeft);
            if (line.cachedTextGenerator.characterCountVisible < line.text.Replace("<b>", "").Replace("</b>", "").Length)
                throw new Exception("Scroll text clipped on line " + model.State.tutorialLine);
            if (model.State.remaining != clock || model.State.discoveries.Count != 0 ||
                UnityEngine.Object.FindObjectsByType<Button>().Any(b => b.name == "To counter" && b.IsInteractable()))
                throw new Exception("Background controls, timer, or journal changed during the lesson");
            if (model.State.tutorialLine == page) break;
            await Click("Next");
        }
    }

    public static async Task<string> TutorialOven()
    {
        await ClickAll("Next", "Back");
        if (CaravanModel.Load().State.tutorialLine != 0) throw new Exception("Back failed");
        await ReadTo(10);
        return "Oven spotlight; category and Element pages fit the scroll";
    }

    public static async Task<string> TutorialJournal()
    {
        await ReadTo(17);
        if (!HasText("Ingredient notes") || !HasText("No discoveries yet") || HasText("Fertility/Growth"))
            throw new Exception("The journal preview did not match an empty player journal");
        return "Actual ingredient and discovery pages visible; all processor dialogue fit";
    }

    public static async Task<string> TutorialServe()
    {
        await ReadTo(19);
        float clock = LiveModel().State.remaining;
        await Click("Back to the table");
        await Frames(5);
        if (LiveModel().TutorialActive || LiveModel().State.remaining >= clock || !HasText("Well? The cauldron is ready"))
            throw new Exception("The workbench or timer did not resume");
        await BrewRow(134);
        await ClickAll("Bottle potion", "Take to counter", "Give potion");
        var model = CaravanModel.Load();
        if (model.State.tutorial != CaravanTutorial.Completed || model.State.settlements.Count != 1 ||
            model.State.lastOutcome != "correct" || model.State.discoveries.Count != 1)
            throw new Exception("Independent brewing, discovery or delivery failed after the lesson");
        return "21 lines passed, ordinary brewing and timed Elf delivery completed";
    }

    public static async Task<string> TutorialContinueDay()
    {
        await Click("Continue");
        await Welcome();
        await Click("Take order");
        var satyr = LiveModel();
        float time = satyr.State.remaining;
        await Task.Delay(350);
        if (satyr.TutorialActive || satyr.State.remaining >= time) throw new Exception("The next order is paused");
        await ClickAll("To counter", "Withhold service", "Continue");
        await DeclineExtras();
        await Welcome();
        await ClickAll("Take order", "Recipe book");
        if (!HasText("Fertility/Growth") && UnityEngine.Object.FindObjectsByType<Button>()
            .Any(b => b.name == "Next" && b.IsInteractable())) await Click("Next");
        if (!HasText("Fertility/Growth")) throw new Exception("The journal lost the Elf's discovery");
        await Click("Close book");
        await BrewRow(134);
        await ClickAll("Bottle potion", "Take to counter", "Give potion", "Continue", "Read tomorrow’s paper");
        var save = CaravanModel.Load();
        if (!save.State.flags.Contains("thumbelina.born") || save.State.phase != "news" || save.State.tutorial != CaravanTutorial.Completed ||
            save.State.discoveries.Count(row => row == 134) != 1) throw new Exception("Discovery did not carry into the later order");
        return "Satyr timed normally and the woman used the Elf’s saved discovery";
    }

    public static async Task<string> TutorialSkip()
    {
        await ClickAll("Return to title", "New Game", "New Game", "Read the scroll", "Open the caravan");
        await Welcome();
        await ClickAll("Take order", "Next");
        var game = LiveModel();
        float before = game.State.remaining;
        int balance = game.State.gold;
        await Click("Skip tutorial");
        await Task.Delay(350);
        if (game.TutorialActive || game.State.remaining >= before || !string.IsNullOrEmpty(game.State.effect) ||
            game.State.gold != balance || game.State.discoveries.Count != 0 || game.State.settlements.Count != 0 ||
            CaravanModel.Load().State.tutorial != CaravanTutorial.Skipped)
            throw new Exception("Skip changed the order or failed to resume timing");
        return "Skip saved, the active clock resumed and the order, balance and discoveries stayed intact";
    }

    // Use the actual rendered dialogue box and all authored branches at the current Game view resolution.
    public static async Task<string> TextFit()
    {
        var text = UnityEngine.Object.FindObjectsByType<Text>().Single(t=>t.alignment==TextAnchor.UpperLeft &&
            t.text=="Make my flower bloom");
        string original = text.text;
        int samples = 0;
        int smallest = int.MaxValue;
        try
        {
            var campaign = CaravanContent.Load();
            foreach (var customer in campaign.FirstDay.customers.Concat(campaign.RegularOrders))
            {
                var lines = customer.dialogue.Concat(new[]{customer.request,customer.success,customer.wrong,customer.failure,
                    customer.timeout,customer.refusal});
                foreach (var raw in lines)
                {
                    text.text = raw.Contains("  ·  ") ? raw.Substring(raw.IndexOf("  ·  ",StringComparison.Ordinal)+5) : raw;
                    await Frames(2);
                    if (text.cachedTextGenerator.characterCountVisible < text.text.Length)
                        throw new Exception("Dialogue truncated: " + text.text);
                    smallest = Math.Min(smallest,text.cachedTextGenerator.fontSizeUsedForBestFit);
                    samples++;
                }
            }
        }
        finally { text.text = original; }
        return $"{samples} dialogue and outcome strings fit at {Screen.width}x{Screen.height}. Smallest font size rendered: {smallest}px.";
    }
    static async Task DeclineExtras()
    {
        while (LiveModel().State.phase == "waiting" && LiveModel().Character.kind == "regular")
        {
            await Welcome();
            await ClickAll("Decline", "Continue");
        }
        if (LiveModel().Customer.id != "lady") throw new Exception("Missing scheduled lore visit");
    }

    public static async Task<string> Finish()
    {
        await ClickAll("Recipe book","Close book","Bottle potion","Take to counter","Give potion","Continue");
        await Welcome();
        await ClickAll("Decline","Continue");
        await DeclineExtras();
        await Welcome();
        await ClickAll("Take order","Effect","Select Dragon Tooth","Add to cauldron","Target","Select Moss","Add to cauldron","Brew potion","Bottle potion",
            "Take to counter","Give potion","Continue","Buy ingredients","Buy 1","Return to ledger","Read tomorrow’s paper","Return to title","Continue");
        var save = CaravanModel.Load().State;
        if (!HasText("A daughter as small as a thumb") || save.phase != "news" || !save.flags.Contains("thumbelina.born") || save.satisfied != 2 || !save.discoveries.Contains(2)
              || !save.discoveries.Contains(134) || save.spent != 2) throw new Exception("Unexpected restored state");
        await CheckPeople("May return", "Back to paper");
        return "Positive newspaper and relationship restored from Continue. Gold=" + save.gold;
    }

    static async Task CheckPeople(string status, string back)
    {
        await Click("People met");
        var game = LiveModel();
        var person = game.Relationships.Met.Single();
        var profile = game.LastProfile(person);
        var pose = person.Lost ? profile.refused : profile.correct;
        if (!HasText("Elderly woman") || !HasText(status) || !HasText("Last service  •  " + person.Last.grade) ||
            !UnityEngine.Object.FindObjectsByType<Image>().Any(i => i.name == pose && i.sprite))
            throw new Exception("Unexpected relationship ledger for " + status);
        await Click(back);
    }

    // A fresh disposable store per run. Use the actual staged content with its Editor-only bindings.
    public static Task<string> DarkRehearsal() => Rehearse(true);
    public static Task<string> NormalRehearsal() => Rehearse(false);

    static async Task CheckDraftText(CaravanCampaign campaign, bool news)
    {
        var current = LiveModel();
        var label = UnityEngine.Object.FindObjectsByType<Text>().First(t => news
            ? t.text == current.Newspaper.body
            : t.alignment == TextAnchor.UpperLeft && t.text == current.Customer.request);
        var days = Enumerable.Range(2,9).Select(n => campaign.Day("day-" + n)).Append(campaign.Day("day-10-dark"));
        var samples = news ? days.SelectMany(d => d.news.Select(a => a.body)) :
            days.SelectMany(d => d.customers.SelectMany(v => v.dialogue.Concat(new[] { v.request,
                v.secondRequest, v.success, v.wrong, v.failure, v.refusal, v.timeout })));
        string original = label.text;
        try
        {
            foreach (var raw in samples.Where(t => !string.IsNullOrEmpty(t)).Distinct())
            {
                int split = raw.IndexOf("  ·  ", StringComparison.Ordinal);
                label.text = split < 0 ? raw : raw.Substring(split + 5);
                await Frames(2);
                if (label.cachedTextGenerator.characterCountVisible < label.text.Length)
                    throw new Exception("Staged text clipped at " + Screen.width + "px   " + raw);
            }
        }
        finally { label.text = original; }
    }

    static async Task<string> Rehearse(bool dark)
    {
        var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("CaravanRehearsal")).First(t => t != null);
        var snap = type.GetMethod("Snapshot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null,null);
        var campaign = (CaravanCampaign)snap.GetType().GetProperty("Campaign").GetValue(snap);
        var path = Path.Combine(Application.temporaryCachePath, "staged-" + Guid.NewGuid() + ".json");
        var host = UnityEngine.Object.FindAnyObjectByType<CaravanGame>();
        host.OpenRehearsal(campaign, path);
        await ClickAll("New Game","Read the scroll","Open the caravan");
        int count = 0;
        for (int day = 1; day <= 10; day++)
        {
            var game = LiveModel();
            if (game.DayNumber != day || !game.State.fullCampaign) throw new Exception("Wrong day " + day);
            while (game.State.phase == "waiting")
            {
                await Welcome();
                var visit = game.Customer;
                if (day == 2 && game.VisitIndex == 0 && dark)
                {
                    await Frames(7);
                    ScreenCapture.CaptureScreenshot(Path.GetFullPath("development/evidence/rehearsal-letter.png"));
                    await Frames(8);
                    await CheckDraftText(campaign, false);
                }
                if (!dark && visit.id == "rose-prince")
                {
                    await Click("Decline");
                    if (!game.UnderDecree || !HasText("royal decree")) throw new Exception("Royal decree missing");
                }
                if (!dark && game.Character.villain)
                {
                    await Click("Decline");
                    if (game.State.phase == "requested") await Click("Decline");
                }
                else
                {
                    await Click(game.UnderDecree ? "Obey the decree" : "Take order");
                    if (game.TutorialActive) await Click("Skip tutorial");
                    var recipe = Enumerable.Range(2,288).Select(game.Recipe).First(r => !r.failed && r.name == visit.acceptedEffect);
                    await BrewRow(recipe.row);
                    await ClickAll("Bottle potion","Take to counter","Give potion");
                    var last = game.State.settlements.Last();
                    if (last.outcome != "correct" || (game.UnderDecree && last.payment + last.tip != 0))
                        throw new Exception("Incorrect delivery " + visit.id);
                }
                await Click("Continue");
                count++;
            }
            if (game.State.phase != "summary") throw new Exception("Expected ledger");
            if (day == 10) break;
            await Click("Read tomorrow’s paper");
            if (!HasText(game.Newspaper.headline)) throw new Exception("Wrong newspaper");
            if (day == 2 && dark) await CheckDraftText(campaign, true);
            if (day == 5) await ClickAll("Return to title","Continue");
            await Click("Open Day " + (day + 1));
        }
        await Click("Meet the bank");
        var finished = LiveModel();
        var state = finished.State;
        var result = finished.Ending.id;
        if (state.dayId != (dark ? "day-10-dark" : "day-10") || result != (dark ? "dark-magician" : "magician") ||
            count != state.settlements.Count || !state.settlements.Any(s => s.characterId == "dorothy"))
            throw new Exception("Unexpected finale " + state.dayId + " " + result + " gold " + state.gold);
        await ClickAll("Return to title", "Continue");
        if (LiveModel().Ending.id != result || state.gold != LiveModel().State.gold) throw new Exception("Ending changed");
        return result + ", " + count + " receipts, Dorothy, newspaper and ending reload, " + state.gold + " left";
    }

    public static async Task<string> PeopleRoute()
    {
        var result = await RegularRoute();
        await ClickAll("Return to title", "Continue", "People met");
        await Frames(8);
        if (!HasText("May return") || !HasText("Last service  •  Incredible"))
            throw new Exception("Unexpected saved relationship");
        string image = Path.GetFullPath("development/evidence/people-met.png");
        ScreenCapture.CaptureScreenshot(image);
        await Frames(10);
        await Click("Back to paper");
        return result + ". Restored people page at " + image;
    }

    // Only the Editor checks assembly has the simulated orders. Never change the release manifest.
    public static async Task<string> CampaignRoute()
    {
        var host = UnityEngine.Object.FindAnyObjectByType<CaravanGame>();
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var fixture = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("CaravanModelChecks"))
            .First(t => t != null).GetMethod("PreviewCampaign");
        CaravanModel.SavePathOverride = Path.Combine(Application.temporaryCachePath, "caravan-ten-" + Guid.NewGuid() + ".json");
        var results = new List<string>();
        foreach (var route in new[] { "newspaper", "scammer", "tramp", "dark-magician", "magician" })
        {
            var game = (CaravanModel)fixture.Invoke(null, new object[] { CaravanModel.SavePathOverride, route });
            typeof(CaravanGame).GetField("model", flags).SetValue(host, game);
            string screen = game.State.phase == "reaction" ? "counter" : game.State.phase;
            typeof(CaravanGame).GetMethod("Show", flags).Invoke(host, new object[] { screen });
            if (route == "newspaper")
            {
                await Click("Open Day 2");
                if (game.DayNumber != 2 || !HasText("Day 2") || game.State.phase != "waiting")
                    throw new Exception("Campaign newspaper did not open Day 2");
                await Click("Welcome visitor");
                continue;
            }
            await Click(route == "scammer" ? "Continue" : "Meet the bank");
            await Frames(4);
            if (game.Ending?.id != route || !HasText(game.Ending.title) || !HasText(game.Ending.body) ||
                !HasText(game.Ending.stars + " / 3 stars") || !HasText("Gold remaining   " + game.State.gold))
                throw new Exception("Incorrect ending page for " + route);
            results.Add(game.Ending.title + " " + game.Ending.stars + "/3");
            if (route == "dark-magician")
            {
                ScreenCapture.CaptureScreenshot(Path.GetFullPath("development/evidence/campaign-ending-test.png"));
                await Frames(10);
            }
            await Click("Return to title");
        }
        return "Campaign newspaper opened Day 2. " + string.Join(", ", results);
    }

    public static async Task<string> Refusals()
    {
        await ClickAll("Return to title","New Game","New Game","Read the scroll","Open the caravan");
        int count = 3 + LiveModel().State.regularVisits.Count;
        for (int i = 0; i < count; i++)
        {
            await Welcome();
            await ClickAll("Decline","Continue");
        }
        await CheckPeople("Will not return", "Back to ledger");
        await Click("Read tomorrow’s paper");
        var state = CaravanModel.Load().State;
        if (!HasText("An empty flowerpot") || state.phase != "news" || state.flags.Contains("thumbelina.born") || state.settlements.Count != count || state.satisfied != 0)
            throw new Exception("Unexpected refusal branch");
        return count + " refusals, empty flowerpot newspaper, balance " + state.gold;
    }

    public static async Task<string> AllServed()
    {
        await ClickAll("Return to title","New Game","New Game","Read the scroll","Open the caravan");
        return await ServeQueue();
    }

    // Seed only the disposable file. Continue must read the saved lineup from disk.
    public static async Task<string> RegularRoute()
    {
        CaravanModel.SavePathOverride = Path.Combine(Application.temporaryCachePath, "caravan-qa-" + Guid.NewGuid() + ".json");
        var campaign = CaravanContent.Load();
        var state = Enumerable.Range(0, 100).Select(seed => campaign.Begin(new System.Random(seed)))
            .First(s => s.regularVisits.Count == 2);
        new CaravanSaveStore(CaravanModel.SavePathOverride).Write(state);
        await ClickAll("Credits", "Back to title", "Continue", "Read the scroll", "Open the caravan");
        var saved = state.regularVisits.Select(v => v.orderId);
        if (!saved.SequenceEqual(LiveModel().State.regularVisits.Select(v => v.orderId)))
            throw new Exception("Continue changed regular orders");
        return string.Join(", ", saved) + " restored. " + await ServeQueue();
    }

    static async Task<string> ServeQueue()
    {
        int extra = LiveModel().State.regularVisits.Count;
        int count = 3 + extra;
        for (int i = 0; i < count; i++)
        {
            await Welcome();
            var game = LiveModel();
            int row = Enumerable.Range(2, 288).First(r => game.Recipe(r).name == game.Customer.acceptedEffect);
            var images = UnityEngine.Object.FindObjectsByType<Image>();
            int Layer(string key) => images.Single(i => i.name == key).transform.GetSiblingIndex();
            string pose = game.Profile.request;
            var customer = images.Single(i => i.name == pose);
            if (Layer(game.Customer.background) >= Layer("curtain") || Layer("curtain") >= Layer(pose) ||
                Layer(pose) >= Layer("counter") || !customer.GetComponent<Shadow>() || !customer.GetComponent<CaravanSway>())
                throw new Exception("Counter layering, shadow or sway failed for " + pose);
            await Click("Take order");
            if (game.TutorialActive) await Click("Skip tutorial");
            await BrewRow(row);
            await ClickAll("Bottle potion","Take to counter","Give potion");
            if (game.State.lastOutcome != "correct" ||
                !UnityEngine.Object.FindObjectsByType<Image>().Any(i => i.name == game.Profile.correct) ||
                (row == 158 && !HasText("Baby unicorn hair")))
                throw new Exception("Wrong reaction or missing reward for " + game.Character.name);
            await Click("Continue");
        }
        if (!HasText(count + " / " + count)) throw new Exception("Ledger did not count all orders");
        await CheckPeople("May return", "Back to ledger");
        await Click("Read tomorrow’s paper");
        var save = CaravanModel.Load().State;
        if (save.satisfied != count || save.gold != 120 + 25 * extra || !HasText("A daughter as small as a thumb") ||
            !save.flags.Contains("unicorn-hair.received")) throw new Exception("Unexpected perfect day");
        if (LiveModel().CanStartNextDay || save.fullCampaign || HasText("Open Day 2") || HasText("Meet the bank"))
            throw new Exception("Full campaign controls leaked into the demo");
        return count + " deliveries, character layers and poses, Satyr reward and positive paper, balance " + save.gold;
    }
}
