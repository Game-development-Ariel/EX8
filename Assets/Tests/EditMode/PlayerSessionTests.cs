using System.Threading.Tasks;
using NUnit.Framework;

/// <summary>
/// Tests of signing up, signing in and saving, against a fake cloud: the progress comes back after a new sign in,
/// a guest saves nothing, and a problem with the connection never destroys a save.
/// </summary>
public class PlayerSessionTests
{
    private const string Name = "tester";

    private FakeAccount cloud;
    private PlayerSession session;

    [SetUp]
    public void NewCloud()
    {
        cloud = new FakeAccount();
        session = new PlayerSession(cloud);
    }

    [Test]
    public async Task TheProgressComesBackAfterSigningInAgain()
    {
        await session.SignUp(Name);
        session.Save.FinishStage(1);
        await session.SaveProgress();

        // A new session is like opening the game on another computer.
        var later = new PlayerSession(cloud);
        Assert.AreEqual(EntryResult.Entered, await later.SignIn(Name));
        Assert.AreEqual(2, later.Save.stagesDone);
        Assert.AreEqual(Name, later.Save.playerName);
    }

    [Test]
    public async Task ANameThatIsTakenCantSignUp()
    {
        await session.SignUp(Name);
        var other = new PlayerSession(cloud);
        Assert.AreEqual(EntryResult.NameTaken, await other.SignUp(Name));
        Assert.IsFalse(other.IsSignedIn);
        Assert.IsFalse(other.HasStarted);
    }

    [Test]
    public async Task ANameThatDoesNotExistCantSignIn()
    {
        Assert.AreEqual(EntryResult.NameUnknown, await session.SignIn(Name));
        Assert.IsFalse(session.IsSignedIn);
    }

    [Test]
    public async Task APlayerWhoseSaveCantBeReadDoesNotEnter()
    {
        await session.SignUp(Name);
        session.Save.FinishStage(2);
        await session.SaveProgress();

        cloud.CanLoad = false;
        var later = new PlayerSession(cloud);
        Assert.AreEqual(EntryResult.NoConnection, await later.SignIn(Name));
        Assert.IsFalse(later.IsSignedIn);
        await later.SaveProgress();

        cloud.CanLoad = true;
        await later.SignIn(Name);
        Assert.AreEqual(3, later.Save.stagesDone, "The real save should still be there.");
    }

    [Test]
    public async Task AGuestSavesNothing()
    {
        session.PlayAsGuest();
        session.Save.FinishStage(0);
        await session.SaveProgress();
        Assert.IsTrue(session.HasStarted);
        Assert.AreEqual(0, cloud.SavesSent);
    }

    [Test]
    public async Task ASaveThatFailedIsSentWithTheNextOne()
    {
        await session.SignUp(Name);
        cloud.IsConnected = false;
        session.Save.FinishStage(0);
        await session.SaveProgress();

        cloud.IsConnected = true;
        await session.SaveProgress();
        var later = new PlayerSession(cloud);
        await later.SignIn(Name);
        Assert.AreEqual(1, later.Save.stagesDone);
    }

    [Test]
    public async Task ChangesDuringASaveAreSentOnceAfterIt()
    {
        await session.SignUp(Name);
        int before = cloud.SavesSent;
        var slow = new TaskCompletionSource<bool>();
        cloud.Delay = slow.Task;

        Task first = session.SaveProgress();
        session.Save.FinishStage(0);
        _ = session.SaveProgress();
        session.Save.FinishStage(1);
        _ = session.SaveProgress();
        Assert.AreEqual(before + 1, cloud.SavesSent, "Only one save may be on its way.");

        slow.SetResult(true);
        await first;
        Assert.AreEqual(before + 2, cloud.SavesSent);
        var later = new PlayerSession(cloud);
        await later.SignIn(Name);
        Assert.AreEqual(2, later.Save.stagesDone);
    }

    [Test]
    public async Task TheNextPlayerStartsWithAnEmptySave()
    {
        await session.SignUp(Name);
        session.Save.FinishStage(1);
        await session.SaveProgress();
        await session.Leave();
        Assert.IsFalse(session.HasStarted);

        await session.SignUp("another");
        Assert.AreEqual(0, session.Save.stagesDone);
    }
}
