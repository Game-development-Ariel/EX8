using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds the whole tutorial scene from code. It asks the other builders for the parts and connects them:
/// the tunnel (TunnelBuilder), the things in it (PropBuilder), the guard (GuardBuilder), the look of the picture (PostFxBuilder)
/// and the HUD (HudBuilder). The hero, the tutorial steps and the sounds are built here.
/// Run it from Tools > Tunnel > Build Tutorial Scene after changing the layout or one of the builders.
/// </summary>
public static class SceneBuilder
{
    // The tunnel is dark, but never black: the shapes of the walls can always be made out. Far things fade into the dark.
    private static readonly Color AmbientColor = new Color(0.085f, 0.09f, 0.115f);
    private static readonly Color FogColor = new Color(0.012f, 0.014f, 0.02f);
    private const float FogDensity = 0.04f;

    private const string TunnelMeshesPath = "Assets/Meshes/TutorialTunnel.asset";

    // The bottle in the hand: low and to the right of the view, leaning a little.
    private static readonly Vector3 HeldBottlePlace = new Vector3(0.3f, -0.3f, 0.6f);
    // The bottle's shapes are sized for the world. Close to the eye it must be smaller, or it fills the view.
    private const float HeldBottleScale = 0.5f;
    private static readonly Vector3 HeldBottleTilt = new Vector3(-12f, 0f, 14f);

    private static readonly Vector3 MattressTriggerSize = new Vector3(1.5f, 1.5f, 2.3f);
    private const float BottleTriggerRadius = 1.45f;
    private const float BottleTriggerHeight = 0.8f;

    // The tutorial is the first stage of the game, and the levels are counted after it.
    private const int TutorialStageNumber = 0;

    private const string ArrowSpotName = "Arrow Spot";
    // The arrow floats 1.2 meters above its target, so this puts it at about head height in the doorway.
    private const float DoorArrowHeight = 0.4f;

    private static readonly Color ArrowColor = new Color(2.6f, 1.9f, 0.8f); // Above 1, so it glows.
    private const string ArrowMeshPath = "Assets/Meshes/Arrow.asset";
    private const float ArrowHalfWidth = 0.14f;
    private const float ArrowHeight = 0.36f;

    private const float AmbienceVolume = 0.45f;

    // The two alarms of the attack in the opening film, at their loudest. The siren stays far in the background,
    // and the "Color Red" voice is the one that is heard clearly above it.
    private const float SirenVolume = 0.3f;
    private const float ColorRedVolume = 1f;

    [MenuItem("Tools/Tunnel/Build Tutorial Scene")]
    public static void Build()
    {
        if (TextureFactory.IsMissing)
        {
            TextureFactory.PaintAll();
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        LevelLayout layout = GameAssets.TutorialLayout;
        if (!LevelSceneBuilder.IsReadyToBuild(layout))
        {
            return;
        }
        SetDarkness();

        var materials = new[] { GameAssets.EarthFloor, GameAssets.ConcreteWall };
        GameObject tunnel = TunnelBuilder.Build(layout, TunnelMeshesPath, tile => materials);
        LevelPropBuilder.MapProps(layout, tunnel.transform);
        foreach (LightFlicker bulb in tunnel.GetComponentsInChildren<LightFlicker>())
        {
            PropBuilder.AddHum(bulb.gameObject);
        }

        GameObject hero = BuildHero(layout, out Transform head);
        GameObject mattress = BuildMattress(layout, tunnel.transform);
        GameObject journal = BuildJournal(layout);
        GameObject door = BuildDoor(layout, hero.transform);
        GameObject bottle = BuildBottle(layout);
        GuardVision guard = GuardBuilder.Build(layout, layout.guards[0], "Guard", head);

        var game = new GameObject("Game");
        TutorialRound round = game.AddComponent<TutorialRound>();
        SetupTools.SetField(round, "hope", hero.GetComponent<Hope>());
        SetupTools.SetField(round, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(round, "bottleDelivered", GameAssets.BottleDelivered);
        SetupTools.SetField(round, "levelWon", GameAssets.LevelWon);
        AddRecorder(game, TutorialStageNumber, null);
        OpeningFilm film = game.AddComponent<OpeningFilm>();
        SetupTools.SetField(film, "timeline", GameAssets.Opening);
        SetupTools.SetField(film, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(film, "gameStarted", GameAssets.GameStarted);
        FrozenDays days = game.AddComponent<FrozenDays>();
        SetupTools.SetField(days, "plan", GameAssets.FrozenDays);
        SetupTools.SetField(days, "hope", hero.GetComponent<Hope>());
        SetupTools.SetField(days, "film", film);
        SetupTools.SetField(days, "eyesOpen", GameAssets.EyesOpen);
        SetupTools.SetField(days, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(days, "head", head);
        SetupTools.SetField(days, "headBob", head.GetComponent<HeadBob>());
        DangerMeter danger = game.AddComponent<DangerMeter>();
        SetupTools.SetArray(danger, "guards", new Object[] { guard });

        TutorialDirector director = BuildTutorial(hero.transform, journal.transform, door.transform, bottle.transform, mattress.transform);
        BuildSounds(film, danger);
        // The settings need the picture's look (for brightness), and the HUD's pause window needs the settings.
        GameSettings settings = game.AddComponent<GameSettings>();
        SetupTools.SetField(settings, "mouseLook", hero.GetComponent<MouseLook>());
        SetupTools.SetField(settings, "pictureLook", PostFxBuilder.Build(head.GetComponent<Camera>(), PictureLook.Film));
        HudBuilder.Build(game, hero, director, film, danger, days);
        HeroBuilder.ConnectToScene(hero, head);

        System.IO.Directory.CreateDirectory(GameAssets.ScenesFolder);
        EditorSceneManager.SaveScene(scene, GameAssets.ScenePath);
        GameAssets.PutScenesInTheBuild();
        AssetDatabase.SaveAssets();
        Debug.Log("Scene built and saved: " + GameAssets.ScenePath);
    }

    /// <summary>The dark of the tunnel: a dim flat light everywhere and a fog that swallows far things. The levels use it too.</summary>
    public static void SetDarkness()
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = AmbientColor;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = FogColor;
        RenderSettings.fogDensity = FogDensity;
    }

    /// <summary>
    /// Adds the script that writes down what the player does in the stage and saves it to the cloud. The levels use it too.
    /// dayLost is null in the tutorial, which can't be lost.
    /// </summary>
    public static void AddRecorder(GameObject game, int stageNumber, GameEvent dayLost)
    {
        StageRecorder recorder = game.AddComponent<StageRecorder>();
        SetupTools.SetNumber(recorder, "stageNumber", stageNumber);
        SetupTools.SetField(recorder, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(recorder, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(recorder, "levelWon", GameAssets.LevelWon);
        SetupTools.SetField(recorder, "dayLost", dayLost);
    }

    /// <summary>The world position of the first tile with this symbol.</summary>
    private static Vector3 PlaceOf(LevelLayout layout, char symbol)
    {
        List<Vector2Int> places = layout.FindAll(symbol);
        if (places.Count == 0)
        {
            Debug.LogError($"The layout has no '{symbol}'.");
            return Vector3.zero;
        }
        return layout.TileCenter(places[0].x, places[0].y);
    }

    private static GameObject BuildHero(LevelLayout layout, out Transform head)
    {
        Vector3 place = layout.TileCenter(layout.HeroStartTile());
        // He wakes up next to the mattress, facing the cell door: the door is what he watches for five days.
        GameObject hero = HeroBuilder.Build(place, PlaceOf(layout, LevelLayout.Door) - place, out head);

        BottleCarrier carrier = hero.AddComponent<BottleCarrier>();
        SetupTools.SetField(carrier, "bottlePicked", GameAssets.BottlePicked);
        SetupTools.SetField(carrier, "bottleDropped", GameAssets.BottleDropped);
        SetupTools.SetField(carrier, "bottleDelivered", GameAssets.BottleDelivered);
        SetupTools.SetField(carrier, "playerCaught", GameAssets.PlayerCaught);

        GameObject inHand = SetupTools.Child(head, "Bottle in Hand");
        inHand.transform.localPosition = HeldBottlePlace;
        inHand.transform.localRotation = Quaternion.Euler(HeldBottleTilt);
        inHand.transform.localScale = Vector3.one * HeldBottleScale;
        PropBuilder.BottleShapes(inHand.transform);
        inHand.SetActive(false);
        HeldBottle held = hero.AddComponent<HeldBottle>();
        SetupTools.SetField(held, "carrier", carrier);
        SetupTools.SetField(held, "bottleInHand", inHand);

        return hero;
    }

    private static GameObject BuildMattress(LevelLayout layout, Transform tunnel)
    {
        var mattress = new GameObject("Mattress");
        Vector3 place = PlaceOf(layout, LevelLayout.Mattress);
        mattress.transform.position = place;
        BoxCollider trigger = mattress.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = MattressTriggerSize;
        trigger.center = new Vector3(0f, MattressTriggerSize.y * Proportions.Half, 0f);
        mattress.AddComponent<MattressGoal>();
        PropBuilder.MattressShapes(mattress.transform);
        // The counting wall is the wall the mattress lies against.
        PropBuilder.TallyMarks(tunnel, layout, place);
        return mattress;
    }

    private static GameObject BuildJournal(LevelLayout layout)
    {
        var journal = new GameObject("Journal");
        journal.transform.position = PlaceOf(layout, LevelLayout.Journal);
        PropBuilder.JournalShapes(journal.transform);
        return journal;
    }

    private static GameObject BuildDoor(LevelLayout layout, Transform hero)
    {
        GameObject hinge = PropBuilder.Door(layout, layout.FindAll(LevelLayout.Door)[0]);

        // The tutorial's arrow floats above this point: the middle of the doorway, so it is seen from both sides of the wall.
        Transform arrowSpot = SetupTools.Child(hinge.transform, ArrowSpotName).transform;
        arrowSpot.localPosition = new Vector3(0f, DoorArrowHeight, -layout.tileSize * Proportions.Half);

        SetupTools.MakeUsable(hinge, "open the door", 0f, true);
        Door door = hinge.AddComponent<Door>();
        SetupTools.SetField(door, "doorOpened", GameAssets.DoorOpened);
        return hinge;
    }

    private static GameObject BuildBottle(LevelLayout layout)
    {
        GameObject bottle = PropBuilder.WaterOnCrates(PlaceOf(layout, LevelLayout.Water), out GameObject visible);
        // The crates stand in the way, so the hero takes the bottle from next to them: the trigger is wider than the crates.
        SphereCollider trigger = bottle.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = BottleTriggerRadius;
        trigger.center = Vector3.up * BottleTriggerHeight;

        WaterBottle waterBottle = bottle.AddComponent<WaterBottle>();
        SetupTools.SetField(waterBottle, "bottleDropped", GameAssets.BottleDropped);
        SetupTools.SetField(waterBottle, "visibleBottle", visible);
        return bottle;
    }

    private static TutorialDirector BuildTutorial(Transform hero, Transform journal, Transform door, Transform bottle, Transform mattress)
    {
        var tutorial = new GameObject("Tutorial");
        TutorialDirector director = tutorial.AddComponent<TutorialDirector>();
        SetupTools.SetField(director, "heroAwake", GameAssets.HeroAwake);

        LookAroundStep look = AddStep<LookAroundStep>(tutorial, "1 Look Around",
            "On my feet. Slowly.", "MOUSE   look around", null);
        SetupTools.SetField(look, "hero", hero);

        ReachStep reach = AddStep<ReachStep>(tutorial, "2 Walk to the Journal",
            "Something lies there, by the wall.", "W A S D   walk", journal);
        SetupTools.SetField(reach, "hero", hero);
        SetupTools.SetField(reach, "place", journal);

        EventStep open = AddStep<EventStep>(tutorial, "3 Open the Door",
            "\"If you found this, you are not the first.\"\nMy throat is dry. There must be water out there.", "E   open the door", door.Find(ArrowSpotName));
        SetupTools.SetField(open, "doneWhenRaised", GameAssets.DoorOpened);

        EventStep take = AddStep<EventStep>(tutorial, "4 Take the Water",
            "Steps. A flashlight.\nIf the light finds me, they take me back.", "Avoid the light.  Hide in the niches", bottle);
        SetupTools.SetField(take, "doneWhenRaised", GameAssets.BottlePicked);
        // Caught with the water: it goes back to the crates, and the tutorial goes back to this step.
        SetupTools.SetField(take, "undoneWhenRaised", GameAssets.BottleDropped);

        // The thought of this step is shown by the HUD on BottlePicked, so the step itself has none.
        EventStep bringBack = AddStep<EventStep>(tutorial, "5 Back to the Mattress", "", "Bring the water back to the mattress", mattress);
        SetupTools.SetField(bringBack, "doneWhenRaised", GameAssets.BottleDelivered);

        SetupTools.SetArray(director, "steps", new Object[] { look, reach, open, take, bringBack });
        BuildArrow(director);
        return director;
    }

    private static T AddStep<T>(GameObject tutorial, string name, string thought, string keys, Transform arrowTarget) where T : TutorialStep
    {
        T step = SetupTools.Child(tutorial.transform, name).AddComponent<T>();
        var fields = new SerializedObject(step);
        fields.FindProperty("thought").stringValue = thought;
        fields.FindProperty("keys").stringValue = keys;
        fields.FindProperty("arrowTarget").objectReferenceValue = arrowTarget;
        fields.ApplyModifiedPropertiesWithoutUndo();
        return step;
    }

    private static void BuildArrow(TutorialDirector director)
    {
        var arrow = new GameObject("Guide Arrow");
        GameObject shape = SetupTools.Child(arrow.transform, "Shape");
        shape.AddComponent<MeshFilter>().sharedMesh = ArrowMesh();
        Material material = GameAssets.Glowing("Arrow", ArrowColor);
        material.SetFloat("_Cull", 0f); // Draw both sides of every triangle, so the arrow is seen from any direction.
        shape.AddComponent<MeshRenderer>().sharedMaterial = material;

        GuideArrow guide = arrow.AddComponent<GuideArrow>();
        SetupTools.SetField(guide, "director", director);
        SetupTools.SetField(guide, "shape", shape);
    }

    // The corners of the arrow head (0 is the tip), three for every triangle:
    // four sides that meet at the tip, and two triangles that close the top.
    private static readonly int[] ArrowTriangles = { 0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 1, 1, 3, 2, 1, 4, 3 };

    /// <summary>An arrow head that points down: a pyramid with its tip at the bottom. Saved as an asset so the scene can keep it.</summary>
    private static Mesh ArrowMesh()
    {
        AssetDatabase.DeleteAsset(ArrowMeshPath);
        var mesh = new Mesh { name = "Arrow" };
        mesh.vertices = new[]
        {
            Vector3.zero, // 0: the tip
            new Vector3(-ArrowHalfWidth, ArrowHeight, -ArrowHalfWidth),
            new Vector3(ArrowHalfWidth, ArrowHeight, -ArrowHalfWidth),
            new Vector3(ArrowHalfWidth, ArrowHeight, ArrowHalfWidth),
            new Vector3(-ArrowHalfWidth, ArrowHeight, ArrowHalfWidth),
        };
        mesh.triangles = ArrowTriangles;
        mesh.RecalculateNormals();
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ArrowMeshPath));
        AssetDatabase.CreateAsset(mesh, ArrowMeshPath);
        return mesh;
    }

    private static void BuildSounds(OpeningFilm film, DangerMeter danger)
    {
        var sounds = new GameObject("Sounds");

        AudioSource music = AddSource(sounds.transform, "Opening Music", GameAssets.Sound("Music"), 0f);
        AudioSource loop = AddSource(sounds.transform, "Opening Loop", null, 1f);
        OpeningAudio openingAudio = sounds.AddComponent<OpeningAudio>();
        SetupTools.SetField(openingAudio, "film", film);
        SetupTools.SetField(openingAudio, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(openingAudio, "music", music);
        SetupTools.SetField(openingAudio, "loop", loop);
        AddRocketAlarm(sounds.transform, "Siren", SirenVolume, film);
        AddRocketAlarm(sounds.transform, "ColorRed", ColorRedVolume, film);

        AudioSource ambience = AddSource(sounds.transform, "Ambience", GameAssets.Sound("Ambience"), AmbienceVolume);
        SetupTools.SetField(ambience.gameObject.AddComponent<LoopOnEvent>(), "gameEvent", GameAssets.OpeningFinished);

        AudioSource heart = AddSource(sounds.transform, "Heartbeat", GameAssets.Sound("Heartbeat"), 0f);
        SetupTools.SetField(heart.gameObject.AddComponent<Heartbeat>(), "danger", danger);

        // The short sounds get their own source, so they don't stop the loops.
        GameObject effects = AddSource(sounds.transform, "Effects", null, 1f).gameObject;
        AddSound(effects, GameAssets.GameStarted, "Click");
        AddSound(effects, GameAssets.OpeningFinished, "Wake");
        AddSound(effects, GameAssets.PlayerCaught, GameAssets.BeatingSound);
        AddSound(effects, GameAssets.BottlePicked, "Water");
        AddSound(effects, GameAssets.DoorOpened, "CrateTouch");
        AddSound(effects, GameAssets.LevelWon, "Win");
    }

    public static AudioSource AddSource(Transform parent, string name, AudioClip clip, float volume)
    {
        AudioSource source = SetupTools.Child(parent, name).AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = volume;
        source.playOnAwake = false;
        return source;
    }

    /// <summary>An alarm that loops while rockets fly in the opening film, at most as loud as the given volume.</summary>
    private static void AddRocketAlarm(Transform parent, string clipName, float loudestVolume, OpeningFilm film)
    {
        // The recordings of the alarms are not in the project yet. Until they are, the film plays without them.
        if (!System.IO.File.Exists(GameAssets.AudioFolder + clipName + ".wav") && !System.IO.File.Exists(GameAssets.AudioFolder + clipName + ".ogg"))
        {
            return;
        }
        AudioSource source = AddSource(parent, clipName, GameAssets.Sound(clipName), loudestVolume);
        RocketAlarm alarm = source.gameObject.AddComponent<RocketAlarm>();
        SetupTools.SetField(alarm, "film", film);
        SetupTools.SetField(alarm, "openingFinished", GameAssets.OpeningFinished);
    }

    public static void AddSound(GameObject effects, GameEvent gameEvent, string clipName)
    {
        SoundOnEvent sound = effects.AddComponent<SoundOnEvent>();
        SetupTools.SetField(sound, "gameEvent", gameEvent);
        SetupTools.SetField(sound, "clip", GameAssets.Sound(clipName));
    }
}
