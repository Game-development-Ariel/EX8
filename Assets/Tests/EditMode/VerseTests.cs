using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>Tests of the verses: the book is complete, the order doesn't repeat, and every verse is cut into fair lines.</summary>
public class VerseTests
{
    private const string BookPath = "Assets/Data/VerseBook.asset";
    private const int VersesInBook = 50;
    private const int MostLines = 3;
    private const int Seed = 23;
    private const float NormalSpeed = 1f;

    [Test]
    public void TheBookHasFiftyDifferentVersesWithTheirPlaces()
    {
        var texts = new HashSet<string>();
        foreach (Verse verse in Book().verses)
        {
            Assert.IsFalse(verse.IsEmpty);
            Assert.IsNotEmpty(verse.source, verse.text);
            Assert.IsTrue(texts.Add(verse.text), "Twice in the book: " + verse.text);
        }
        Assert.AreEqual(VersesInBook, texts.Count);
        Assert.IsFalse(Book().lastPrayer.IsEmpty);
    }

    [Test]
    public void EveryVerseComesOnceBeforeAnyComesAgain()
    {
        var deck = new VerseDeck(new System.Random(Seed));
        var seen = new HashSet<int>();
        for (int i = 0; i < VersesInBook; i++)
        {
            Assert.IsTrue(seen.Add(deck.Next(VersesInBook)));
        }
        Assert.IsFalse(seen.Add(deck.Next(VersesInBook)), "After the last one they begin again.");
    }

    [Test]
    public void TheLinesOfAVerseHoldAllItsWordsInOrder()
    {
        foreach (Verse verse in Book().verses)
        {
            List<string> lines = verse.Lines();
            Assert.LessOrEqual(lines.Count, MostLines);
            Assert.AreEqual(verse.text, string.Join(" ", lines));
        }
    }

    [Test]
    public void TimeMovesAgainOnlyWhenEveryoneLetItGo()
    {
        object journal = new object();
        object pause = new object();
        GameTime.Stop(journal);
        GameTime.Stop(pause);
        GameTime.Go(journal);
        Assert.AreEqual(0f, Time.timeScale);
        GameTime.Go(pause);
        Assert.AreEqual(NormalSpeed, Time.timeScale);
        Assert.IsFalse(GameTime.IsStopped);
    }

    private static VerseBook Book()
    {
        return AssetDatabase.LoadAssetAtPath<VerseBook>(BookPath);
    }
}
