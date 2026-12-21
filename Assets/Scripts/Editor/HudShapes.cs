using System;
using UnityEngine;

/// <summary>
/// The shapes of the screen of the new days, by the numbers of the map simulation (index.html): the box with round corners,
/// the bar, the arrow over a goal, and the small boxes and the mark of the journal.
/// All but the arrow are white, so whoever uses them chooses the color.
/// </summary>
public static class HudShapes
{
    // Every point of a picture is measured in this many places to each side, so slanted and round edges are soft.
    private const int Samples = 4;

    // ---- the box: in pixels of the reference screen
    private const int BoxSide = 64;
    /// <summary>The radius of the round corners of a box, in pixels of the reference screen.</summary>
    public const float BoxRadius = 13f;
    private const int BoxBorder = 16;

    // ---- a bar: painted large, because it is long and thin
    private const int BarWidth = 548;
    private const int BarHeight = 22;

    // ---- the arrow: in pixels of the simulation's window. The picture has this many points in every pixel.
    private const int ArrowDetail = 4;
    private const int ArrowWidth = 26;
    private const int ArrowHeight = 17;
    private const int ArrowMargin = 6;
    // How deep the cut at the top of the arrow is, as a part of its height.
    private const float ArrowCut = 0.32f;
    private const float ShadowBelow = 1f;
    private const float ShadowBlur = 1f;
    private const float ShadowReach = 3f;
    private const float ShadowStep = 0.5f;
    private static readonly Color ArrowColor = new Color(0.965f, 0.886f, 0.478f);
    /// <summary>The size of the arrow's picture with its shadow, in pixels of the simulation's window.</summary>
    public static readonly Vector2 ArrowPictureSize = new Vector2(ArrowWidth + ArrowMargin * 2, ArrowHeight + ArrowMargin * 2);
    /// <summary>How far the arrow's tip is above the bottom of its picture, in the same pixels.</summary>
    public const float ArrowTip = ArrowMargin;

    // ---- the boxes and the mark of the journal
    private const int MarkSide = 64;
    private const float FrameLine = 9f;
    private const float FrameRadius = 14f;
    private const float MarkLine = 4.5f;
    private static readonly Vector2 MarkLeft = new Vector2(12f, 30f);
    private static readonly Vector2 MarkBottom = new Vector2(25f, 14f);
    private static readonly Vector2 MarkRight = new Vector2(52f, 52f);

    /// <summary>A box with round corners. It is sliced, so the corners keep their shape in every size.</summary>
    public static Sprite Box => White("RoundBox", BoxSide, BoxSide, Vector4.one * BoxBorder,
        place => IsInRoundBox(place, new Vector2(BoxSide, BoxSide), BoxRadius));

    public static Sprite Bar => White("RoundBar", BarWidth, BarHeight, Vector4.zero,
        place => IsInRoundBox(place, new Vector2(BarWidth, BarHeight), BarHeight * Proportions.Half));

    /// <summary>The empty box of a task in the journal.</summary>
    public static Sprite TaskBox => White("TaskBox", MarkSide, MarkSide, Vector4.zero, place => IsInFrame(place, FrameRadius));

    /// <summary>The empty circle of a task that is not a must.</summary>
    public static Sprite TaskCircle => White("TaskCircle", MarkSide, MarkSide, Vector4.zero, place => IsInFrame(place, MarkSide * Proportions.Half));

    /// <summary>The mark of a task that is done.</summary>
    public static Sprite DoneMark => White("DoneMark", MarkSide, MarkSide, Vector4.zero,
        place => IsNearLine(place, MarkLeft, MarkBottom) || IsNearLine(place, MarkBottom, MarkRight));

    /// <summary>The arrow over a goal: yellow, and with a soft shadow under it.</summary>
    public static Sprite Arrow => PicturePainter.Picture("GoalArrow", (int)ArrowPictureSize.x * ArrowDetail, (int)ArrowPictureSize.y * ArrowDetail, Vector4.zero, ArrowAt);

    private static Sprite White(string name, int width, int height, Vector4 border, Func<Vector2, bool> isInside)
    {
        return PicturePainter.Picture(name, width, height, border, (column, row) => new Color(1f, 1f, 1f, Covered(column, row, isInside)));
    }

    /// <summary>How much of one point of the picture is inside the shape, from 0 to 1.</summary>
    private static float Covered(int column, int row, Func<Vector2, bool> isInside)
    {
        int inside = 0;
        for (int i = 0; i < Samples * Samples; i++)
        {
            var place = new Vector2(column + (i % Samples + Proportions.Half) / Samples, row + (i / Samples + Proportions.Half) / Samples);
            inside += isInside(place) ? 1 : 0;
        }
        return (float)inside / (Samples * Samples);
    }

    private static bool IsInRoundBox(Vector2 place, Vector2 size, float radius)
    {
        // The closest place that is a radius away from all the sides. The corners are circles around it.
        var middle = new Vector2(Mathf.Clamp(place.x, radius, size.x - radius), Mathf.Clamp(place.y, radius, size.y - radius));
        return Vector2.Distance(place, middle) <= radius;
    }

    private static bool IsInFrame(Vector2 place, float radius)
    {
        Vector2 size = Vector2.one * MarkSide;
        Vector2 hole = size - Vector2.one * (FrameLine + FrameLine);
        return IsInRoundBox(place, size, radius) && !IsInRoundBox(place - Vector2.one * FrameLine, hole, radius - FrameLine);
    }

    private static bool IsNearLine(Vector2 place, Vector2 from, Vector2 to)
    {
        float along = Mathf.Clamp01(Vector2.Dot(place - from, to - from) / (to - from).sqrMagnitude);
        return Vector2.Distance(place, Vector2.Lerp(from, to, along)) <= MarkLine;
    }

    private static Color ArrowAt(int column, int row)
    {
        float arrow = Covered(column, row, place => IsInArrow(place / ArrowDetail));
        float shadow = ShadowAt(new Vector2(column + Proportions.Half, row + Proportions.Half) / ArrowDetail);
        // The shadow is black and under the arrow.
        float all = arrow + shadow * (1f - arrow);
        Color color = all > 0f ? ArrowColor * (arrow / all) : Color.black;
        color.a = all;
        return color;
    }

    private static float ShadowAt(Vector2 place)
    {
        float inside = 0f;
        float weights = 0f;
        for (float x = -ShadowReach; x <= ShadowReach; x += ShadowStep)
        {
            for (float y = -ShadowReach; y <= ShadowReach; y += ShadowStep)
            {
                float weight = Mathf.Exp(-(x * x + y * y) * Proportions.Half / (ShadowBlur * ShadowBlur));
                weights += weight;
                inside += IsInArrow(place + new Vector2(x, y + ShadowBelow)) ? weight : 0f;
            }
        }
        return inside / weights;
    }

    // A triangle that points down, with a smaller triangle cut out of its top.
    private static bool IsInArrow(Vector2 place)
    {
        float up = (place.y - ArrowMargin) / ArrowHeight;
        float fromMiddle = Mathf.Abs(place.x - ArrowMargin - ArrowWidth * Proportions.Half) / (ArrowWidth * Proportions.Half);
        return fromMiddle <= up && up <= 1f - ArrowCut * (1f - fromMiddle);
    }
}
