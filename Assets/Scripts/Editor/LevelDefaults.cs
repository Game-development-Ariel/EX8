using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The first values of the level assets: the maps of the three levels as drawn in the vision document
/// (Light-in-the-Tunnel/story-and-levels.md, stages 2 to 4), the guards' routes from the text under each map,
/// and the dressing of every area from topic 8 of the design (world building).
/// An asset is created from these only when it is missing. After that the asset is the truth: changes made in the
/// Inspector are kept, and nothing here runs again.
///
/// Two symbols differ from the vision's drawings, because the shared legend already uses them:
/// the two cables (1 and 2 in the drawings) are 'c', and the broken lamp (L in the drawing) is 'M'.
/// </summary>
public static class LevelDefaults
{
    private const string LevelsFolder = "Assets/Data/Levels/";
    private const string DressingPath = LevelsFolder + "LevelDressing.asset";

    // How long the guards stand, in seconds.
    // The vision: the patrolling guard "stops five seconds at every end".
    private const float PatrolEndSeconds = 5f;
    // The vision: the guard of the electrical room "sits twenty seconds" before he walks.
    private const float SeatedSeconds = 20f;
    // The guard who checks the cell waits in the guards' room this long, so with his walk there and back
    // his whole round is about two minutes. The vision says sixty seconds, but the bots of the playtest
    // showed that a careful trip to the dig and back takes about that long, so no time was left to dig.
    private const float CellCheckWaitSeconds = 90f;
    // He looks at the cell door this long before he goes back.
    private const float AtTheDoorSeconds = 3f;
    // The tutorial's guard stands a moment at every corner of the ring.
    private const float TutorialStopSeconds = 1.5f;
    // A tile of a route that the guard walks through without standing.
    private const float NoStop = 0f;
    private const float WalkingSpeed = 1.4f;

    // The cameras of each level. Topic 1.2 of the design has cones of 45, 60 and 75 degrees. The playtest bot could not
    // cross the junction of the medium level with 45 without being caught, and crossed it in every run with 30.
    // The hardest level's camera turns fastest: the design has a camera that turns every eight seconds.
    private const float EasyCone = 30f;
    private const float MediumCone = 30f;
    private const float HardCone = 30f;
    private const float NormalSweep = 90f;
    private const float WideSweep = 120f;
    private const float EasySweepSeconds = 12f;
    private const float MediumSweepSeconds = 12f;
    private const float HardSweepSeconds = 10f;

    private static readonly string[] TutorialRows =
    {
        "#######################",
        "###########.###########",
        "#S@L.#...........######",
        "#....#.#########.######",
        "#N...D.#########L.W####",
        "#K...#.#########.######",
        "#....#..P..L.....######",
        "###########.###########",
        "#######################",
    };

    // Stage 2, "day 23": the cell, the corridor, the guards' room, the storeroom, and a turn with a wall of sandbags.
    // After the first playtest (assignment 8) it is no longer the vision's drawing: there was one way everywhere, and it was
    // the guard's way too. Now four ways lead to the storeroom, each with another danger: the west passage (the camera),
    // the middle one (the second guard), the east one (through the guards' room), and a narrow shaft full of rubble (slow).
    private static readonly string[] EasyRows =
    {
        "##########################",
        "#......#######m###rrrrrr##",
        "#.S....#######.###rrrrrr##",
        "#......D.H........rrrrrm##",
        "#......####.####.###.#####",
        "#......#xxx.####.H##.#####",
        "########x##.####.###.H####",
        "########x#B......###.#####",
        "########x##C####.###.#####",
        "########xxxxxssssss..T####",
        "#############sFWsss#######",
        "#############ssssss#######",
        "#############H############",
        "##########################",
    };

    // Stage 3, "day 140": the same tunnel two rows lower, with the electrical room and the corridor that fell in.
    private static readonly string[] MediumRows =
    {
        "##################################",
        "############ceee##################",
        "############eeeg##################",
        "#......######d####rrrMrr##########",
        "#.S....####C#.####rrrrrr##########",
        "#......D.H........rrrrrr##########",
        "#......####.######################",
        "#......####.######################",
        "###########.H###########V#########",
        "#######~~~B..........xxx......c###",
        "###############T.#################",
        "#############ssssss###############",
        "#############sFWsss###############",
        "#############ssssss###############",
        "##################################",
        "##################################",
    };

    // Stage 4, "the night": the same tunnel, and the tunnel he digs west from the sandbags. The mattress is the only quiet place.
    private static readonly string[] HardRows =
    {
        "##################################",
        "############ceee##################",
        "############eeeg##################",
        "#......######d####rrrMrr##########",
        "#.S....####C#.####rrrrrr##########",
        "#......D.H........rrrrrr##########",
        "#......####.######################",
        "#......####.######################",
        "###########.H###########V#########",
        "###~~~~===B..........xxx......c###",
        "#~~~###########T.#################",
        "#Y###########ssssss###############",
        "#O###########sFWsss###############",
        "#############ssssss###############",
        "##################################",
        "##################################",
    };

    // ---- the numbers of day 23
    // The hope he wakes up with.
    private const int EasyHopeAtStart = 50;
    // The most hope he can have in the level.
    private const int EasyHopeCeiling = 90;
    // The hope that time itself takes, every minute.
    private const float EasyHopeLostPerMinute = 3f;
    // The hope a catch takes.
    private const int EasyHopeLostWhenCaught = 5;
    // With this catch the day starts again. The vision: 100 points of life, and every catch takes 25.
    private const int EasyCatchesThatLoseTheDay = 4;
    // The food in him when he wakes up, from the vision's table.
    private const float EasyFoodAtStart = 30f;
    // The food a minute takes. He gets hungry (under 25) after the first minute, so going out for food soon is worth it.
    private const float EasyFoodLostPerMinute = 5f;
    // A bit more than one tile: whoever presses himself against the wall of a corridor next to a guard is felt.
    private const float EasyGuardsFeelWithinMeters = 1.6f;
    // Seconds the key is held for a prayer.
    private const float EasyPrayerSeconds = 4f;
    // Seconds he waits between prayers.
    private const float EasySecondsBetweenPrayers = 60f;

    // ---- the numbers of day 140
    // The hope he wakes up with.
    private const int MediumHopeAtStart = 50;
    // The most hope he can have in the level.
    private const int MediumHopeCeiling = 75;
    // The hope that time itself takes, every minute.
    private const float MediumHopeLostPerMinute = 3f;
    // The hope a catch takes.
    private const int MediumHopeLostWhenCaught = 8;
    // Seconds the key is held for a prayer.
    private const float MediumPrayerSeconds = 5f;
    // Seconds he waits between prayers.
    private const float MediumSecondsBetweenPrayers = 90f;
    // Seconds to dig a meter with light and good hope.
    private const float MediumDigSecondsPerMeter = 6f;
    // Seconds the battery of the lamp lasts. Three meters take 18 seconds with good hope and 36 in despair,
    // so there is light for the whole day also for a slow digger, as long as he puts it out when he does not dig.
    private const float MediumLampBatterySeconds = 60f;
    // Seconds from one bombing to the next.
    private const float MediumSecondsBetweenBombings = 90f;
    // Seconds the power stays out after a bombing.
    private const float MediumSecondsWithoutPower = 5f;

    // ---- the numbers of the last night
    // The hope he wakes up with.
    private const int HardHopeAtStart = 50;
    // The most hope he can have in the level.
    private const int HardHopeCeiling = 60;
    // The hope that time itself takes, every minute.
    private const float HardHopeLostPerMinute = 3f;
    // The hope a catch takes.
    private const int HardHopeLostWhenCaught = 15;
    // Seconds the key is held for a prayer.
    private const float HardPrayerSeconds = 6f;
    // Seconds he waits between prayers.
    private const float HardSecondsBetweenPrayers = 120f;
    // Seconds to dig a meter with light and good hope.
    private const float HardDigSecondsPerMeter = 6f;
    // Seconds the battery of the lamp lasts.
    private const float HardLampBatterySeconds = 80f;
    // Seconds from one bombing to the next.
    private const float HardSecondsBetweenBombings = 70f;
    // Seconds the power stays out after a bombing.
    private const float HardSecondsWithoutPower = 6f;
    // Which guard of the list checks the cell, counted from 1.
    private const int HardGuardWhoChecksTheCell = 3;
    // Which stop of his route is the cell door, counted from 1.
    private const int HardCellDoorStop = 3;

    // The tiles the guards walk between, as (column, row) on the maps above. Row 0 is the top row, which is the north.

    // The tutorial map: the four corners of the ring corridor.
    private static readonly Vector2Int TutorialRingNorthWest = new Vector2Int(6, 2);
    private static readonly Vector2Int TutorialRingNorthEast = new Vector2Int(16, 2);
    private static readonly Vector2Int TutorialRingSouthEast = new Vector2Int(16, 6);
    private static readonly Vector2Int TutorialRingSouthWest = new Vector2Int(6, 6);

    // The easy map: the ring around the level, and the middle passage inside it.
    private static readonly Vector2Int EasyEastCorner = new Vector2Int(20, 3);
    private static readonly Vector2Int EasyJunction = new Vector2Int(11, 3);
    private static readonly Vector2Int EasySouthCorner = new Vector2Int(11, 7);
    private static readonly Vector2Int EasyTurnToStoreroom = new Vector2Int(16, 7);
    private static readonly Vector2Int EasyStoreroom = new Vector2Int(16, 9);
    private static readonly Vector2Int EasyEastBend = new Vector2Int(20, 9);
    private static readonly Vector2Int EasyGuardRoomSeat = new Vector2Int(20, 1);
    private static readonly Vector2Int EasyMiddlePassage = new Vector2Int(16, 3);

    // The medium and the hard maps: the same route, two rows lower.
    private static readonly Vector2Int GuardRoomEntrance = new Vector2Int(18, 5);
    private static readonly Vector2Int Junction = new Vector2Int(11, 5);
    private static readonly Vector2Int SouthCorner = new Vector2Int(11, 9);
    private static readonly Vector2Int TurnToStoreroom = new Vector2Int(16, 9);
    private static readonly Vector2Int Storeroom = new Vector2Int(16, 11);

    // The medium and the hard maps: the electrical room, north of the corridor.
    private static readonly Vector2Int ElectricalRoomSeat = new Vector2Int(15, 2);
    private static readonly Vector2Int ElectricalRoomAboveItsDoor = new Vector2Int(13, 2);
    private static readonly Vector2Int CorridorBelowElectricalRoom = new Vector2Int(13, 5);

    // The hard map: the way of the guard who checks the cell.
    private static readonly Vector2Int GuardRoomWaitingPlace = new Vector2Int(20, 4);
    private static readonly Vector2Int GuardRoomOnCorridorRow = new Vector2Int(20, 5);
    private static readonly Vector2Int OutsideCellDoor = new Vector2Int(8, 5);

    // The floor color of every area.
    private static readonly Color CellFloorTint = new Color(0.78f, 0.74f, 0.7f);
    private static readonly Color CorridorFloorTint = new Color(0.95f, 0.9f, 0.85f);
    private static readonly Color GuardRoomFloorTint = new Color(1f, 0.86f, 0.7f);
    private static readonly Color StoreroomFloorTint = new Color(0.92f, 0.85f, 0.68f);
    private static readonly Color ElectricalRoomFloorTint = new Color(0.7f, 0.76f, 0.82f);
    private static readonly Color DugTunnelFloorTint = new Color(0.85f, 0.75f, 0.55f);

    // The earth of the tunnel he digs, layer by layer.
    private static readonly Color SandColor = new Color(0.85f, 0.75f, 0.55f);
    private static readonly Color WetEarthColor = new Color(0.48f, 0.34f, 0.24f);
    private static readonly Color DarkEarthColor = new Color(0.25f, 0.19f, 0.15f);

    // The soft light over a quiet place.
    private const float QuietLightIntensity = 0.6f;
    // How far it reaches, in meters.
    private const float QuietLightRange = 2.2f;
    private static readonly Color QuietLightColor = new Color(1f, 0.8f, 0.55f);

    // How many of each thing stand in an area. Most things are there once.
    private const int OneOfIt = 1;
    // Four bulbs and not more: every light is worked out again in every frame, and in the browser that is what slows a level down.
    private const int CorridorBulbs = 4;
    private const int CorridorPalestinianFlags = 3;
    private const int CorridorHamasFlags = 2;
    private const int GuardRoomChairs = 3;
    private const int GuardRoomMattresses = 2;
    private const int StoreroomCrates = 3;
    private const int StoreroomWaterPacks = 2;
    private const int StoreroomFlourSacks = 2;
    private const int ElectricalRoomPanels = 3;

    public static void FillTutorial(LevelLayout layout)
    {
        layout.rows = TutorialRows;
        // Around the ring, standing a moment at every corner.
        layout.guards = new List<GuardRoute>
        {
            Route((TutorialRingNorthWest, TutorialStopSeconds), (TutorialRingNorthEast, TutorialStopSeconds),
                (TutorialRingSouthEast, TutorialStopSeconds), (TutorialRingSouthWest, TutorialStopSeconds)),
        };
    }

    /// <summary>The three levels, easy first. Each asset is created from the design if it is missing.</summary>
    public static LevelSettings[] Levels()
    {
        LevelSettings easy = Level("Easy", "Day 23  ·  easy", "Day 23.", EasyRows, EasyGuards(), EasyCone, NormalSweep, EasySweepSeconds, FillEasy);
        LevelSettings medium = Level("Medium", "Day 140  ·  medium", "Day 140.", MediumRows, MediumGuards(), MediumCone, NormalSweep, MediumSweepSeconds, FillMedium);
        LevelSettings hard = Level("Hard", "The night  ·  hard", "Tonight.", HardRows, HardGuards(), HardCone, WideSweep, HardSweepSeconds, FillHard);
        return new[] { easy, medium, hard };
    }

    // The verses of the design's table, in Hebrew, as they are written in the Bible, without vowel points.
    // The name of God is written as it is in everyday print. Each level says its own verses, in this order.
    // The lines are short and broken by hand, because the Text can't wrap Hebrew (see HebrewLine).
    // Psalms 27:14, without its last words: "Wait for the Lord. Be strong, and let your heart take courage."
    private const string WaitForTheLord = "\"קוה אל ה' חזק ויאמץ לבך\"\nתהלים כז, יד";
    // Psalms 121:4: "Behold, He who keeps Israel will neither slumber nor sleep."
    private const string KeeperOfIsrael = "\"הנה לא ינום ולא יישן שומר ישראל\"\nתהלים קכא, ד";
    // Psalms 121:1-2, without the title "A song of ascents": "I lift up my eyes to the mountains. From where will
    // my help come? My help comes from the Lord, maker of heaven and earth."
    private const string LiftMyEyes = "\"אשא עיני אל ההרים מאין יבא עזרי\nעזרי מעם ה' עשה שמים וארץ\"\nתהלים קכא, א-ב";
    // Psalms 23:4: "Though I walk through the valley of the shadow of death, I will fear no evil, for You are with me."
    private const string ValleyOfTheShadow = "\"גם כי אלך בגיא צלמות לא אירא רע\nכי אתה עמדי\"\nתהלים כג, ד";
    // Jeremiah 31:16 in the common Hebrew numbering, 31:17 in the English one: "And there is hope for your future,
    // says the Lord, and the children will come back to their own border."
    private const string HopeForYourFuture = "\"ויש תקוה לאחריתך נאם ה'\nושבו בנים לגבולם\"\nירמיהו לא, טז";

    // The memories. The vision has both: the family around the Shabbat table, and the note with the names of the family.
    private const string MemoryOfShabbat = "Friday evening. Everyone around the table.\nThey are keeping my chair.";
    private const string MemoryOfTheNames = "A note with the names of my family.\nI read them one by one, without a sound.";

    // Stage 2 of the design, "day 23": learn the guards, find the marks and the soft wall, and bring food. Two guards, one camera.
    // The hope numbers are the design's table "the progress between the stages", and the price of a catch is topic 1.2 (5, 10, 20).
    // The fall of the hope per minute is lower than the design's first guess (5, 7, 10): with those a careful player lost
    // the day before he could finish. The design says these numbers are tuned after playing.
    private static void FillEasy(LevelSettings level)
    {
        level.openingThought = "No tray today. If I don't go, I don't eat.\nAnd the journal says: \"We counted too. Find us.\"";
        level.endThought = "Day 23. There is a place to dig.\nBut in the dark I can't. I need light.";
        level.nextScene = "LevelMedium";
        level.showsTaskMarker = true;
        level.findTheMarks = true;
        level.bringFood = true;
        level.hopeAtStart = EasyHopeAtStart;
        level.hopeCeiling = EasyHopeCeiling;
        level.hopeLostPerMinute = EasyHopeLostPerMinute;
        level.hopeLostWhenCaught = EasyHopeLostWhenCaught;
        level.prayerSeconds = EasyPrayerSeconds;
        level.secondsBetweenPrayers = EasySecondsBetweenPrayers;
        level.verses = new[] { WaitForTheLord, KeeperOfIsrael };
        level.verseAtTheMarks = ValleyOfTheShadow;
        level.catchesThatLoseTheDay = EasyCatchesThatLoseTheDay;
        level.foodAtStart = EasyFoodAtStart;
        level.foodLostPerMinute = EasyFoodLostPerMinute;
        level.guardsFeelWithinMeters = EasyGuardsFeelWithinMeters;
        level.memories = new[] { MemoryOfShabbat, MemoryOfTheNames };
        level.praysInHidingPlaces = true;
    }

    // Stage 3, "day 140": build the lamp from two cables and a bulb, and dig the first three meters. Two guards, two cameras,
    // a bombing every minute and a half, and the breaking point in the middle.
    private static void FillMedium(LevelSettings level)
    {
        level.openingThought = "Day 140. I am weaker. But I have a plan.\nTwo cables and a bulb, and then: the sandbags.";
        level.endThought = "Day 140. Three meters. The light holds.";
        level.nextScene = "LevelHard";
        level.bringFood = true;
        level.foodIsOptional = true;
        level.showsTaskMarker = true;
        level.buildTheLamp = true;
        level.hasBreakingPoint = true;
        level.hopeAtStart = MediumHopeAtStart;
        level.hopeCeiling = MediumHopeCeiling;
        level.hopeLostPerMinute = MediumHopeLostPerMinute;
        level.hopeLostWhenCaught = MediumHopeLostWhenCaught;
        level.prayerSeconds = MediumPrayerSeconds;
        level.praysInHidingPlaces = true;
        level.secondsBetweenPrayers = MediumSecondsBetweenPrayers;
        level.verses = new[] { LiftMyEyes, WaitForTheLord };
        level.digSecondsPerMeter = MediumDigSecondsPerMeter;
        level.lampBatterySeconds = MediumLampBatterySeconds;
        level.secondsBetweenBombings = MediumSecondsBetweenBombings;
        level.secondsWithoutPower = MediumSecondsWithoutPower;
    }

    // Stage 4, "the night": dig the last seven meters and the root, in a few trips. Three guards, and the third checks the cell
    // about every two minutes: whoever is not on the mattress then is caught. The lamp has a battery of 80 seconds.
    private static void FillHard(LevelSettings level)
    {
        level.openingThought = "Tonight. Seven meters, and I am out.\nHe looks into the cell every two minutes. I must be on the mattress when he does.";
        level.endThought = "The earth opens. Cold air.";
        level.nextScene = EndingBuilder.SceneName;
        level.isLastLevel = true;
        level.bringFood = true;
        level.foodIsOptional = true;
        level.showsTaskMarker = true;
        level.canWriteOnSandbag = true;
        level.hopeAtStart = HardHopeAtStart;
        level.hopeCeiling = HardHopeCeiling;
        level.hopeLostPerMinute = HardHopeLostPerMinute;
        level.hopeLostWhenCaught = HardHopeLostWhenCaught;
        level.prayerSeconds = HardPrayerSeconds;
        level.secondsBetweenPrayers = HardSecondsBetweenPrayers;
        level.verses = new[] { HopeForYourFuture, LiftMyEyes };
        level.digSecondsPerMeter = HardDigSecondsPerMeter;
        level.startsWithLamp = true;
        level.lampBatterySeconds = HardLampBatterySeconds;
        level.secondsBetweenBombings = HardSecondsBetweenBombings;
        level.secondsWithoutPower = HardSecondsWithoutPower;
        // The third guard of the list checks the cell, and the third stop of his route is the cell door.
        level.guardWhoChecksTheCell = HardGuardWhoChecksTheCell;
        level.cellDoorStop = HardCellDoorStop;
    }

    // The first guard walks the whole ring, once one way and once the other, and rests at the guards' room and at the storeroom.
    // So he is not always on the hero's way: while he is on one side, the other side is free.
    // The second sits in the guards' room, and then walks down the middle passage and back. His round is half the first one's,
    // so the two never meet in a passage that has room for one.
    private static List<GuardRoute> EasyGuards()
    {
        return new List<GuardRoute>
        {
            Route((EasyEastCorner, PatrolEndSeconds), (EasyJunction, NoStop), (EasySouthCorner, NoStop), (EasyTurnToStoreroom, NoStop),
                (EasyStoreroom, PatrolEndSeconds), (EasyEastBend, NoStop),
                (EasyEastCorner, PatrolEndSeconds), (EasyEastBend, NoStop), (EasyStoreroom, PatrolEndSeconds),
                (EasyTurnToStoreroom, NoStop), (EasySouthCorner, NoStop), (EasyJunction, NoStop)),
            Route((EasyGuardRoomSeat, SeatedSeconds), (EasyEastCorner, NoStop), (EasyMiddlePassage, NoStop),
                (EasyTurnToStoreroom, NoStop), (EasyMiddlePassage, NoStop), (EasyEastCorner, NoStop)),
        };
    }

    // The vision: the first guard walks the same route two rows lower. The second sits in the electrical room,
    // then walks out through its door to the turn by the sandbags and back.
    private static List<GuardRoute> MediumGuards()
    {
        return new List<GuardRoute>
        {
            Route((GuardRoomEntrance, PatrolEndSeconds), (Junction, NoStop), (SouthCorner, NoStop), (TurnToStoreroom, NoStop),
                (Storeroom, PatrolEndSeconds), (TurnToStoreroom, NoStop), (SouthCorner, NoStop), (Junction, NoStop)),
            Route((ElectricalRoomSeat, SeatedSeconds), (ElectricalRoomAboveItsDoor, NoStop), (CorridorBelowElectricalRoom, NoStop), (Junction, NoStop),
                (SouthCorner, NoStop), (Junction, NoStop), (CorridorBelowElectricalRoom, NoStop), (ElectricalRoomAboveItsDoor, NoStop)),
        };
    }

    // The vision: the two guards of the medium level, and a third who leaves the guards' room about every sixty seconds
    // to check the cell.
    private static List<GuardRoute> HardGuards()
    {
        List<GuardRoute> guards = MediumGuards();
        guards.Add(Route((GuardRoomWaitingPlace, CellCheckWaitSeconds), (GuardRoomOnCorridorRow, NoStop),
            (OutsideCellDoor, AtTheDoorSeconds), (GuardRoomOnCorridorRow, NoStop)));
        return guards;
    }

    private static GuardRoute Route(params (Vector2Int Tile, float Seconds)[] stops)
    {
        var route = new GuardRoute { speed = WalkingSpeed };
        foreach ((Vector2Int tile, float seconds) in stops)
        {
            route.stops.Add(new RouteStop { tile = tile, seconds = seconds });
        }
        return route;
    }

    private static LevelSettings Level(string name, string menuLabel, string caption, string[] rows, List<GuardRoute> guards,
        float cone, float sweep, float sweepSeconds, System.Action<LevelSettings> fillTheGame)
    {
        string layoutPath = LevelsFolder + name + "Layout.asset";
        LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelLayout>(layoutPath);
        if (layout == null)
        {
            layout = SetupTools.Asset<LevelLayout>(layoutPath);
            layout.rows = rows;
            layout.guards = guards;
            EditorUtility.SetDirty(layout);
        }

        string settingsPath = LevelsFolder + name + "Level.asset";
        LevelSettings level = AssetDatabase.LoadAssetAtPath<LevelSettings>(settingsPath);
        if (level == null)
        {
            level = SetupTools.Asset<LevelSettings>(settingsPath);
            level.menuLabel = menuLabel;
            level.sceneName = "Level" + name;
            level.caption = caption;
            level.layout = layout;
            level.cameraConeAngle = cone;
            level.cameraSweepAngle = sweep;
            level.cameraSweepSeconds = sweepSeconds;
            fillTheGame(level);
            EditorUtility.SetDirty(level);
        }
        return level;
    }

    /// <summary>The dressing that all the levels share. Created from topic 8 of the design if it is missing.</summary>
    public static LevelDressing Dressing()
    {
        LevelDressing dressing = AssetDatabase.LoadAssetAtPath<LevelDressing>(DressingPath);
        if (dressing != null)
        {
            return dressing;
        }
        dressing = SetupTools.Asset<LevelDressing>(DressingPath);
        // Soft colors, as decided for the game: every area has its own floor, so the player knows where he is.
        dressing.zones = new List<ZoneDressing>
        {
            Dress(Zone.Cell, CellFloorTint,
                (PropKind.Bucket, OneOfIt), (PropKind.Journal, OneOfIt)),
            // Topic 8: hanging lamps, Palestinian flags and Hamas symbols along the corridors. The pipes and cables are on every corridor tile anyway.
            Dress(Zone.Corridor, CorridorFloorTint,
                (PropKind.HangingBulb, CorridorBulbs), (PropKind.PalestinianFlag, CorridorPalestinianFlags), (PropKind.HamasFlag, CorridorHamasFlags)),
            // Topic 8: a strong light, plastic chairs, tea, a radio, a fan, a weapon against the wall, mattresses, snacks, flags and a map.
            Dress(Zone.GuardRoom, GuardRoomFloorTint,
                (PropKind.StrongLamp, OneOfIt), (PropKind.PlasticChair, GuardRoomChairs), (PropKind.TeaTable, OneOfIt), (PropKind.Radio, OneOfIt),
                (PropKind.Fan, OneOfIt), (PropKind.Rifle, OneOfIt), (PropKind.GuardMattress, GuardRoomMattresses), (PropKind.SnackBags, OneOfIt),
                (PropKind.PalestinianFlag, OneOfIt), (PropKind.HamasFlag, OneOfIt), (PropKind.WallMap, OneOfIt)),
            // Topic 8: humanitarian aid crates, bottles of water and sacks of flour.
            Dress(Zone.Storeroom, StoreroomFloorTint,
                (PropKind.HangingBulb, OneOfIt), (PropKind.AidCrate, StoreroomCrates), (PropKind.WaterPack, StoreroomWaterPacks),
                (PropKind.FlourSack, StoreroomFlourSacks)),
            // Topic 8: old electric panels and broken lamps.
            Dress(Zone.ElectricalRoom, ElectricalRoomFloorTint,
                (PropKind.BrokenLamp, OneOfIt), (PropKind.ElectricPanel, ElectricalRoomPanels)),
            Dress(Zone.DugTunnel, DugTunnelFloorTint),
        };
        // Topic 8: "sand, then wet brown earth, then dark earth, and at the end the root".
        dressing.earthLayers = new[] { SandColor, WetEarthColor, DarkEarthColor };
        dressing.quietLightColor = QuietLightColor;
        dressing.quietLightIntensity = QuietLightIntensity;
        dressing.quietLightRange = QuietLightRange;
        EditorUtility.SetDirty(dressing);
        return dressing;
    }

    private static ZoneDressing Dress(Zone zone, Color floorTint, params (PropKind Kind, int Count)[] props)
    {
        var dressing = new ZoneDressing { zone = zone, floorTint = floorTint };
        foreach ((PropKind kind, int count) in props)
        {
            dressing.props.Add(new PropCount { kind = kind, count = count });
        }
        return dressing;
    }
}
