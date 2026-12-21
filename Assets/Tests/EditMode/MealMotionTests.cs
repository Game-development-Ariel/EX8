using NUnit.Framework;

/// <summary>Tests of the movement of a meal.</summary>
public class MealMotionTests
{
    private const int Count = 3;

    [Test]
    public void TheHandGoesUpStaysAndGoesDown()
    {
        Assert.AreEqual(0f, MealMotion.Raised(0f));
        Assert.AreEqual(1f, MealMotion.Raised(0.5f));
        Assert.AreEqual(0f, MealMotion.Raised(1f), 0.001f);
    }

    [Test]
    public void AllTheMouthfulsAreTakenWhileTheHandIsAtTheMouth()
    {
        Assert.AreEqual(0, MealMotion.Mouthfuls(0f, Count));
        Assert.AreEqual(2, MealMotion.Mouthfuls(0.5f, Count));
        Assert.AreEqual(Count, MealMotion.Mouthfuls(0.8f, Count));
        Assert.AreEqual(1f, MealMotion.Raised(0.8f), "The hand is still up at the last mouthful.");
    }

    [Test]
    public void TheFoodGetsSmaller()
    {
        Assert.AreEqual(1f, MealMotion.SizeLeft(0, Count, 0.4f));
        Assert.AreEqual(0.4f, MealMotion.SizeLeft(Count, Count, 0.4f), 0.001f);
    }
}
