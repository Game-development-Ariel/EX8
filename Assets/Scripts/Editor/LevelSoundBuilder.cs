using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the sound of a level: the music in layers, the heart, the steps of the guards and of the hero, the work of his hands,
/// his meals, and one sound for every thing that happens. The numbers and the recordings are the ones of the map simulation.
/// The echo of the tunnel, and what a wall does to a step, are already inside the recordings, because the browser can't add them.
/// </summary>
public static class LevelSoundBuilder
{
    // The recordings of the levels, inside the sounds folder.
    private const string LevelFolder = "Level/";
    private const string MuffledEnding = "Muffled";

    // ---- the music: about how many seconds every layer needs to become loud or quiet
    private const float TunnelFade = 2f;
    private const float HuntedFade = 1.8f;
    private const float ChaseFade = 0.4f;
    private const float PrayerFade = 1.4f;
    private const float BreathingFade = 1.5f;

    // ---- how loud every sound is, from 0 to 1
    private const float FullVolume = 1f;
    private const float StingVolume = 0.5f * MusicMix.MusicVolume;
    private const float WarmVolume = 0.22f * MusicMix.MusicVolume;
    private const float WinVolume = 0.4f * MusicMix.MusicVolume;
    private const float TouchVolume = 0.5f;
    private const float StepVolume = 0.14f;
    private const float CrawlVolume = 0.07f;
    private const float StrokeVolume = 0.5f;
    private const float FallVolume = 0.3f;
    private const float BreathVolume = 0.4f;
    private const float StoneTickVolume = 0.6f;
    private const float WayOpensVolume = 0.6f;
    private const float BiteVolume = 0.35f;
    private const float SwallowVolume = 0.5f;
    private const float BottleVolume = 0.3f;
    private const float CarveVolume = 0.22f;
    private const float RumbleVolume = 0.7f;
    private const float KeysVolume = 0.064f;
    private const float PageVolume = 0.31f;

    // ---- how much higher and lower a sound can be each time, as a part of its height
    private const float StrokeChange = 0.06f;
    private const float StepChange = 0.04f;
    private const float MouthChange = 0.04f;

    // ---- how many sounds of one kind can be heard together
    private const int OneVoice = 1;
    private const int FewVoices = 3;
    private const int ManyVoices = 6;

    // A 3D source with this near distance, in meters, never gets weaker by itself. The scripts count the distance (SoundFalloff).
    private const float NoFalloffWithin = 1000f;

    private const float BootsHeight = 0.1f;

    // The names of the fields of a SoundSet and of a MusicLayer, as the scripts call them.
    private const string ClipsField = "clips";
    private const string VolumeField = "volume";
    private const string PitchChangeField = "pitchChange";
    private const string OpenField = "open";
    private const string MuffledField = "muffled";
    private const string FadeField = "fadeSeconds";

    /// <summary>Builds all the sound of a level. The game and the HUD are already built.</summary>
    public static void Build(DangerMeter danger, Transform head, LevelGame built)
    {
        Transform sounds = new GameObject("Sounds").transform;
        JournalView journal = Object.FindAnyObjectByType<JournalView>(FindObjectsInactive.Include);
        HeroEars ears = BuildEars(sounds, danger, journal, built);
        BuildMusic(sounds, ears);
        BuildHeart(sounds, ears);
        BuildHeroSteps(built.Hero.gameObject);
        foreach (Transform guard in built.Guards)
        {
            BuildGuardSteps(guard, head);
        }
        foreach (CameraSweep camera in Object.FindObjectsByType<CameraSweep>(FindObjectsSortMode.None))
        {
            BuildCameraHum(camera.gameObject, ears, head);
        }
        BuildWork(sounds, built);
        BuildMeals(sounds, built);
        BuildEffects(sounds, journal, built);
    }

    // ---------------------------------------------------------------- what follows the danger

    private static HeroEars BuildEars(Transform sounds, DangerMeter danger, JournalView journal, LevelGame built)
    {
        HeroEars ears = sounds.gameObject.AddComponent<HeroEars>();
        SetupTools.SetField(ears, "danger", danger);
        SetupTools.SetField(ears, "team", Object.FindAnyObjectByType<GuardTeam>());
        SetupTools.SetField(ears, "hands", built.Hands);
        SetupTools.SetField(ears, "verses", built.Verses);
        SetupTools.SetField(ears, "journal", journal);
        SetupTools.SetField(ears, "hope", built.Hope);
        SetupTools.SetField(ears, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(ears, "powerOut", GameAssets.PowerOut);
        SetupTools.SetField(ears, "powerBack", GameAssets.PowerBack);
        SetupTools.SetField(ears, "levelWon", GameAssets.LevelWon);
        return ears;
    }

    private static void BuildMusic(Transform sounds, HeroEars ears)
    {
        GameObject music = SetupTools.Child(sounds, "Music");
        MusicLayers layers = music.AddComponent<MusicLayers>();
        SetupTools.SetField(layers, "ears", ears);
        SetLayer(layers, "tunnel", LevelFolder + "MusicTunnel", true, TunnelFade);
        SetLayer(layers, "hunted", LevelFolder + "MusicHunted", true, HuntedFade);
        SetLayer(layers, "chase", LevelFolder + "MusicChase", true, ChaseFade);
        SetLayer(layers, "prayer", LevelFolder + "MusicPrayer", true, PrayerFade);
        SetLayer(layers, "breathing", "Breathing", false, BreathingFade);

        ChaseSting sting = music.AddComponent<ChaseSting>();
        SetupTools.SetField(sting, "ears", ears);
        SetupTools.SetField(sting, "voices", BuildVoices(music.transform, "Sting", OneVoice));
        SetSounds(sting, "sting", StingVolume, 0f, "Seen");
    }

    /// <summary>One layer of the music: its loop, and its muffled copy if it has one. Both are silent until the music starts them.</summary>
    private static void SetLayer(MusicLayers layers, string field, string clipName, bool hasMuffledCopy, float fadeSeconds)
    {
        var fields = new SerializedObject(layers);
        SerializedProperty layer = fields.FindProperty(field);
        layer.FindPropertyRelative(OpenField).objectReferenceValue =
            SceneBuilder.AddSource(layers.transform, field, GameAssets.Sound(clipName), 0f);
        if (hasMuffledCopy)
        {
            layer.FindPropertyRelative(MuffledField).objectReferenceValue =
                SceneBuilder.AddSource(layers.transform, field + " " + MuffledEnding, GameAssets.Sound(clipName + MuffledEnding), 0f);
        }
        layer.FindPropertyRelative(FadeField).floatValue = fadeSeconds;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildHeart(Transform sounds, HeroEars ears)
    {
        GameObject heart = SetupTools.Child(sounds, "Heart");
        HeartBeats beats = heart.AddComponent<HeartBeats>();
        SetupTools.SetField(beats, "ears", ears);
        SetupTools.SetField(beats, "voices", BuildVoices(heart.transform, "Beat", FewVoices));
        SetSounds(beats, "beat", FullVolume, 0f, "Heartbeat");
    }

    // ---------------------------------------------------------------- steps

    /// <summary>In a level his steps are softer than in the tutorial, and crawling sounds like earth under his hands.</summary>
    private static void BuildHeroSteps(GameObject hero)
    {
        HeroSteps steps = hero.GetComponent<HeroSteps>();
        SetupTools.SetArray(steps, "steps", Clips("Step1", "Step2", "Step3", "Step4"));
        SetupTools.SetNumber(steps, "volume", StepVolume);
        SetupTools.SetArray(steps, "crawls", Clips("Crawl1", "Crawl2", "Crawl3", "Crawl4"));
        SetupTools.SetNumber(steps, "crawlVolume", CrawlVolume);
    }

    private static void BuildGuardSteps(Transform guard, Transform head)
    {
        // Every guard is built with the simple steps of the tutorial. Here a wall and the distance change what is heard.
        Object.DestroyImmediate(guard.GetComponent<WalkingSteps>());
        Object.DestroyImmediate(guard.GetComponent<AudioSource>());

        GuardStepSounds steps = guard.gameObject.AddComponent<GuardStepSounds>();
        SetupTools.SetField(steps, "brain", guard.GetComponent<GuardBrain>());
        SetupTools.SetField(steps, "listener", head);
        var fields = new SerializedObject(steps);
        fields.FindProperty("walls").intValue = LayerMask.GetMask(GameAssets.WallsLayer);
        fields.ApplyModifiedPropertiesWithoutUndo();
        Voices voices = BuildVoices(guard, "Boots", FewVoices);
        voices.transform.localPosition = Vector3.up * BootsHeight;
        foreach (AudioSource source in voices.GetComponentsInChildren<AudioSource>())
        {
            MakeSpatial(source);
        }
        SetupTools.SetField(steps, "voices", voices);
        SetSounds(steps, "steps", FullVolume, StepChange, "GuardStep1", "GuardStep2", "GuardStep3", "GuardStep4");
        SetSounds(steps, "stepsBehindWall", FullVolume, StepChange, "GuardStepWall1", "GuardStepWall2", "GuardStepWall3", "GuardStepWall4");
    }

    private static void BuildCameraHum(GameObject camera, HeroEars ears, Transform head)
    {
        AudioSource source = camera.AddComponent<AudioSource>();
        source.clip = GameAssets.Sound("CameraHum");
        source.loop = true;
        source.playOnAwake = false;
        MakeSpatial(source);
        CameraHum hum = camera.AddComponent<CameraHum>();
        SetupTools.SetField(hum, "ears", ears);
        SetupTools.SetField(hum, "listener", head);
    }

    // ---------------------------------------------------------------- his hands

    /// <summary>The strokes of his hands, on the wall of the cell and in the tunnel he digs. A level can have one of them, or both.</summary>
    private static void BuildWork(Transform sounds, LevelGame built)
    {
        DigSite digSite = Object.FindAnyObjectByType<DigSite>();
        if (digSite == null && built.Way == null)
        {
            return;
        }
        GameObject work = SetupTools.Child(sounds, "Work");
        Voices voices = BuildVoices(work.transform, "Work Voice", ManyVoices);
        StrokeSounds strokes = work.AddComponent<StrokeSounds>();
        SetupTools.SetField(strokes, "hope", built.Hope);
        SetupTools.SetField(strokes, "voices", voices);
        SetSounds(strokes, "stone", StrokeVolume, StrokeChange, "DigKnock1", "DigKnock2", "DigKnock3");
        SetSounds(strokes, "earth", StrokeVolume, StrokeChange, "DigScrape1", "DigScrape2", "DigScrape3", "DigScrape4", "DigScrape5", "DigScrape6");
        SetSounds(strokes, "root", StrokeVolume, StrokeChange, "DigRoot1", "DigRoot2", "DigRoot3");
        SetSounds(strokes, "fall", FallVolume, StrokeChange, "DigFall1", "DigFall2", "DigFall3", "DigFall4");
        SetSounds(strokes, "breath", BreathVolume, 0f, "DigBreath1", "DigBreath2", "DigBreath3");

        if (built.Way != null)
        {
            WallWorkSound wall = work.AddComponent<WallWorkSound>();
            SetupTools.SetField(wall, "way", built.Way);
            SetupTools.SetField(wall, "strokes", strokes);
            SetupTools.SetField(wall, "voices", voices);
            SetSounds(wall, "opened", WayOpensVolume, 0f, "DigThud1", "DigThud2");
        }
        if (digSite != null)
        {
            DiggingSound digging = work.AddComponent<DiggingSound>();
            SetupTools.SetField(digging, "digSite", digSite);
            SetupTools.SetField(digging, "digStrokes", digSite.GetComponent<DigStrokes>());
            SetupTools.SetField(digging, "strokes", strokes);
            SetupTools.SetField(digging, "voices", voices);
            SetSounds(digging, "stoneTick", StoneTickVolume, StrokeChange, "DigClink1", "DigClink2", "DigClink3");
            SetSounds(digging, "thud", WayOpensVolume, 0f, "DigThud1", "DigThud2");
            SetSounds(digging, "rootCrack", WayOpensVolume, 0f, "DigRootCrack");
        }
    }

    private static void BuildMeals(Transform sounds, LevelGame built)
    {
        MealInHand hand = built.Hero.GetComponentInChildren<MealInHand>(true);
        if (hand == null)
        {
            return; // A level without hunger has nothing to eat.
        }
        GameObject meals = SetupTools.Child(sounds, "Meals");
        MealSounds sound = meals.AddComponent<MealSounds>();
        SetupTools.SetField(sound, "hand", hand);
        SetupTools.SetField(sound, "biteTaken", GameAssets.BiteTaken);
        SetupTools.SetField(sound, "gulpTaken", GameAssets.GulpTaken);
        SetupTools.SetField(sound, "voices", BuildVoices(meals.transform, "Mouth", FewVoices));
        SetSounds(sound, "bites", BiteVolume, MouthChange, "Crunch2", "Crunch4", "Crunch3");
        SetSounds(sound, "swallows", SwallowVolume, MouthChange, "Swallow1", "Swallow2", "Swallow3");
        SetSounds(sound, "bottleOpens", BottleVolume, 0f, "BottleOpen");
    }

    // ---------------------------------------------------------------- one sound for one thing

    private static void BuildEffects(Transform sounds, JournalView journal, LevelGame built)
    {
        GameObject effects = SetupTools.Child(sounds, "Effects");
        Voices voices = BuildVoices(effects.transform, "Effect", ManyVoices);

        FindingSounds finding = effects.AddComponent<FindingSounds>();
        SetupTools.SetField(finding, "tasks", built.Tasks);
        SetupTools.SetField(finding, "itemTaken", GameAssets.ItemTaken);
        SetupTools.SetField(finding, "taskDone", GameAssets.TaskDone);
        SetupTools.SetField(finding, "memoryFound", GameAssets.MemoryFound);
        SetupTools.SetField(finding, "voices", voices);
        SetSounds(finding, "touch", TouchVolume, 0f, "CrateTouch");
        SetSounds(finding, "warm", WarmVolume, 0f, "Memory");

        JournalRustle rustle = effects.AddComponent<JournalRustle>();
        SetupTools.SetField(rustle, "journal", journal);
        SetupTools.SetField(rustle, "voices", voices);
        SetSounds(rustle, "pages", PageVolume, 0f, "PageRustle");

        AddEffect(effects, voices, GameAssets.PlayerCaught, FullVolume, GameAssets.BeatingSound);
        AddEffect(effects, voices, GameAssets.DoorOpened, TouchVolume, "CrateTouch");
        AddEffect(effects, voices, GameAssets.VerseCarved, CarveVolume, "Carve1", "Carve2", "Carve3");
        AddEffect(effects, voices, GameAssets.LampSwitched, FullVolume, "Click");
        AddEffect(effects, voices, GameAssets.Explosion, RumbleVolume, "Rumble");
        AddEffect(effects, voices, GameAssets.LeverPulled, FullVolume, "LeverClunk");
        AddEffect(effects, voices, GameAssets.CellCheckComing, KeysVolume, "KeysJingle");
        AddEffect(effects, voices, GameAssets.LevelWon, WinVolume, "Win");
    }

    private static void AddEffect(GameObject effects, Voices voices, GameEvent gameEvent, float volume, params string[] clipNames)
    {
        SoundSetOnEvent effect = effects.AddComponent<SoundSetOnEvent>();
        SetupTools.SetField(effect, "gameEvent", gameEvent);
        SetupTools.SetField(effect, "voices", voices);
        SetSounds(effect, "sounds", volume, 0f, clipNames);
    }

    // ---------------------------------------------------------------- helpers

    /// <summary>A few sources that take turns, each on an object of its own.</summary>
    private static Voices BuildVoices(Transform parent, string name, int count)
    {
        Voices voices = SetupTools.Child(parent, name).AddComponent<Voices>();
        var sources = new Object[count];
        for (int i = 0; i < count; i++)
        {
            AudioSource source = SetupTools.Child(voices.transform, name + " " + (i + 1)).AddComponent<AudioSource>();
            source.playOnAwake = false;
            sources[i] = source;
        }
        SetupTools.SetArray(voices, "sources", sources);
        return voices;
    }

    /// <summary>The sound comes from its place in the tunnel, and its volume is only what the scripts set.</summary>
    private static void MakeSpatial(AudioSource source)
    {
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = NoFalloffWithin;
        source.maxDistance = NoFalloffWithin + 1f;
    }

    /// <summary>Fills one SoundSet of a script: its recordings by name, how loud it is, and how much its height changes.</summary>
    private static void SetSounds(Object target, string field, float volume, float pitchChange, params string[] clipNames)
    {
        var fields = new SerializedObject(target);
        SerializedProperty set = fields.FindProperty(field);
        SerializedProperty clips = set.FindPropertyRelative(ClipsField);
        clips.arraySize = clipNames.Length;
        for (int i = 0; i < clipNames.Length; i++)
        {
            clips.GetArrayElementAtIndex(i).objectReferenceValue = GameAssets.Sound(LevelFolder + clipNames[i]);
        }
        set.FindPropertyRelative(VolumeField).floatValue = volume;
        set.FindPropertyRelative(PitchChangeField).floatValue = pitchChange;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Object[] Clips(params string[] names)
    {
        return System.Array.ConvertAll<string, Object>(names, name => GameAssets.Sound(LevelFolder + name));
    }
}
