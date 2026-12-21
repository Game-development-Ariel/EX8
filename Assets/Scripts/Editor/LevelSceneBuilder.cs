using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds the scene of every level (easy, medium, hard) from its LevelSettings asset, the same way the tutorial is built:
/// the tunnel with a floor color for every area, the things on the map and the dressing of the areas, the hero on his mattress,
/// the doors, the guards on their routes, the security cameras, the sounds and the HUD.
/// The game of the level (its tasks, the things the hero takes, digging and the rules) is built on top by LevelGameBuilder.
/// Run it from Tools > Tunnel > Build Level Scenes after changing a level asset or a builder.
/// </summary>
public static class LevelSceneBuilder
{
    private const string MeshesFolder = "Assets/Meshes/";
    private const float AmbienceVolume = 0.45f;
    // A negative angle swings the cell door away from the cell, into the corridor.
    private const float CellDoorOpenAngle = -100f;
    // The electrical room's door stands open this wide, as wide as the cell door swings when it opens.
    private const float InnerDoorOpenAngle = 100f;

    [MenuItem("Tools/Tunnel/Build Level Scenes")]
    public static void BuildAll()
    {
        if (TextureFactory.IsMissing)
        {
            TextureFactory.PaintAll();
        }
        LevelSettings[] levels = GameAssets.Levels;
        for (int i = 0; i < levels.Length; i++)
        {
            // The tutorial is stage 0, so the first level is stage 1.
            Build(levels[i], i + 1);
        }
        GameAssets.PutScenesInTheBuild();
        AssetDatabase.SaveAssets();
        // Back to the tutorial, where the game starts.
        EditorSceneManager.OpenScene(GameAssets.ScenePath);
    }

    /// <summary>
    /// Checks a map before building it, and writes every problem as an error: rows of different lengths, characters
    /// that are not in the legend, a missing mattress or cell door, and guard routes that go through rock.
    /// </summary>
    public static bool IsReadyToBuild(LevelLayout layout)
    {
        var problems = new List<string>();
        foreach (int row in layout.RowsOfWrongLength())
        {
            problems.Add($"row {row} is {layout.rows[row].Length} characters long instead of {layout.rows[0].Length}");
        }
        foreach (char symbol in layout.UnknownSymbols())
        {
            problems.Add($"'{symbol}' is not in the legend");
        }
        foreach (char needed in new[] { LevelLayout.Mattress, LevelLayout.Door })
        {
            if (layout.FindAll(needed).Count == 0)
            {
                problems.Add($"there is no '{needed}'");
            }
        }
        for (int i = 0; i < layout.guards.Count; i++)
        {
            foreach (string problem in layout.guards[i].Problems(layout))
            {
                problems.Add($"guard {i + 1}: {problem}");
            }
        }
        foreach (string problem in problems)
        {
            Debug.LogError($"{layout.name}: {problem}");
        }
        return problems.Count == 0;
    }

    private static void Build(LevelSettings level, int stageNumber)
    {
        LevelLayout layout = level.layout;
        if (!IsReadyToBuild(layout))
        {
            return;
        }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneBuilder.SetDarkness();
        LevelDressing dressing = GameAssets.Dressing;
        Dictionary<Vector2Int, int> digLayers = DigLayers(layout, dressing);
        Dictionary<Vector2Int, Zone> zones = LevelZones.Map(layout);

        GameObject tunnel = TunnelBuilder.Build(layout, MeshesFolder + level.sceneName + "Tunnel.asset",
            tile => MaterialsOf(tile, zones, dressing, digLayers));
        var guardsWay = new HashSet<Vector2Int>();
        foreach (GuardRoute route in layout.guards)
        {
            guardsWay.UnionWith(route.WalkedTiles(layout));
        }
        LevelPropBuilder.MapProps(layout, tunnel.transform);
        LevelPropBuilder.SymbolProps(layout, tunnel.transform);
        LevelPropBuilder.PrayerSigns(level, dressing, tunnel.transform);
        LevelPropBuilder.Dress(layout, dressing, guardsWay, tunnel.transform);

        Vector3 start = layout.TileCenter(layout.HeroStartTile());
        // He wakes up on his mattress, facing the cell door, as in every stage of the design.
        Vector3 cellDoor = layout.TileCenter(layout.FindAll(LevelLayout.Door)[0]);
        GameObject hero = HeroBuilder.Build(start, cellDoor - start, out Transform head);
        GameObject mattress = BuildMattress(layout, tunnel.transform, hero.transform);
        MarkStillThings(tunnel.transform);
        BuildDoors(layout);

        // The guards and the cameras see with the same eyes. A hero on his mattress is where he should be, so none of them catches him there.
        var eyes = new List<Object>();
        var guardWalks = new GuardWalk[layout.guards.Count];
        for (int i = 0; i < layout.guards.Count; i++)
        {
            GuardVision guard = GuardBuilder.Build(layout, layout.guards[i], "Guard " + (i + 1), head);
            guardWalks[i] = guard.GetComponent<GuardWalk>();
            eyes.Add(guard);
        }
        int cameraNumber = 0;
        foreach (char camera in new[] { LevelLayout.CameraOne, LevelLayout.CameraTwo })
        {
            foreach (Vector2Int wallTile in layout.FindAll(camera))
            {
                GuardVision cameraEyes = CameraBuilder.Build(layout, wallTile, cameraNumber, level, head);
                Light cameraLight = cameraEyes.GetComponentInChildren<Light>();
                AddPowerCut(cameraEyes.gameObject, cameraLight, cameraLight.transform.Find(CameraBuilder.BeamName), cameraEyes, cameraEyes.GetComponent<CameraSweep>());
                eyes.Add(cameraEyes);
                cameraNumber++;
            }
        }
        foreach (Object vision in eyes)
        {
            SetupTools.SetField(vision, "safePlace", mattress.GetComponent<Mattress>());
        }
        // The bulbs and the guards' strong lamp go dark with the cameras when the power falls.
        foreach (Light light in tunnel.GetComponentsInChildren<Light>())
        {
            if (light.GetComponent<LightFlicker>() != null || light.name == LevelPropBuilder.StrongLampName)
            {
                AddPowerCut(light.gameObject, light, light.transform.Find(PropBuilder.HaloName), light.GetComponent<LightFlicker>());
            }
        }

        var game = new GameObject("Game");
        LevelStart levelStart = game.AddComponent<LevelStart>();
        SetupTools.SetField(levelStart, "openingFinished", GameAssets.OpeningFinished);
        SetupTools.SetField(levelStart, "eyesOpen", GameAssets.EyesOpen);
        SetupTools.SetField(levelStart, "heroAwake", GameAssets.HeroAwake);
        SceneBuilder.AddRecorder(game, stageNumber, GameAssets.DayLost);
        DangerMeter danger = game.AddComponent<DangerMeter>();
        SetupTools.SetArray(danger, "guards", eyes.ToArray());
        GameSettings settings = game.AddComponent<GameSettings>();
        SetupTools.SetField(settings, "mouseLook", hero.GetComponent<MouseLook>());
        SetupTools.SetField(settings, "pictureLook", PostFxBuilder.Build(head.GetComponent<Camera>()));

        LevelGame built = LevelGameBuilder.Build(level, dressing, digLayers, game, hero, head, mattress, guardWalks);
        ConnectLastCatch(game, built.Round, eyes);
        // A guard who hears him dig is a danger too: the screen edges and the heartbeat show it.
        SetupTools.SetField(danger, "hearing", built.Hearing);
        SetupTools.SetField(hero.GetComponent<PlayerFreeze>(), "dayLost", GameAssets.DayLost);
        StopAtTheEndOfTheDay(game, eyes);
        BuildSounds(danger, Object.FindAnyObjectByType<DigSite>(), built.Hope);
        HudBuilder.BuildForLevel(game, danger, level, built);
        HeroBuilder.ConnectToScene(hero, head);

        EditorSceneManager.SaveScene(scene, GameAssets.LevelScenePath(level));
        Debug.Log("Level built and saved: " + GameAssets.LevelScenePath(level));
    }

    /// <summary>
    /// The earth layer of every tile of the tunnel he digs, by how far it is from the sandbags where the tunnel starts:
    /// the first part of the way is sand, then wet brown earth, then dark earth.
    /// </summary>
    private static Dictionary<Vector2Int, int> DigLayers(LevelLayout layout, LevelDressing dressing)
    {
        var layers = new Dictionary<Vector2Int, int>();
        List<Vector2Int> sandbags = layout.FindAll(LevelLayout.Sandbags);
        if (sandbags.Count == 0)
        {
            return layers;
        }
        Dictionary<Vector2Int, int> steps = layout.StepsFrom(sandbags[0], layout.IsDigTile);
        int longest = 0;
        foreach (int count in steps.Values)
        {
            longest = Mathf.Max(longest, count);
        }
        foreach (KeyValuePair<Vector2Int, int> entry in steps)
        {
            // The sandbags themselves are step 0, and they are not part of the tunnel.
            if (entry.Value > 0)
            {
                layers[entry.Key] = LevelDressing.LayerAt(entry.Value, longest, dressing.earthLayers.Length);
            }
        }
        return layers;
    }

    /// <summary>The floor and wall materials of a tile: the area's floor and concrete walls, or bare earth in the tunnel he dug.</summary>
    private static Material[] MaterialsOf(Vector2Int tile, Dictionary<Vector2Int, Zone> zones, LevelDressing dressing, Dictionary<Vector2Int, int> digLayers)
    {
        if (digLayers.TryGetValue(tile, out int layer) && dressing.earthLayers.Length > 0)
        {
            Material earth = GameAssets.EarthLayer(layer, dressing.earthLayers[layer]);
            return new[] { earth, earth };
        }
        Zone zone = zones.TryGetValue(tile, out Zone found) ? found : Zone.Corridor;
        ZoneDressing look = dressing.For(zone);
        Material floor = look != null ? GameAssets.ZoneFloor(zone, look.floorTint) : GameAssets.EarthFloor;
        return new[] { floor, GameAssets.ConcreteWall };
    }

    /// <summary>
    /// Marks every part of the tunnel that never moves for static batching: when the game is built, Unity joins the parts
    /// that share a material into one big mesh, and draws it at once instead of part after part. A level has hundreds of
    /// small parts (the legs of a chair, a glass of tea), so this is what keeps it fast in the browser. Nothing changes in the look.
    /// The halos of the bulbs turn to face the player (Billboard), so they and their children are left out.
    /// A thing that will move later (a cable he picks up, earth he digs) must be built outside the tunnel, or be left out here too.
    /// </summary>
    private static void MarkStillThings(Transform tunnel)
    {
        foreach (Transform part in tunnel.GetComponentsInChildren<Transform>(true))
        {
            if (part.GetComponentInParent<Billboard>(true) != null)
            {
                continue;
            }
            StaticEditorFlags flags = GameObjectUtility.GetStaticEditorFlags(part.gameObject);
            GameObjectUtility.SetStaticEditorFlags(part.gameObject, flags | StaticEditorFlags.BatchingStatic);
        }
    }

    /// <summary>The mattress: its shape is part of the still tunnel, and the object the game uses (is the hero on it) is its own.</summary>
    private static GameObject BuildMattress(LevelLayout layout, Transform tunnel, Transform hero)
    {
        Vector3 place = layout.TileCenter(layout.FindAll(LevelLayout.Mattress)[0]);
        var shape = SetupTools.Child(tunnel, "Mattress");
        shape.transform.position = place;
        PropBuilder.MattressShapes(shape.transform);

        var mattress = new GameObject("Mattress Place");
        mattress.transform.position = place;
        SetupTools.SetField(mattress.AddComponent<Mattress>(), "hero", hero);
        return mattress;
    }

    /// <summary>
    /// The cell door opens with the action key, as in the tutorial. The electrical room's door stands open: the guard of that room
    /// walks in and out through it all the time.
    /// </summary>
    private static void BuildDoors(LevelLayout layout)
    {
        foreach (Vector2Int place in layout.FindAll(LevelLayout.Door))
        {
            GameObject hinge = PropBuilder.Door(layout, place);
            SetupTools.MakeUsable(hinge, "open the door", 0f, true);
            Door door = hinge.AddComponent<Door>();
            SetupTools.SetField(door, "doorOpened", GameAssets.DoorOpened);
            // The cell is the hero's way home, so the door swings out and lies against the corridor wall.
            // Swinging in, it stood in the cell across his way to the door.
            SetupTools.SetNumber(door, "openAngle", CellDoorOpenAngle);
        }
        foreach (Vector2Int place in layout.FindAll(LevelLayout.InnerDoor))
        {
            GameObject hinge = PropBuilder.Door(layout, place, "Electrical Room Door");
            hinge.transform.rotation *= Quaternion.Euler(0f, InnerDoorOpenAngle, 0f);
        }
    }

    /// <summary>Everyone who can catch the hero writes the reason in one place, and the round shows it next to the hope bar.</summary>
    private static void ConnectLastCatch(GameObject game, LevelRound round, List<Object> eyes)
    {
        LastCatch lastCatch = game.AddComponent<LastCatch>();
        SetupTools.SetField(round, "lastCatch", lastCatch);
        var catchers = new List<Object>(eyes);
        catchers.AddRange(Object.FindObjectsByType<GuardHearing>(FindObjectsSortMode.None));
        catchers.AddRange(Object.FindObjectsByType<CellCheck>(FindObjectsSortMode.None));
        foreach (Object catcher in catchers)
        {
            SetupTools.SetField(catcher, "lastCatch", lastCatch);
        }
    }

    /// <summary>
    /// When the level is won or the day is lost nobody catches any more: the eyes of the guards and the cameras,
    /// the guards' ears at the tunnel, the check of the cell and the bombings (which would turn the cameras on again) are turned off.
    /// The rules of the round and the last prayer are turned off too, so a day that was lost can't be won after it,
    /// and a day that was won can't be lost after it.
    /// </summary>
    private static void StopAtTheEndOfTheDay(GameObject game, List<Object> eyes)
    {
        var stopped = new List<Object>(eyes);
        stopped.AddRange(Object.FindObjectsByType<GuardHearing>(FindObjectsSortMode.None));
        stopped.AddRange(Object.FindObjectsByType<CellCheck>(FindObjectsSortMode.None));
        stopped.AddRange(Object.FindObjectsByType<Bombing>(FindObjectsSortMode.None));
        stopped.AddRange(Object.FindObjectsByType<LevelRound>(FindObjectsSortMode.None));
        stopped.AddRange(Object.FindObjectsByType<LastPrayer>(FindObjectsSortMode.None));
        StopOnEvent stop = game.AddComponent<StopOnEvent>();
        SetupTools.SetArray(stop, "events", new Object[] { GameAssets.LevelWon, GameAssets.DayLost });
        SetupTools.SetArray(stop, "stopped", stopped.ToArray());
    }

    /// <summary>
    /// Makes a thing stop working while the power is out: its light, its glow in the air (a beam or a halo, may be null),
    /// and the scripts that are given (null ones are skipped).
    /// </summary>
    private static void AddPowerCut(GameObject thing, Light light, Transform glow, params Behaviour[] scripts)
    {
        var stopped = new List<Object> { light };
        foreach (Behaviour script in scripts)
        {
            if (script != null)
            {
                stopped.Add(script);
            }
        }
        PowerCut cut = thing.AddComponent<PowerCut>();
        SetupTools.SetField(cut, "powerOut", GameAssets.PowerOut);
        SetupTools.SetField(cut, "powerBack", GameAssets.PowerBack);
        SetupTools.SetArray(cut, "stopped", stopped.ToArray());
        if (glow != null)
        {
            SetupTools.SetArray(cut, "hidden", new Object[] { glow.gameObject });
        }
    }

    private static void BuildSounds(DangerMeter danger, DigSite digSite, Hope hope)
    {
        var sounds = new GameObject("Sounds");
        AudioSource ambience = SceneBuilder.AddSource(sounds.transform, "Ambience", GameAssets.Sound("Ambience"), AmbienceVolume);
        SetupTools.SetField(ambience.gameObject.AddComponent<LoopOnEvent>(), "gameEvent", GameAssets.OpeningFinished);

        AudioSource heart = SceneBuilder.AddSource(sounds.transform, "Heartbeat", GameAssets.Sound("Heartbeat"), 0f);
        SetupTools.SetField(heart.gameObject.AddComponent<Heartbeat>(), "danger", danger);

        // The spoon in the earth, the earth that falls, the stones and his breath.
        if (digSite != null)
        {
            DigBuilder.BuildSounds(sounds.transform, digSite, hope);
        }

        GameObject effects = SceneBuilder.AddSource(sounds.transform, "Effects", null, 1f).gameObject;
        SceneBuilder.AddSound(effects, GameAssets.OpeningFinished, "Wake");
        SceneBuilder.AddSound(effects, GameAssets.PlayerCaught, GameAssets.BeatingSound);
        SceneBuilder.AddSound(effects, GameAssets.DoorOpened, "CrateTouch");
        SceneBuilder.AddSound(effects, GameAssets.ItemTaken, "CrateTouch");
        SceneBuilder.AddSound(effects, GameAssets.TaskDone, "Memory");
        SceneBuilder.AddSound(effects, GameAssets.Prayed, "Memory");
        SceneBuilder.AddSound(effects, GameAssets.MemoryFound, "Memory");
        SceneBuilder.AddSound(effects, GameAssets.BiteTaken, "Bite");
        SceneBuilder.AddSound(effects, GameAssets.GulpTaken, "Gulp");
        SceneBuilder.AddSound(effects, GameAssets.LampBuilt, "Click");
        SceneBuilder.AddSound(effects, GameAssets.LampSwitched, "Click");
        SceneBuilder.AddSound(effects, GameAssets.PowerOut, "Rumble");
        SceneBuilder.AddSound(effects, GameAssets.LevelWon, "Win");
    }
}
