using NUnit.Framework;

/// <summary>Tests of the names that players may choose: the same rules as Unity's accounts.</summary>
public class PlayerNameRulesTests
{
    [TestCase("abc")]
    [TestCase("Omri")]
    [TestCase("player.1_a-b@c")]
    [TestCase("12345678901234567890")]
    public void AGoodNameHasNoProblem(string name)
    {
        Assert.AreEqual("", PlayerNameRules.Problem(name));
    }

    [TestCase("")]
    [TestCase("ab")]
    [TestCase("123456789012345678901")]
    public void ANameThatIsTooShortOrTooLongIsAProblem(string name)
    {
        Assert.AreNotEqual("", PlayerNameRules.Problem(name));
    }

    [TestCase("two words")]
    [TestCase("עמרי")]
    [TestCase("what?")]
    public void ANameWithOtherLettersIsAProblem(string name)
    {
        Assert.AreNotEqual("", PlayerNameRules.Problem(name));
    }
}
