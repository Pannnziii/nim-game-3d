using NUnit.Framework;
using UnityEngine;

public class GameStatsTests
{
    [SetUp] public void SetUp() { PlayerPrefs.DeleteKey(GameStats.PrefKey); }
    [TearDown] public void TearDown() { PlayerPrefs.DeleteKey(GameStats.PrefKey); }

    [Test]
    public void Record_CountsPerModeAndDifficulty()
    {
        var s = new GameStats();
        s.RecordPve(AIDifficulty.Easy, true);
        s.RecordPve(AIDifficulty.Easy, false);
        s.RecordPve(AIDifficulty.Medium, true);
        s.RecordPve(AIDifficulty.Hard, false);
        s.RecordPvp(true);
        s.RecordPvp(false);
        s.RecordPvp(false);
        Assert.AreEqual((1, 1), (s.easyWins, s.easyLosses));
        Assert.AreEqual((1, 0), (s.mediumWins, s.mediumLosses));
        Assert.AreEqual((0, 1), (s.hardWins, s.hardLosses));
        Assert.AreEqual((1, 2), (s.pvpPlayer1Wins, s.pvpPlayer2Wins));
        Assert.AreEqual(7, s.TotalGames);
    }

    [Test]
    public void SaveThenLoad_RoundTrips()
    {
        var s = new GameStats();
        s.RecordPve(AIDifficulty.Hard, true);
        s.RecordPvp(true);
        s.Save();
        var loaded = GameStats.Load();
        Assert.AreEqual(1, loaded.hardWins);
        Assert.AreEqual(1, loaded.pvpPlayer1Wins);
        Assert.AreEqual(2, loaded.TotalGames);
    }

    [TestCase("")]
    [TestCase("{{not json")]
    public void Load_BadOrEmptyData_GivesEmptyStats(string json)
    {
        PlayerPrefs.SetString(GameStats.PrefKey, json);
        Assert.AreEqual(0, GameStats.Load().TotalGames);
    }
}
