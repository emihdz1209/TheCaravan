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

public static class VerifyDayOneUI
{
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
    public static async Task<string> Counter()
    {
        await ClickAll("Open the caravan","Brewing room","Select Caterpillar","Target","Select Bone","Brew potion","Recipe book","Close book","Discard","To counter");
        await Welcome();
        return "Elf at counter, untimed row 2 unlocked";
    }
    public static async Task<string> Brew()
    {
        await ClickAll("Take order","Effect","Select Dragon Tooth","Target","Select Moss","Extract","Brew potion");
        return "Temporary Growth in crucible";
    }
    public static async Task<string> Finish()
    {
        await ClickAll("Bottle potion","Take to counter","Give potion","Continue");
        await Welcome();
        await ClickAll("Decline","Continue");
        await Welcome();
        await ClickAll("Take order","Effect","Select Dragon Tooth","Target","Select Moss","Brew potion","Bottle potion",
            "Take to counter","Give potion","Continue","Buy ingredients","Buy 1","Return to ledger","Read tomorrow’s paper","Return to title","Continue");
        var save = CaravanModel.Load().State;
        if (save.phase != "news" || !save.thumbelina || save.satisfied != 2 || !save.discoveries.Contains(2)
              || !save.discoveries.Contains(134) || save.spent != 2) throw new Exception("Unexpected restored state");
        return "Positive newspaper, restored from Continue. Gold=" + save.gold;
    }

    public static async Task<string> Refusals()
    {
        await ClickAll("Return to title","New Game","New Game","Read the scroll","Open the caravan");
        for (int i = 0; i < 3; i++)
        {
            await Welcome();
            await ClickAll("Decline","Continue");
        }
        await Click("Read tomorrow’s paper");
        var state = CaravanModel.Load().State;
        if (state.phase != "news" || state.thumbelina || state.settlements.Count != 3 || state.satisfied != 0)
            throw new Exception("Unexpected refusal branch");
        return "Three refusals, empty flowerpot newspaper, balance " + state.gold;
    }
}


