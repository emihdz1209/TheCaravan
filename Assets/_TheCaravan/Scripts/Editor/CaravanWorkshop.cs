using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public sealed class CaravanWorkshop : EditorWindow
{
    int day = 1, runs = 500, seed = 42, price = 75;
    bool finite;
    CaravanStrategy strategy = CaravanStrategy.Expert;
    string report, preview;
    string[] options;
    Vector2 scroll;
    CaravanSimulation batch;
    double repaintAt;

    [MenuItem("The Caravan/Campaign workshop")]
    public static void Open()
    {
        var window = GetWindow<CaravanWorkshop>("Campaign workshop");
        window.minSize = new Vector2(770, 480);
        window.Show();
    }

    void OnEnable()
    {
        try
        {
            var plan = CaravanCampaignReadiness.Plan();
            options = plan.days.Skip(1).Append(plan.darkFinale).Select(s => s.resource).ToArray();
            ValidateDrafts();
        }
        catch (Exception e) { report = e.Message; }
    }

    void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("  THE CARAVAN    /    Campaign workshop", EditorStyles.boldLabel);
        EditorGUILayout.Space(6);
        using (new EditorGUILayout.HorizontalScope())
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox, GUILayout.Width(245)))
            {
                try { Controls(); }
                catch (ExitGUIException) { throw; }
                catch (Exception e) { preview = null; batch = null; report = e.Message; scroll = Vector2.zero; }
            }
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(batch == null ? "Report" : $"Simulating   {batch.Runs} / {runs}", EditorStyles.boldLabel);
                var style = new GUIStyle(EditorStyles.wordWrappedLabel) { richText = false, fontSize = 13 };
                using var view = new EditorGUILayout.ScrollViewScope(scroll);
                scroll = view.scrollPosition;
                float width = Mathf.Max(300, position.width - 305);
                var content = new GUIContent(report ?? "");
                float height = style.CalcHeight(content, width);
                EditorGUI.SelectableLabel(GUILayoutUtility.GetRect(width, height + 20), content.text, style);
            }
        }
    }

    void Controls()
    {
        using (new EditorGUI.DisabledScope(batch != null))
        {
            EditorGUILayout.LabelField("Future day drafts", EditorStyles.boldLabel);
            if (options != null && options.Length > 0)
            {
                int next = EditorGUILayout.Popup(day - 1, options) + 1;
                if (next != day) { day = next; preview = null; }
                if (GUILayout.Button("Export blank day JSON")) Export(new CaravanDrafts().Template(day), options[day-1], "json");
                if (GUILayout.Button("Preview day JSON"))
                {
                    string path = EditorUtility.OpenFilePanel("Choose a future day", "development", "json");
                    if (path.Length > 0) ValidateDrafts(File.ReadAllText(path));
                }
                using (new EditorGUI.DisabledScope(preview == null))
                    if (GUILayout.Button("Import approved preview")) Import();
            }
            EditorGUILayout.HelpBox("Only staged days can be imported. The demo stays on Day 1.", MessageType.Info);
            if (GUILayout.Button("Validate campaign")) ValidateDrafts();
            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField("Campaign simulation", EditorStyles.boldLabel);
            float before = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 104;
            try
            {
                strategy = (CaravanStrategy)EditorGUILayout.EnumPopup("Strategy", strategy);
                runs = Mathf.Clamp(EditorGUILayout.IntField("Journeys", runs), 1, 10000);
                seed = EditorGUILayout.IntField("Seed", seed);
                price = EditorGUILayout.IntSlider("Est. lore gold", price, 50, 125);
                finite = EditorGUILayout.Toggle("Finite stock", finite);
            }
            finally { EditorGUIUtility.labelWidth = before; }
            if (GUILayout.Button("Run simulation"))
            {
                var data = ValidateDrafts();
                if (!data.Invalid) batch = new CaravanSimulation(data, strategy, seed, finite, price);
            }
            if (GUILayout.Button("Export report")) Export(report, "Caravan-report", "txt");
        }
        if (batch != null)
        {
            EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), (float)batch.Runs / runs, $"{batch.Runs} / {runs}");
            if (GUILayout.Button("Stop and keep results")) { report = batch.Report(); batch = null; }
        }
    }

    CaravanDrafts ValidateDrafts(string json = null)
    {
        preview = null;
        scroll = Vector2.zero;
        var data = new CaravanDrafts();
        data.Read(price, json == null ? -1 : day, json);
        report = data.Report();
        if (json != null)
        {
            string target = data.Target(day);
            report = "Preview   " + target + "\n" + report + "\n\n" + json;
            if (!data.Invalid) preview = json;
        }
        return data;
    }

    static void Export(string text, string name, string extension)
    {
        string path = EditorUtility.SaveFilePanel("Export outside Assets", "development", name, extension);
        if (path.Length == 0) return;
        if (FileUtil.GetProjectRelativePath(path).StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Export outside Assets to protect the running game.");
        File.WriteAllText(path, text);
    }

    void Import()
    {
        var data = ValidateDrafts(preview);
        if (data.Invalid) return;
        string target = data.Target(day);
        if (!EditorUtility.DisplayDialog("Stage future day?", target +
            (File.Exists(target) ? "\nThe previous draft will be backed up under Library/CaravanDrafts." : ""), "Import", "Cancel")) return;
        string backup = Stage(target, preview);
        AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceSynchronousImport);
        ValidateDrafts();
        report = "Imported   " + target + (backup == null ? "" : "\nBackup   " + backup) + "\n\n" + report;
    }

    internal static string Stage(string target, string json)
    {
        const string folder = "Library/CaravanDrafts";
        Directory.CreateDirectory(folder);
        string temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
        string backup = null;
        try
        {
            File.WriteAllText(temp, json);
            if (File.Exists(target))
            {
                backup = Path.Combine(folder, Path.GetFileNameWithoutExtension(target) + "-" + Guid.NewGuid().ToString("N") + ".json");
                File.Replace(temp, target, backup);
            }
            else File.Move(temp, target);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
        return backup;
    }

    void Update()
    {
        if (batch == null) return;
        try
        {
            double end = EditorApplication.timeSinceStartup + .012;
            do { batch.Run(); } while (batch.Runs < runs && EditorApplication.timeSinceStartup < end);
            if (batch.Runs == runs || EditorApplication.timeSinceStartup >= repaintAt)
            {
                report = batch.Report();
                if (batch.Runs == runs) batch = null;
                repaintAt = EditorApplication.timeSinceStartup + .25;
                Repaint();
            }
        }
        catch (Exception e) { batch = null; report = e.Message; Repaint(); }
    }
}
