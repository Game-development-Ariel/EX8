using System;
using UnityEngine;

/// <summary>
/// Moves the hero's head up and down a little while he walks, like a real walk, and says when a foot lands, or a hand when he crawls.
/// It sits on the head (the camera). The step sounds listen to StepLanded.
/// </summary>
public class HeadBob : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;

    [Tooltip("How far the head moves up and down from its middle, in meters")]
    [SerializeField] private float height = 0.025f;

    [Tooltip("How many meters he walks until the head is back where it was: up, down and up again")]
    [SerializeField] private float waveLength = 1.257f;

    [Tooltip("How many meters of walking one step is")]
    [SerializeField] private float stepLength = 0.74f;

    [Tooltip("How many meters of crawling are between one hand on the floor and the next")]
    [SerializeField] private float crawlStepLength = 0.55f;

    [Tooltip("With his eyes lower than this, in meters, he crawls")]
    [SerializeField] private float lowEyes = 0.95f;

    private float sinceLastStep;

    /// <summary>Raised every time a foot lands, or a hand when he crawls.</summary>
    public event Action StepLanded;

    /// <summary>The height of his eyes when he stands still, in meters. Crawling lowers it.</summary>
    public float RestHeight { get; set; }

    /// <summary>True while his eyes are low: he is on his hands and knees.</summary>
    public bool IsLow => RestHeight < lowEyes;

    /// <summary>How many meters he walked since the scene started. The head and the hands move by it, so they stop when he stops.</summary>
    public float Walked { get; private set; }

    private void Awake()
    {
        RestHeight = transform.localPosition.y;
    }

    private void Update()
    {
        if (movement.IsWalking)
        {
            float distance = movement.Speed * Time.deltaTime;
            Walked += distance;
            sinceLastStep += distance;
            float length = IsLow ? crawlStepLength : stepLength;
            if (sinceLastStep >= length)
            {
                sinceLastStep %= length;
                StepLanded?.Invoke();
            }
        }

        Vector3 position = transform.localPosition;
        position.y = RestHeight + Mathf.Sin(Walked / waveLength * Waves.FullTurn) * height;
        transform.localPosition = position;
    }
}
