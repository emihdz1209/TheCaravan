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

[Serializable]
public class CaravanEncounter
{
    public string id, name, request, acceptedEffect;
    public bool requireTemporary, payBeforeTest, grantsHair, setsThumbelina;
    public int price, fine, tip;
    public string[] dialogue;
    public string success, wrong, failure, refusal, timeout;
}

[Serializable]
public class CaravanDay
{
    public int startingGold, startingStock, restockPrice;
    public float timeLimit, tipThreshold;
    public CaravanEncounter[] customers;
}

[Serializable]
public class CaravanSettlement
{
    public string encounterId, outcome;
    public int payment, refund, fine, tip;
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
    public int version = 2;
    public string phase = "arrival", view = "counter";
    public CaravanTutorial tutorial;
    public int tutorialLine;
    public int index, dialogueIndex, gold, income, spent, satisfied, served;
    public bool thumbelina, unicornHair;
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
