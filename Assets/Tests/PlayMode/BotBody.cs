using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The hands of a bot on the keyboard and the mouse. A bot says what it wants in this frame:
/// walk toward a place, use a thing at a place, or stand, and sometimes a tap on the lamp key or the eating key. Then Send presses the keys and moves the mouse.
/// The bot turns the hero only by moving the mouse, and walks only with the W key, like a player.
/// </summary>
public class BotBody
{
    // The mouse pixels the bot moves for every degree it wants to turn. The game turns a little more than a degree
    // for this many pixels, so the bot comes close to the wanted direction in one frame and never swings past it.
    private const float PixelsPerDegree = 6f;

    // The most the bot asks to turn in one frame, in degrees. A hand on a mouse is fast, but not endless.
    private const float MostDegreesPerFrame = 40f;

    // A smaller turn than this is not worth a mouse move, in degrees.
    private const float SmallestTurn = 0.5f;

    // The bot walks only when it faces the place to within this many degrees, so it does not walk into a wall while turning.
    private const float WalkAngle = 25f;

    // The bot presses the action key only when it faces the thing to within this many degrees.
    private const float UseAngle = 15f;

    // Closer than this to a place, in meters, there is no direction to turn to.
    private const float TooCloseToTurn = 0.05f;

    // Frames without the action key after a thing was used. The game wants a new press for the next thing.
    private const int FramesToLetGo = 2;

    // Slower than this, in meters per second, while the walk key is held means something is in the way.
    private const float BlockedSpeed = 0.2f;

    // The keys of the game: W walks forward, E uses the thing in front of the hero, F turns the lamp on and off, R eats.
    private const Key WalkKey = Key.W;
    private const Key UseKey = Key.E;
    private const Key LampKey = Key.F;
    private const Key EatKey = Key.R;

    /// <summary>What the bot wants to do in this frame.</summary>
    private enum Wish
    {
        Stand,
        Walk,
        Use,
        Look,
    }

    private readonly FakeInput input;
    private readonly Transform hero;
    private readonly FirstPersonMovement movement;

    private Wish wish = Wish.Stand;
    private Vector3 place;
    private Key heldKey = Key.None;
    private int letGoUntilFrame;
    private Key tapWanted = Key.None;
    private Key tappedKey = Key.None;

    public BotBody(FakeInput input, Transform hero)
    {
        this.input = input;
        this.hero = hero;
        movement = hero.GetComponent<FirstPersonMovement>();
    }

    /// <summary>The seconds in which the bot held the walk key and the hero did not move: a guard or a thing was in his way.</summary>
    public float SecondsBlocked { get; private set; }

    /// <summary>In this frame: turn to the place and walk to it.</summary>
    public void WalkToward(Vector3 point)
    {
        wish = Wish.Walk;
        place = point;
    }

    /// <summary>In this frame: turn to the place and hold the action key.</summary>
    public void UseToward(Vector3 point)
    {
        wish = Wish.Use;
        place = point;
    }

    /// <summary>In this frame: turn to the place, and hold no key.</summary>
    public void LookToward(Vector3 point)
    {
        wish = Wish.Look;
        place = point;
    }

    /// <summary>In this frame: hold no key.</summary>
    public void Stand()
    {
        wish = Wish.Stand;
    }

    /// <summary>Lets go of the action key for a moment, so the next press is a new press.</summary>
    public void LetGoOfUse()
    {
        letGoUntilFrame = Time.frameCount + FramesToLetGo;
    }

    /// <summary>Presses the lamp key for one frame: the lamp turns on, or off.</summary>
    public void TapLamp()
    {
        tapWanted = LampKey;
    }

    /// <summary>Presses the eating key for one frame.</summary>
    public void TapEat()
    {
        tapWanted = EatKey;
    }

    /// <summary>Sends this frame's wish to the keyboard and the mouse. Called once at the end of the bot's frame.</summary>
    public void Send()
    {
        float turn = wish == Wish.Stand ? 0f : DegreesTo(place);
        if (Mathf.Abs(turn) > SmallestTurn)
        {
            input.MoveMouse(Mathf.Clamp(turn, -MostDegreesPerFrame, MostDegreesPerFrame) * PixelsPerDegree);
        }
        Key key = Key.None;
        if (wish == Wish.Walk && Mathf.Abs(turn) <= WalkAngle)
        {
            key = WalkKey;
        }
        if (wish == Wish.Use && Mathf.Abs(turn) <= UseAngle && Time.frameCount >= letGoUntilFrame)
        {
            key = UseKey;
        }
        // A tap is one frame down and then up again, so the game sees a new press every time.
        Key tap = tapWanted == tappedKey ? Key.None : tapWanted;
        tapWanted = Key.None;
        Press(key, tap);
        if (heldKey == WalkKey && movement.enabled && movement.Speed < BlockedSpeed)
        {
            SecondsBlocked += Time.deltaTime;
        }
    }

    /// <summary>The turn from where the hero faces to the place, in degrees. Positive is to the right.</summary>
    private float DegreesTo(Vector3 point)
    {
        Vector3 toPoint = point - hero.position;
        toPoint.y = 0f;
        if (toPoint.magnitude < TooCloseToTurn)
        {
            return 0f;
        }
        return Vector3.SignedAngle(hero.forward, toPoint, Vector3.up);
    }

    private void Press(Key key, Key tap)
    {
        if (key == heldKey && tap == tappedKey)
        {
            return;
        }
        heldKey = key;
        tappedKey = tap;
        var keys = new List<Key>();
        if (key != Key.None)
        {
            keys.Add(key);
        }
        if (tap != Key.None)
        {
            keys.Add(tap);
        }
        input.Hold(keys.ToArray());
    }
}
