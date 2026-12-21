using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the light of the rooms' lamps, which is computed ahead for every corner of the tunnel.</summary>
public class RoomLightTests
{
    private const float Range = 8f;
    private const float Near = 1f;
    private const float Far = 5f;

    private static readonly RoomLight Lamp = new RoomLight(Vector3.zero, Color.white, 2f, Range);

    [Test]
    public void ItIsWeakerFarAwayAndNothingBehindItsRange()
    {
        Assert.Greater(Lamp.At(Vector3.right * Near).x, Lamp.At(Vector3.right * Far).x);
        Assert.Greater(Lamp.At(Vector3.right * Far).x, 0f);
        Assert.AreEqual(Vector3.zero, Lamp.At(Vector3.right * Range));
        Assert.AreEqual(Vector3.zero, Lamp.At(Vector3.right * (Range + Near)));
    }

    [Test]
    public void ASideThatIsTurnedAwayStillGetsALittle()
    {
        Vector3 place = Vector3.right * Near;
        float facing = Lamp.At(place, Vector3.left).x;
        float away = Lamp.At(place, Vector3.right).x;
        Assert.AreEqual(Lamp.At(place).x, facing, 0.0001f);
        Assert.Greater(away, 0f);
        Assert.Less(away, facing / 2f);
    }

    [Test]
    public void AWallStopsTheLight()
    {
        var layout = ScriptableObject.CreateInstance<LevelLayout>();
        layout.rows = new[] { "#####", "#.#.#", "#...#", "#####" };
        Vector3 left = layout.TileCenter(1, 1);
        Assert.IsFalse(RoomLights.IsClear(layout, left, layout.TileCenter(3, 1)), "The wall is between them.");
        Assert.IsTrue(RoomLights.IsClear(layout, left, layout.TileCenter(1, 2)));
        Object.DestroyImmediate(layout);
    }
}
