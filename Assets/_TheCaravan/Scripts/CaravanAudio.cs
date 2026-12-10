using System.Collections.Generic;
using UnityEngine;

internal sealed class CaravanAudio : MonoBehaviour
{
    private sealed class Bed
    {
        public readonly AudioSource Source;
        public CaravanSoundBank.Sound Target;

        public Bed(AudioSource source) => Source = source;

        public void Fade(float step)
        {
            if (Source.clip != Target.clip)
            {
                Source.volume = Mathf.MoveTowards(Source.volume, 0f, step);
                if (Source.volume > 0f) return;
                Source.Stop();
                Source.clip = Target.clip;
                if (Target.clip != null) Source.Play();
            }
            Source.volume = Mathf.MoveTowards(Source.volume, Target.volume, step);
        }
    }

    private sealed class Voice
    {
        public readonly AudioSource Source;
        public double EndsAt;
        public float Volume;
        public bool FadeTail;

        public Voice(AudioSource source) => Source = source;

        public void Fade(double now)
        {
            if (FadeTail)
                Source.volume = Volume * Mathf.Clamp01((float)((EndsAt - now) / .12));
        }
    }

    private readonly Dictionary<CaravanCue, CaravanSoundBank.Sound> sounds = new();
    private readonly Voice[] effects = new Voice[8];
    private Bed music, ambience;
    private Voice hover;
    private float nextHover;
    private Vector2 lastHover = new(float.NegativeInfinity, float.NegativeInfinity);

    private void Awake()
    {
        var bank = Resources.Load<CaravanSoundBank>("CaravanSoundBank");
        if (bank != null)
            foreach (var sound in bank.Sounds) sounds.Add(sound.cue, sound);

        music = new Bed(NewSource("Music", loop: true));
        ambience = new Bed(NewSource("Ambience", loop: true));
        hover = new Voice(NewSource("Hover"));
        for (int i = 0; i < effects.Length; i++)
            effects[i] = new Voice(NewSource("Effect " + (i + 1)));
    }

    private AudioSource NewSource(string label, bool loop = false)
    {
        var child = new GameObject(label);
        child.transform.SetParent(transform, false);
        var source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.loop = loop;
        source.volume = 0;
        return source;
    }

    private void Update()
    {
        float step = .85f * Time.unscaledDeltaTime;
        music.Fade(step);
        ambience.Fade(step);

        double now = AudioSettings.dspTime;
        hover.Fade(now);
        foreach (var voice in effects) voice.Fade(now);
    }

    public void SetView(string view)
    {
        // The journal opens over either station and keeps that room's sound.
        if (view == "book") return;
        bool menu = view == "title" || view == "credits";
        var room = view switch
        {
            "arrival" or "bank" or "counter" or "news" => CaravanCue.Forest,
            "brew" => CaravanCue.Fire,
            _ => CaravanCue.None
        };
        music.Target = sounds.GetValueOrDefault(menu ? CaravanCue.TitleMusic : CaravanCue.DayMusic);
        ambience.Target = sounds.GetValueOrDefault(room);
    }

    public void Hover(Vector2 pointer)
    {
        // Rebuilding a page under a stationary pointer must not produce another hover sound.
        if ((lastHover - pointer).sqrMagnitude < 4f || Time.unscaledTime < nextHover) return;
        lastHover = pointer;
        nextHover = Time.unscaledTime + .18f;
        if (sounds.TryGetValue(CaravanCue.Hover, out var clip)) PlayVoice(hover, clip, 0);
    }

    public void Play(CaravanCue cue, float delay = 0)
    {
        if (!sounds.TryGetValue(cue, out var sound) || sound.clip == null) return;
        var voice = effects[0];
        foreach (var candidate in effects)
            if (candidate.EndsAt < voice.EndsAt) voice = candidate;
        PlayVoice(voice, sound, delay);
    }

    private static void PlayVoice(Voice voice, CaravanSoundBank.Sound sound, float delay)
    {
        var clip = sound.clip;
        if (clip == null) return;
        var source = voice.Source;
        source.Stop();
        source.clip = clip;
        source.volume = voice.Volume = sound.volume;
        int start = Mathf.Clamp(Mathf.RoundToInt(sound.startSeconds * clip.frequency), 0, clip.samples - 1);
        if (start > 0) source.timeSamples = start;

        double startsAt = AudioSettings.dspTime + .035 + delay;
        double remaining = (clip.samples - start) / (double)clip.frequency;
        voice.FadeTail = sound.maxSeconds > 0f && sound.maxSeconds < remaining;
        voice.EndsAt = startsAt + (voice.FadeTail ? sound.maxSeconds : remaining);
        source.PlayScheduled(startsAt);
        if (voice.FadeTail) source.SetScheduledEndTime(voice.EndsAt);
    }
}
