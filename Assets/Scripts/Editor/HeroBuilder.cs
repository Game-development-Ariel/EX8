using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the hero that every scene shares: his body (a CharacterController), his eyes (the camera), walking and looking,
/// his hope and the weak light around him, his steps, going back to the start when caught, his hands (the action key), and standing still until he wakes up.
/// What only the tutorial needs (carrying the water) is added by the tutorial's builder.
/// </summary>
public static class HeroBuilder
{
    // The hero: 1.7 meters tall, with his eyes a little below the top of his head.
    private const float HeroHeight = 1.7f;
    private const float HeroRadius = 0.3f;
    private const float EyeHeight = 1.6f;
    private const float FieldOfView = 72f;
    private const float NearClip = 0.05f;
    private static readonly Color HeroLightColor = new Color(1f, 0.9f, 0.76f);

    // The weak light in a level. There the lamps light the rooms, so this light is weaker and warmer than in the dark of the tutorial.
    private static readonly Color LevelLightColor = new Color(1f, 0.851f, 0.69f).gamma;
    private const float LevelRangeWithNoHope = 2.6f;
    private const float LevelIntensityWithNoHope = 0.12f;
    private const float LevelRangeWithFullHope = 6.2f;
    private const float LevelIntensityWithFullHope = 0.57f;
    // Faster than one frame: in a level the light follows the hope at once.
    private const float AtOnce = 1000f;

    /// <summary>The name of the weak light around the hero, under his head. The dark of the tunnel he digs dims it.</summary>
    public const string WeakLightName = "Light Around Hero";

    /// <summary>Builds the hero standing at a place and facing a direction. The head is the camera, which other parts follow.</summary>
    public static GameObject Build(Vector3 place, Vector3 facing, out Transform head)
    {
        var hero = new GameObject("Hero");
        hero.transform.SetPositionAndRotation(place, Quaternion.LookRotation(facing));
        CharacterController controller = hero.AddComponent<CharacterController>();
        controller.height = HeroHeight;
        controller.radius = HeroRadius;
        // The object's position is at his feet, so the middle of the capsule is half his height up.
        controller.center = new Vector3(0f, HeroHeight * Proportions.Half, 0f);
        // The default (0.001) ignores any move shorter than a millimeter. On a very fast computer one frame's step
        // is shorter than that, and the hero would not move at all.
        controller.minMoveDistance = 0f;

        GameObject cameraObject = SetupTools.Child(hero.transform, "Head");
        cameraObject.tag = GameAssets.MainCameraTag;
        cameraObject.transform.localPosition = new Vector3(0f, EyeHeight, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = FieldOfView;
        camera.nearClipPlane = NearClip;
        camera.allowHDR = true; // Needed for colors brighter than white, which is what glows.
        cameraObject.AddComponent<AudioListener>();
        head = cameraObject.transform;

        FirstPersonMovement movement = hero.AddComponent<FirstPersonMovement>();
        MouseLook look = hero.AddComponent<MouseLook>();
        SetupTools.SetField(look, "head", head);
        Hope hope = hero.AddComponent<Hope>();

        HeadBob bob = cameraObject.AddComponent<HeadBob>();
        SetupTools.SetField(bob, "movement", movement);
        AudioSource stepsSource = hero.AddComponent<AudioSource>();
        stepsSource.playOnAwake = false;
        HeroSteps steps = hero.AddComponent<HeroSteps>();
        SetupTools.SetField(steps, "headBob", bob);
        SetupTools.SetArray(steps, "steps", new Object[]
        {
            GameAssets.Sound("Step1"), GameAssets.Sound("Step2"), GameAssets.Sound("Step3"), GameAssets.Sound("Step4"),
        });

        // The weak light around the hero. It has no shadows, so it never draws the hero's own shadow on the wall.
        Light light = SetupTools.Child(head, WeakLightName).AddComponent<Light>();
        light.type = LightType.Point;
        light.color = HeroLightColor;
        HopeLight hopeLight = hero.AddComponent<HopeLight>();
        SetupTools.SetField(hopeLight, "hope", hope);
        SetupTools.SetField(hopeLight, "lightAroundHero", light);

        SetupTools.SetField(hero.AddComponent<PlayerRespawn>(), "playerCaught", GameAssets.PlayerCaught);

        PlayerFreeze freeze = hero.AddComponent<PlayerFreeze>();
        // His hands: the action key uses the closest thing in front of him (a door, food, earth to dig).
        Interactor hands = hero.AddComponent<Interactor>();
        SetupTools.SetField(hands, "head", head);
        SetupTools.SetField(freeze, "movement", movement);
        SetupTools.SetField(freeze, "look", look);
        SetupTools.SetField(freeze, "mouse", hero.AddComponent<MouseCatcher>());
        UseHands(hero, hands);
        SetupTools.SetField(freeze, "heroAwake", GameAssets.HeroAwake);
        SetupTools.SetField(freeze, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(freeze, "heroRecovered", GameAssets.HeroRecovered);
        SetupTools.SetField(freeze, "levelWon", GameAssets.LevelWon);
        return hero;
    }

    /// <summary>Makes the weak light around him fit a level that has lamps.</summary>
    public static void WeakenTheLight(GameObject hero)
    {
        hero.transform.Find("Head/" + WeakLightName).GetComponent<Light>().color = LevelLightColor;
        HopeLight light = hero.GetComponent<HopeLight>();
        SetupTools.SetNumber(light, "rangeWithNoHope", LevelRangeWithNoHope);
        SetupTools.SetNumber(light, "intensityWithNoHope", LevelIntensityWithNoHope);
        SetupTools.SetNumber(light, "rangeWithFullHope", LevelRangeWithFullHope);
        SetupTools.SetNumber(light, "intensityWithFullHope", LevelIntensityWithFullHope);
        SetupTools.SetNumber(light, "followSpeed", AtOnce);
    }

    /// <summary>Tells his legs and the freezing which hands he has: the legs stand while the hands work, and the hands stop with the legs.</summary>
    public static void UseHands(GameObject hero, params Interactor[] hands)
    {
        SetupTools.SetArray(hero.GetComponent<PlayerFreeze>(), "hands", hands);
        SetupTools.SetArray(hero.GetComponent<FirstPersonMovement>(), "hands", hands);
    }

    /// <summary>
    /// Connects the hero to the things of the finished scene. It is called last, when everything is built:
    /// his hands get every thing that can be used, and the pictures and markers that follow his eyes get his camera.
    /// A thing with a key of its own (the blanket) is left out of what the action key uses.
    /// </summary>
    public static void ConnectToScene(GameObject hero, Transform head, Interactable forOtherHands = null)
    {
        var things = new List<Object>();
        // Root by root and child by child, so the list has the same order in every build.
        foreach (GameObject root in hero.scene.GetRootGameObjects())
        {
            things.AddRange(root.GetComponentsInChildren<Interactable>(true));
            foreach (Billboard picture in root.GetComponentsInChildren<Billboard>(true))
            {
                SetupTools.SetField(picture, "viewer", head);
            }
            foreach (TargetIndicator marker in root.GetComponentsInChildren<TargetIndicator>(true))
            {
                SetupTools.SetField(marker, "view", head.GetComponent<Camera>());
            }
        }
        things.Remove(forOtherHands);
        SetupTools.SetArray(hero.GetComponent<Interactor>(), "things", things.ToArray());
    }
}
