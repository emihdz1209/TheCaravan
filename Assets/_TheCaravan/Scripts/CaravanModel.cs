// Unity composition root. Existing screens and the Play Mode driver keep their
// entry points, while all gameplay runs in the engine-independent session.
public sealed class CaravanModel : CaravanSession
{
    readonly CaravanSaveStore store;
    public bool SavePending => store.Pending;
    public void RetrySave(float elapsed) => store.Retry(elapsed);

    public static string SavePathOverride { get; set; }
    static string DefaultPath => string.IsNullOrEmpty(SavePathOverride) ? CaravanSaveStore.DefaultPath : SavePathOverride;

    public static bool HasSave => new CaravanSaveStore(DefaultPath).Read(CaravanContent.Load()) != null;

    public CaravanModel(CaravanCampaign campaign, CaravanSave state, CaravanSaveStore store)
        : base(campaign, state, CaravanBrewingLesson.Lines.Length - 1, store.Write) => this.store = store;

    public static CaravanModel NewGame() => NewGame(DefaultPath);
    public static CaravanModel NewGame(string path)
    {
        var campaign = CaravanContent.Load();
        var model = new CaravanModel(campaign, campaign.Begin(), new CaravanSaveStore(path));
        model.Save();
        return model;
    }

    public static CaravanModel Load() => Load(DefaultPath);
    public static CaravanModel Load(string path)
    {
        var store = new CaravanSaveStore(path);
        var campaign = CaravanContent.Load();
        var state = store.Read(campaign);
        return state == null ? null : new CaravanModel(campaign, state, store);
    }
}
