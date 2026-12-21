using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The paths of the assets the builders use, and the data assets (events, the level layout, the opening timeline, materials)
/// that are created if they are missing. An asset that already exists is kept, so changes made in the Inspector survive a rebuild.
/// </summary>
public static class GameAssets
{
    // The hope of the frozen days: what the fear of the first day takes, and what the one action of every other day gives.
    private const int HopeLostToFear = -5;
    private const int HopeFromFrozenDayAction = 5;

    // How strong every part of the picture is in each moment of the opening film, from 0 (not there) to 1 (full).
    private const float NightEdges = 0.4f;
    private const float DawnSun = 0.45f;
    private const float DawnBeams = 0.8f;
    private const float DawnEdges = 0.3f;
    private const float SunriseBeams = 0.45f;
    private const float SunriseEdges = 0.25f;
    private const float AttackSmoke = 0.7f;
    private const float AttackShake = 0.6f;
    private const float AttackEdges = 0.6f;
    private const float FallingRockets = 0.4f;
    private const float FallingSmoke = 0.9f;
    private const float FallingShake = 0.35f;
    private const float FallingEdges = 0.85f;

    public const string ScenePath = "Assets/Scenes/Tutorial.unity";
    public const string ScenesFolder = "Assets/Scenes/";
    public const string WallsLayer = "Walls";

    /// <summary>Unity's own layer for everything on a canvas.</summary>
    public const string UiLayer = "UI";

    /// <summary>The tag Unity looks for when a script asks for the main camera.</summary>
    public const string MainCameraTag = "MainCamera";

    /// <summary>The name of the "how shiny" number in the URP Lit shader.</summary>
    public const string SmoothnessProperty = "_Smoothness";

    // Pictures in the Resources folder that many builders put on the screen.
    private const string GlowSpritePath = "UI/Glow";
    private const string VignetteSpritePath = "UI/Vignette";
    private const string GlowTexturePath = "Assets/Resources/UI/Glow.png";

    private const string EventsFolder = "Assets/Data/Events/";
    private const string MaterialsFolder = "Assets/Materials/";
    public const string AudioFolder = "Assets/Resources/Audio/";
    private const string LitShader = "Universal Render Pipeline/Lit";
    private const string UnlitShader = "Universal Render Pipeline/Unlit";
    private const string ParticleShader = "Universal Render Pipeline/Particles/Unlit";

    private static readonly Color EarthTint = new Color(0.95f, 0.9f, 0.85f);
    private static readonly Color ConcreteTint = new Color(0.9f, 0.88f, 0.84f);
    private const float EarthSmoothness = 0.12f;
    private const float ConcreteSmoothness = 0.15f;
    // A new material is rough, until Surface() gives it its own smoothness.
    private const float DefaultSmoothness = 0.1f;

    // The names of the numbers, the textures and the switches ("keywords") of the URP shaders.
    private const string NormalMapProperty = "_BumpMap";
    private const string NormalMapKeyword = "_NORMALMAP";
    private const string SurfaceTypeProperty = "_Surface";
    private const string BlendModeProperty = "_Blend";
    private const string SourceBlendProperty = "_SrcBlend";
    private const string DestinationBlendProperty = "_DstBlend";
    private const string DepthWriteProperty = "_ZWrite";
    private const string CullProperty = "_Cull";
    private const string KeepsShineProperty = "_BlendModePreserveSpecular";
    private const string DepthTestProperty = "_ZTest";
    // The walls, the floors and the things: the light of the map simulation.
    private const string SurfaceShader = "Tunnel/Worn Surface";
    private const string VerseShader = "Tunnel/Verse Letters";
    private const string SmallThingsShader = "Tunnel/Small Things";
    private const string TransparentKeyword = "_SURFACE_TYPE_TRANSPARENT";
    private const string AlphaClipProperty = "_AlphaClip";
    private const string AlphaCutoffProperty = "_Cutoff";
    private const string AlphaTestKeyword = "_ALPHATEST_ON";

    // The values the shaders expect in those numbers.
    private const float TransparentSurface = 1f;
    private const float AdditiveBlend = 2f;
    private const float SwitchedOff = 0f;
    private const float SwitchedOn = 1f;
    // A pixel of a decal that is more see-through than this is not drawn.
    private const float DecalAlphaCutoff = 0.35f;

    // The sky of every look of the opening film: the color at the top of the screen and at the bottom.
    private static readonly Color NightSkyTop = new Color(0.03f, 0.02f, 0.1f);
    private static readonly Color NightSkyBottom = new Color(0.3f, 0.08f, 0.34f);
    private static readonly Color DawnSkyTop = new Color(0.1f, 0.09f, 0.28f);
    private static readonly Color DawnSkyBottom = new Color(0.9f, 0.4f, 0.36f);
    private static readonly Color SunriseSkyTop = new Color(0.3f, 0.36f, 0.62f);
    private static readonly Color SunriseSkyBottom = new Color(1f, 0.68f, 0.42f);
    private static readonly Color AttackSkyTop = new Color(0.2f, 0.2f, 0.25f);
    private static readonly Color AttackSkyBottom = new Color(0.5f, 0.38f, 0.32f);
    private static readonly Color FallingSkyTop = new Color(0.16f, 0.16f, 0.19f);
    private static readonly Color FallingSkyBottom = new Color(0.42f, 0.32f, 0.28f);
    private static readonly Color TakenSkyTop = new Color(0.12f, 0.12f, 0.14f);
    private static readonly Color TakenSkyBottom = new Color(0.3f, 0.24f, 0.22f);

    // The second every part of the opening film starts at, and the second the film ends.
    private const float HeadphonesStart = 0f;
    private const float PartyStart = 3f;
    private const float DawnStart = 9f;
    private const float SunriseStart = 15f;
    private const float StopStart = 18f;
    private const float AttackStart = 19f;
    private const float FallStart = 30f;
    private const float TakenStart = 40f;
    private const float BlackStart = 45f;
    private const float DateStart = 50f;
    private const float OpeningSeconds = 55f;

    // How fast the picture changes into the look of every part: 1 takes one second, 0.2 takes five.
    private const float HeadphonesChangeSpeed = 1f;
    private const float PartyChangeSpeed = 0.8f;
    private const float DawnChangeSpeed = 0.2f;
    private const float SunriseChangeSpeed = 0.5f;
    private const float StopChangeSpeed = 0f;
    private const float AttackChangeSpeed = 0.9f;
    private const float FallChangeSpeed = 0.3f;
    private const float TakenChangeSpeed = 0.35f;
    private const float BlackChangeSpeed = 1f;
    private const float DateChangeSpeed = 1f;

    // How loud the party music is in every part that has music, from 0 (cut) to 1.
    private const float NoMusic = 0f;
    private const float PartyMusic = 0.8f;
    private const float DawnMusic = 0.9f;
    private const float SunriseMusic = 1f;

    public static GameEvent GameStarted => Event("GameStarted");
    public static GameEvent OpeningFinished => Event("OpeningFinished");
    public static GameEvent EyesOpen => Event("EyesOpen");
    public static GameEvent HeroAwake => Event("HeroAwake");
    public static GameEvent DoorOpened => Event("DoorOpened");
    public static GameEvent PlayerCaught => Event("PlayerCaught");
    public static GameEvent HeroRecovered => Event("HeroRecovered");
    public static GameEvent BottlePicked => Event("BottlePicked");
    public static GameEvent BottleDropped => Event("BottleDropped");
    public static GameEvent BottleDelivered => Event("BottleDelivered");
    public static GameEvent LevelWon => Event("LevelWon");

    // The events of the levels.
    public static GameEvent DayLost => Event("DayLost");
    public static GameEvent ItemTaken => Event("ItemTaken");
    public static GameEvent TaskDone => Event("TaskDone");
    public static GameEvent BiteTaken => Event("BiteTaken");
    public static GameEvent GulpTaken => Event("GulpTaken");
    public static GameEvent MemoryFound => Event("MemoryFound");
    public static GameEvent Prayed => Event("Prayed");
    public static GameEvent VerseCarved => Event("VerseCarved");
    public static GameEvent MeterDug => Event("MeterDug");
    public static GameEvent LampBuilt => Event("LampBuilt");
    public static GameEvent PowerOut => Event("PowerOut");
    public static GameEvent PowerBack => Event("PowerBack");
    public static GameEvent CellCheckComing => Event("CellCheckComing");
    public static GameEvent LampSwitched => Event("LampSwitched");

    // The blows heard in the dark when the hero is caught. The eyes stay shut for as long as it plays.
    public const string BeatingSound = "Beating";

    private static GameEvent Event(string name)
    {
        return SetupTools.Asset<GameEvent>(EventsFolder + name + ".asset");
    }

    public static AudioClip Sound(string name)
    {
        // Most sounds are .wav files, and a few are .ogg.
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + name + ".wav");
        return clip != null ? clip : SetupTools.Load<AudioClip>(AudioFolder + name + ".ogg");
    }

    /// <summary>
    /// The tutorial map: the cell, and a ring corridor that the guard walks around. The water is in a nook on the far side.
    /// The two one-tile alcoves, north and south of the ring, are places to hide while the guard passes.
    /// </summary>
    public static LevelLayout TutorialLayout
    {
        get
        {
            const string path = "Assets/Data/TutorialLayout.asset";
            LevelLayout layout = AssetDatabase.LoadAssetAtPath<LevelLayout>(path);
            if (layout == null)
            {
                layout = SetupTools.Asset<LevelLayout>(path);
                LevelDefaults.FillTutorial(layout);
                EditorUtility.SetDirty(layout);
            }
            return layout;
        }
    }

    /// <summary>The three levels after the tutorial, easy first. Each is created from the design's stages if it is missing.</summary>
    public static LevelSettings[] Levels => LevelDefaults.Levels();

    /// <summary>The dressing that all the levels share (see LevelDressing).</summary>
    public static LevelDressing Dressing => LevelDefaults.Dressing();

    /// <summary>The scene file of a level.</summary>
    public static string LevelScenePath(LevelSettings level)
    {
        return ScenesFolder + level.sceneName + ".unity";
    }

    /// <summary>
    /// Puts the tutorial and every level that has a scene file in the build's list of scenes. The tutorial is first,
    /// because the game opens with its main menu, and the levels' pause window goes back to scene 0.
    /// </summary>
    public static void PutScenesInTheBuild()
    {
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        foreach (LevelSettings level in Levels)
        {
            string path = LevelScenePath(level);
            if (File.Exists(path))
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }
        }
        // The ending comes last: the last level opens it.
        if (File.Exists(EndingBuilder.ScenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(EndingBuilder.ScenePath, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    /// <summary>The paths of all the scenes in the build, in order.</summary>
    public static string[] ScenesInTheBuild()
    {
        var paths = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            paths.Add(scene.path);
        }
        return paths.ToArray();
    }

    // The tunnel's own surfaces: earth on the floor and concrete on the walls and the ceiling.
    public static Material EarthFloor => Surface("Earth", "Earth", EarthTint, EarthSmoothness);
    public static Material ConcreteWall => Surface("Concrete", "Concrete", ConcreteTint, ConcreteSmoothness);

    /// <summary>The floor of one area, in that area's color. The kinds of floors have the names of their textures.</summary>
    public static Material ZoneFloor(Zone zone, Color tint, FloorKind kind = FloorKind.Earth)
    {
        return Surface("Floor" + zone, kind.ToString(), tint, kind == FloorKind.Earth ? EarthSmoothness : ConcreteSmoothness);
    }

    /// <summary>The concrete walls and ceiling of one area, in that area's color.</summary>
    public static Material ZoneWall(Zone zone, Color tint)
    {
        return Surface("Wall" + zone, "Concrete", tint, ConcreteSmoothness);
    }

    /// <summary>The earth of the tunnel the hero digs, in the color of one layer (0 is the first, the sand).</summary>
    public static Material EarthLayer(int layer, Color tint)
    {
        return Surface("EarthLayer" + layer, "Earth", tint, EarthSmoothness);
    }

    /// <summary>
    /// The frozen days, as in the design document: five days on the mattress, one action a day, and the hope goes from 15 to 30.
    /// </summary>
    public static FrozenDaysPlan FrozenDays
    {
        get
        {
            const string path = "Assets/Data/FrozenDays.asset";
            FrozenDaysPlan plan = AssetDatabase.LoadAssetAtPath<FrozenDaysPlan>(path);
            if (plan != null)
            {
                return plan;
            }
            plan = SetupTools.Asset<FrozenDaysPlan>(path);
            plan.days.Add(new FrozenDay
            {
                title = "Day 1",
                whatHappens = "A mattress. A rope on my leg.\nSteps come close, and go away.",
                hopeChangeByItself = HopeLostToFear,
                reasonByItself = "laughter behind the door",
                action = "close your eyes",
                thoughtAfterAction = "They are laughing. I shut my eyes.",
                thoughtWhenTryingToWalk = "No. Not now.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 2",
                whatHappens = "The door opens. A tray on the floor:\nhalf a pita, a small bottle of salty water.",
                action = "eat and drink",
                hopeChangeFromAction = HopeFromFrozenDayAction,
                reasonFromAction = "food and water",
                thoughtAfterAction = "They hear everything.",
                thoughtWhenTryingToWalk = "They hear everything.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 3",
                whatHappens = "The tray again. The water is salty,\nand my throat still burns.",
                action = "eat, and scratch a line on the wall",
                hopeChangeFromAction = HopeFromFrozenDayAction,
                reasonFromAction = "food and water",
                thoughtAfterAction = "One line on the wall, next to theirs.\nSomeone counted here before me.",
                thoughtWhenTryingToWalk = "I can't.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 4",
                whatHappens = "The tray. A guard walks by in the corridor.",
                action = "eat, and listen",
                hopeChangeFromAction = HopeFromFrozenDayAction,
                reasonFromAction = "food and water",
                thoughtAfterAction = "One... two... three...\nHe walks around, and he always comes back.",
                thoughtWhenTryingToWalk = "Maybe. A little more.",
            });
            plan.days.Add(new FrozenDay
            {
                title = "Day 5",
                subtitle = "T H E   P I T",
                whatHappens = "No tray today. My mouth is dry.\nThe rope on my leg is loose.",
                action = "look at the bracelet",
                hopeChangeFromAction = HopeFromFrozenDayAction,
                reasonFromAction = "the bracelet from the festival",
                thoughtAfterAction = "If I don't move today, I will never move.",
                thoughtWhenTryingToWalk = "",
            });
            EditorUtility.SetDirty(plan);
            return plan;
        }
    }

    /// <summary>
    /// The opening film, part by part, as in the design document ("the opening, second by second"):
    /// the party before sunrise, the sunrise and the bracelet, the moment everything stops, the attack, the fall, and the dark.
    /// </summary>
    public static OpeningTimeline Opening
    {
        get
        {
            const string path = "Assets/Data/OpeningTimeline.asset";
            OpeningTimeline timeline = AssetDatabase.LoadAssetAtPath<OpeningTimeline>(path);
            if (timeline != null)
            {
                return timeline;
            }
            timeline = SetupTools.Asset<OpeningTimeline>(path);
            AudioClip heartbeat = Sound("Heartbeat");
            AudioClip breathing = Sound("Breathing");

            var black = new OpeningLook();
            var night = new OpeningLook
            {
                skyTop = NightSkyTop,
                skyBottom = NightSkyBottom,
                dance = 1f,
                beams = 1f,
                edges = NightEdges,
            };
            var dawn = new OpeningLook
            {
                skyTop = DawnSkyTop,
                skyBottom = DawnSkyBottom,
                sun = DawnSun,
                dance = 1f,
                beams = DawnBeams,
                edges = DawnEdges,
            };
            var sunrise = new OpeningLook
            {
                skyTop = SunriseSkyTop,
                skyBottom = SunriseSkyBottom,
                sun = 1f,
                dance = 1f,
                beams = SunriseBeams,
                bracelet = 1f,
                edges = SunriseEdges,
            };
            var attack = new OpeningLook
            {
                skyTop = AttackSkyTop,
                skyBottom = AttackSkyBottom,
                sun = 1f,
                panic = 1f,
                rockets = 1f,
                smoke = AttackSmoke,
                shake = AttackShake,
                edges = AttackEdges,
            };
            var falling = new OpeningLook
            {
                skyTop = FallingSkyTop,
                skyBottom = FallingSkyBottom,
                sun = 1f,
                panic = 1f,
                rockets = FallingRockets,
                smoke = FallingSmoke,
                fall = 1f,
                shake = FallingShake,
                edges = FallingEdges,
            };
            var taken = new OpeningLook
            {
                skyTop = TakenSkyTop,
                skyBottom = TakenSkyBottom,
                sun = 1f,
                panic = 1f,
                smoke = 1f,
                fall = 1f,
                hands = 1f,
                shake = 1f,
                edges = 1f,
            };
            var dark = new OpeningLook { fall = 1f, hands = 1f, edges = 1f, panic = 1f, smoke = 1f };

            timeline.beats.Add(Beat("Headphones", HeadphonesStart, "Play with headphones, in the dark.", black, HeadphonesChangeSpeed, NoMusic, null));
            timeline.beats.Add(Beat("The party", PartyStart, "", night, PartyChangeSpeed, PartyMusic, null));
            timeline.beats.Add(Beat("Dawn", DawnStart, "", dawn, DawnChangeSpeed, DawnMusic, null));
            timeline.beats.Add(Beat("Sunrise and the bracelet", SunriseStart, "", sunrise, SunriseChangeSpeed, SunriseMusic, null));
            OpeningBeat stop = Beat("Everything stops", StopStart, "", sunrise, StopChangeSpeed, NoMusic, null);
            stop.freeze = true;
            timeline.beats.Add(stop);
            timeline.beats.Add(Beat("The attack", AttackStart, "", attack, AttackChangeSpeed, NoMusic, heartbeat));
            timeline.beats.Add(Beat("He falls", FallStart, "", falling, FallChangeSpeed, NoMusic, breathing));
            timeline.beats.Add(Beat("Taken", TakenStart, "", taken, TakenChangeSpeed, NoMusic, breathing));
            timeline.beats.Add(Beat("Black", BlackStart, "", dark, BlackChangeSpeed, NoMusic, breathing));
            timeline.beats.Add(Beat("The date", DateStart, "The seventh of October.", dark, DateChangeSpeed, NoMusic, null));
            timeline.totalSeconds = OpeningSeconds;
            EditorUtility.SetDirty(timeline);
            return timeline;
        }
    }

    private static OpeningBeat Beat(string name, float start, string caption, OpeningLook look, float changeSpeed, float music, AudioClip loop)
    {
        return new OpeningBeat
        {
            name = name,
            startSecond = start,
            caption = caption,
            look = look,
            changeSpeed = changeSpeed,
            musicVolume = music,
            loopingSound = loop,
        };
    }

    /// <summary>
    /// A material with one of the painted textures (see TextureFactory) and its normal map.
    /// Smoothness says how shiny it is (0 is chalk, 1 is a mirror).
    /// </summary>
    public static Material Surface(string name, string textureName, Color tint, float smoothness)
    {
        Material material = Material(name, SurfaceShader, tint);
        material.mainTexture = SetupTools.Load<Texture2D>(TextureFactory.Folder + textureName + ".png");
        material.SetTexture(NormalMapProperty, SetupTools.Load<Texture2D>(TextureFactory.Folder + textureName + "_Normal.png"));
        material.EnableKeyword(NormalMapKeyword); // Without the keyword the shader ignores the normal map.
        material.SetFloat(SmoothnessProperty, smoothness);
        return material;
    }

    /// <summary>A plain material that what is behind it is seen through, like water. Opacity goes from 0 (clear glass) to 1.</summary>
    public static Material SeeThrough(string name, Color color, float opacity)
    {
        Material material = Plain(name, color);
        material.SetFloat("_Opacity", opacity);
        material.SetFloat("_FromIt", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat("_FromBehind", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_HidesBehind", 0f);
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return material;
    }

    /// <summary>
    /// A see-through material that adds its light to what is behind it and ignores the scene's lights.
    /// For the glow around a bulb and the beam of the flashlight. It also uses the color of every corner of the mesh,
    /// so a beam can fade out along its length.
    /// </summary>
    public static Material Additive(string name, Texture texture, Color color)
    {
        Material material = Material(name, ParticleShader, color);
        material.mainTexture = texture;
        // The same settings the Inspector makes when Surface Type is Transparent and Blending Mode is Additive.
        material.SetFloat(SurfaceTypeProperty, TransparentSurface);
        material.SetFloat(BlendModeProperty, AdditiveBlend);
        material.SetFloat(SourceBlendProperty, (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat(DestinationBlendProperty, (float)UnityEngine.Rendering.BlendMode.One);
        material.SetFloat(DepthWriteProperty, SwitchedOff);
        material.SetFloat(CullProperty, SwitchedOff);
        material.EnableKeyword(TransparentKeyword);
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return material;
    }

    /// <summary>
    /// A material for a picture with transparent parts (the marks scratched on the wall): the lights light it up,
    /// and the pixels that are more see-through than the cutoff are not drawn at all.
    /// </summary>
    public static Material Decal(string name, string textureName)
    {
        Material material = Material(name, LitShader, Color.white);
        material.mainTexture = SetupTools.Load<Texture2D>(TextureFactory.Folder + textureName + ".png");
        material.SetFloat(AlphaClipProperty, SwitchedOn);
        material.SetFloat(AlphaCutoffProperty, DecalAlphaCutoff);
        material.EnableKeyword(AlphaTestKeyword);
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        return material;
    }

    /// <summary>
    /// A material for old blood and other soft marks on a wall: the lights light it up, and its edges fade into the wall.
    /// </summary>
    public static Material SoftDecal(string name, string texturePath, Color tint)
    {
        Material material = Material(name, LitShader, tint);
        material.mainTexture = SetupTools.Load<Texture2D>(texturePath);
        // The same settings the Inspector makes when Surface Type is Transparent and Blending Mode is Alpha.
        material.SetFloat(SurfaceTypeProperty, TransparentSurface);
        material.SetFloat(SourceBlendProperty, (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat(DestinationBlendProperty, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat(DepthWriteProperty, SwitchedOff);
        // A shine that stays where the picture is empty would show the whole sheet on the wall.
        material.SetFloat(KeepsShineProperty, SwitchedOff);
        material.EnableKeyword(TransparentKeyword);
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return material;
    }

    /// <summary>
    /// A material for the letters of a verse, their dust, and the dark sheet behind them. order puts one over the other,
    /// and seenThroughWalls is for what is in the air: nothing covers it.
    /// </summary>
    public static Material VerseLight(string name, Texture texture, bool seenThroughWalls, int order)
    {
        Material material = Material(name, VerseShader, Color.white);
        material.mainTexture = texture;
        material.SetFloat(DepthTestProperty, (float)(seenThroughWalls ? UnityEngine.Rendering.CompareFunction.Always : UnityEngine.Rendering.CompareFunction.LessEqual));
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent + order;
        return material;
    }

    /// <summary>The verses that come with the prayers.</summary>
    public static VerseBook Verses => SetupTools.Load<VerseBook>("Assets/Data/VerseBook.asset");

    /// <summary>A picture for the screen, from any folder of the project.</summary>
    public static Sprite Picture(string path)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        return SetupTools.Load<Sprite>(path);
    }

    /// <summary>The picture of the soft round glow, as a texture: for a material, like the halo around a bulb.</summary>
    public static Texture2D GlowTexture => SetupTools.Load<Texture2D>(GlowTexturePath);

    /// <summary>A soft round glow, bright in the middle. The screens use it for lights, smoke and shades.</summary>
    public static Sprite GlowSprite => Resources.Load<Sprite>(GlowSpritePath);

    /// <summary>A picture that is dark at the edges of the screen and clear in the middle.</summary>
    public static Sprite VignetteSprite => Resources.Load<Sprite>(VignetteSpritePath);

    /// <summary>A plain material of one color that the lights light up.</summary>
    public static Material Plain(string name, Color color)
    {
        return Material(name, SurfaceShader, color);
    }

    /// <summary>A material that shines by itself and ignores the lights. For the arrow and the bottle.</summary>
    public static Material Glowing(string name, Color color)
    {
        return Material(name, UnlitShader, color);
    }

    /// <summary>A material for the hero's hands and the small things. The lamps of the rooms don't light it, and it has a weak light of its own.</summary>
    public static Material SmallThing(string name, Color color, Texture2D picture = null)
    {
        Material material = Material(name, SmallThingsShader, color);
        material.mainTexture = picture;
        return material;
    }

    private static Material Material(string name, string shader, Color color)
    {
        string path = MaterialsFolder + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Directory.CreateDirectory(MaterialsFolder);
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        if (material.shader.name != shader)
        {
            material.shader = Shader.Find(shader);
        }
        material.color = color;
        // Rough by default. Surface() sets its own value after this.
        if (material.HasProperty(SmoothnessProperty))
        {
            material.SetFloat(SmoothnessProperty, DefaultSmoothness);
        }
        EditorUtility.SetDirty(material);
        return material;
    }
}
