using UnityEngine;

/// <summary>Builds the message after a catch (CatchReport), in a level whose guards think and know what they saw.</summary>
public static class CatchReportBuilder
{
    public static void Build(LevelSettings level, GameObject game, LevelGame built)
    {
        if (level.guardPlan == null)
        {
            return;
        }
        CatchReport report = game.AddComponent<CatchReport>();
        SetupTools.SetField(report, "playerCaught", GameAssets.PlayerCaught);
        SetupTools.SetField(report, "lastCatch", game.GetComponent<LastCatch>());
        SetupTools.SetField(report, "carrier", built.Carrier);
        SetupTools.SetField(report, "stash", built.Stash);
        SetupTools.SetField(report, "cell", built.Cell);
        SetupTools.SetField(report, "way", built.Way);
        built.Thinkers.Add(report);
    }
}
