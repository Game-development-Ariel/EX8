using NUnit.Framework;

/// <summary>Tests of what a guard was sent to do: what comes first, and what is not forgotten.</summary>
public class GuardErrandsTests
{
    private readonly GuardErrand repair = new GuardErrand { isAboutHero = false };
    private readonly GuardErrand search = new GuardErrand();
    private GuardErrands errands;
    private int repaired;
    private int searched;

    [SetUp]
    public void Free()
    {
        errands = new GuardErrands();
        repaired = 0;
        searched = 0;
    }

    [Test]
    public void AGuardWithNothingToDoHasNoErrand()
    {
        Assert.IsNull(errands.Current);
        Assert.IsNull(errands.Next());
    }

    [Test]
    public void TheHeroComesBeforeTheRepairAndTheRepairIsDoneLater()
    {
        errands.Add(repair, () => repaired++);

        Assert.IsTrue(errands.Add(search, () => searched++));
        Assert.AreEqual(search, errands.Current);
        errands.Next().Invoke();
        Assert.AreEqual(repair, errands.Current);
        errands.Next().Invoke();

        Assert.IsNull(errands.Current);
        Assert.AreEqual(1, searched);
        Assert.AreEqual(1, repaired);
    }

    [Test]
    public void ARepairWaitsForTheSearchThatAlreadyBegan()
    {
        errands.Add(search, null);

        Assert.IsFalse(errands.Add(repair, null));
        Assert.AreEqual(search, errands.Current);
        errands.Next();
        Assert.AreEqual(repair, errands.Current);
    }

    [Test]
    public void ANewErrandAboutTheHeroReplacesTheOldOne()
    {
        errands.Add(search, () => searched++);
        errands.Add(new GuardErrand(), null);

        Assert.IsNull(errands.Next());
        Assert.IsNull(errands.Current);
        Assert.AreEqual(0, searched);
    }
}
