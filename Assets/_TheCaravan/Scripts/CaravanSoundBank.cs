using System;
using UnityEngine;

// Preserve existing values when adding cues to the serialized sound bank.
internal enum CaravanCue
{
    None,
    TitleMusic, DayMusic, Forest, Fire,
    Hover, Click, Confirm, Cancel, PageTurn, BookOpen, DialogueAdvance, StationTransition,
    Donkey, CaravanCreak, DebtNotice, Newspaper,
    CustomerArrival, CustomerDeparture, HappyMale, HappyFemale, AngryMale, AngryFemale, Refused,
    CoinReceive, CoinSpend, CoinPenalty, TimerWarning, OrderComplete, RewardIngredient,
    IngredientPickup, IngredientDrop, Dry, Crush, Extract, BrewStart, BrewFailed, BrewSucceeded,
    BrewTemporary, RecipeDiscovered, Bottle
}

public sealed class CaravanSoundBank : ScriptableObject
{
    [Serializable]
    internal struct Sound
    {
        public CaravanCue cue;
        public AudioClip clip;
        [Range(0, 1)] public float volume;
        [Min(0)] public float startSeconds;
        [Min(0)] public float maxSeconds;
    }

    [SerializeField] private Sound[] sounds;
    internal Sound[] Sounds => sounds;
}
