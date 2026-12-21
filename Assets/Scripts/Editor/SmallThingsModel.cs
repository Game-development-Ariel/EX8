using UnityEngine;

/// <summary>
/// The model of the hero's hands and of the small things: what he holds, what lies in the tunnel, the box, the blanket, the stones and the lever.
/// The file was made from the map simulation, so every shape is the same as there. Here every part of it is found by its name,
/// and gets the materials of the game. The colors and the light of the materials are the simulation's.
/// </summary>
public static class SmallThingsModel
{
    private const string ModelPath = "Assets/Models/HeroHands.dae";
    private const string PicturesFolder = "Assets/Textures/Things/";
    private const string GlowProperty = "_Glow";
    private const string ShineProperty = "_Shine";
    private const string LookOfCornersProperty = "_LookOfCorners";
    private const string ShineColorProperty = "_ShineColor";

    // ---- how much of its own color every material shines in the dark. What is painted has it in the model, corner by corner
    private const float SkinGlow = 0.2f;
    private const float GlassGlow = 0.5f;
    private const float StonesGlow = 0.42f;
    private const float EarthGlow = 0.1f;
    private const float WoodGlow = 0.22f;
    private const float ClothGlow = 0.3f;
    private const float PlateGlow = 0.333f;
    private const float SackGlow = 0.416f;

    // ---- how narrow the shine is (the power of the formula). A low number is rough
    private const float SkinShines = 14f;
    private const float SmoothShines = 30f;
    private const float RoughShines = 8f;
    private const float SackShines = 2f;

    // ---- the colors, as amounts of light
    private static readonly Color SkinShineColor = new Color(0.11f, 0.082f, 0.071f);
    private static readonly Color ThingsShineColor = new Color(0.067f, 0.067f, 0.067f);
    private static readonly Color GlassColor = new Color(1f, 0.941f, 0.753f);
    private static readonly Color StonesColor = new Color(0.878f, 0.784f, 0.659f);
    private static readonly Color EarthColor = new Color(0.788f, 0.659f, 0.502f);
    private static readonly Color BoxColor = new Color(0.659f, 0.518f, 0.345f);
    private static readonly Color BlanketColor = new Color(0.553f, 0.584f, 0.647f);
    private static readonly Color CrateColor = new Color(0.604f, 0.463f, 0.314f);

    /// <summary>The front of the white sack after he wrote the word on it.</summary>
    public static Material WrittenSack => Pictured("WhiteSackWithWord", SackGlow, SackShines);

    /// <summary>A copy of one part of the model, with everything that is under it. Its own place in the model is kept.</summary>
    public static Transform Part(Transform parent, string name)
    {
        Transform part = SetupTools.Load<GameObject>(ModelPath).transform.Find(name);
        if (part == null)
        {
            Debug.LogError($"{ModelPath} has no part called {name}.");
            return SetupTools.Child(parent, name).transform;
        }
        Transform copy = Object.Instantiate(part.gameObject, parent, false).transform;
        copy.name = name;
        foreach (MeshRenderer renderer in copy.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.sharedMaterial = MaterialOf(renderer.sharedMaterial.name);
        }
        DigPropBuilder.NoShadows(copy);
        return copy;
    }

    /// <summary>The material of the game for a material of the model.</summary>
    private static Material MaterialOf(string name)
    {
        switch (name)
        {
            case "Skin":
                return Glowing(GameAssets.SmallThing("HeroSkinSoft", Color.white), SkinGlow, SkinShines, SkinShineColor);
            case "Glass":
                return Glowing(GameAssets.SmallThing("HeroBulbGlass", GlassColor.gamma), GlassGlow, SmoothShines, ThingsShineColor);
            case "Loose Stones":
                return Textured("HoleStones", "Earth", StonesColor, StonesGlow);
            case "Hole Earth":
                return Textured("HoleEarth", "Earth", EarthColor, EarthGlow);
            case "Wood":
                return Textured("FoodBoxWood", "Wood", BoxColor, WoodGlow);
            case "Blanket":
                return Textured("ShaftBlanket", "Cloth", BlanketColor, ClothGlow);
            case "Foot Crate":
                return Textured("BlanketCrate", "Wood", CrateColor, ClothGlow);
            case "Lever Plate":
                return Pictured("LeverPlate", PlateGlow, SmoothShines);
            case "White Sack":
                return Pictured("WhiteSackBlank", SackGlow, SackShines);
            default:
                Material painted = Glowing(GameAssets.SmallThing("SmallThings", Color.white), 0f, 0f, ThingsShineColor);
                painted.SetFloat(LookOfCornersProperty, 1f);
                return painted;
        }
    }

    private static Material Textured(string name, string picture, Color color, float glow)
    {
        Texture2D texture = SetupTools.Load<Texture2D>(TextureFactory.Folder + picture + ".png");
        return Glowing(GameAssets.SmallThing(name, color.gamma, texture), glow, RoughShines, ThingsShineColor);
    }

    /// <summary>A material whose picture was made only for it, and has its name.</summary>
    private static Material Pictured(string name, float glow, float shine)
    {
        return Glowing(GameAssets.SmallThing(name, Color.white, SetupTools.Load<Texture2D>(PicturesFolder + name + ".png")), glow, shine, ThingsShineColor);
    }

    private static Material Glowing(Material material, float glow, float shine, Color shineColor)
    {
        material.SetFloat(GlowProperty, glow);
        material.SetFloat(ShineProperty, shine);
        material.SetColor(ShineColorProperty, shineColor.gamma);
        return material;
    }
}
