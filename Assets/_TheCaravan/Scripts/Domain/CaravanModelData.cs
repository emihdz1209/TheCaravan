using System;
using System.Collections.Generic;

[Serializable]
public class CaravanRecipe
{
    public int row;
    public string name, effect, target, element, prep;
    public bool failed;
    public string sourceName, physicalName;
}

[Serializable]
public class CaravanMaterial
{
    public string name, category, role;
}

[Serializable]
public class CaravanCatalog
{
    public CaravanMaterial[] materials;
    public CaravanRecipe[] recipes;
}

public enum CaravanServiceGrade { Poor = 0, Refused = 1, Good = 2, Incredible = 3 }

[Serializable]
public class CaravanSettlement
{
    public CaravanServiceGrade grade;
    public bool fastBrew, perfectElement;
    public string dayId, encounterId, characterId, outcome, reward;
    public int payment, refund, fine, tip;

    public void GradeService(bool fast, bool perfect)
    {
        fastBrew = outcome == "correct" && fast;
        perfectElement = outcome == "correct" && perfect;
        grade = outcome switch
        {
            "refused" => CaravanServiceGrade.Refused,
            "correct" when fastBrew || perfectElement => CaravanServiceGrade.Incredible,
            "correct" => CaravanServiceGrade.Good,
            _ => CaravanServiceGrade.Poor
        };
    }
}

[Serializable]
public class CaravanStock
{
    public string name;
    public int quantity;
}

[Serializable]
public class CaravanPortion
{
    public string material, place, prep;
    public bool extracted;
}

[Serializable]
public class CaravanSave
{
    public const int CurrentVersion = 6;
    public bool fullCampaign;
    public string endingId = "";
    public int debtPaid;
    public int version = CurrentVersion;
    public bool infiniteIngredients = true;
    public bool reconsidering;
    public bool fastBrew;
    public string dayId, visitId;
    public List<CaravanRegularVisit> regularVisits = new List<CaravanRegularVisit>();
    public List<string> flags = new List<string>();
    public string phase = "arrival", view = "counter";
    public CaravanTutorial tutorial;
    public int tutorialLine;
    public int dialogueIndex, gold, income, spent, satisfied, served;
    public string reaction = "", lastOutcome = "";
    public string effect = "", target = "", element = "", prep = "";
    public bool extract, brewedTemporary, bottledTemporary;
    public int brewedRow, bottledRow;
    public float remaining;
    public List<CaravanStock> inventory = new List<CaravanStock>();
    public List<CaravanSettlement> settlements = new List<CaravanSettlement>();
    public List<int> discoveries = new List<int>();
    public List<CaravanPortion> portions = new List<CaravanPortion>();
}
