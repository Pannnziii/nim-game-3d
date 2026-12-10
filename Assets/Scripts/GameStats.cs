using System;
using UnityEngine;

/// <summary>Thong ke thang / thua, luu trong PlayerPrefs duoi dang JSON.</summary>
[Serializable]
public class GameStats
{
    public const string PrefKey = "Stats";

    public int pvpPlayer1Wins, pvpPlayer2Wins;
    public int easyWins, easyLosses;
    public int mediumWins, mediumLosses;
    public int hardWins, hardLosses;

    public int TotalGames =>
        pvpPlayer1Wins + pvpPlayer2Wins + easyWins + easyLosses + mediumWins + mediumLosses + hardWins + hardLosses;

    public void RecordPvp(bool player1Won)
    {
        if (player1Won) pvpPlayer1Wins++; else pvpPlayer2Wins++;
    }

    public void RecordPve(AIDifficulty difficulty, bool playerWon)
    {
        switch (difficulty)
        {
            case AIDifficulty.Easy:   if (playerWon) easyWins++;   else easyLosses++;   break;
            case AIDifficulty.Medium: if (playerWon) mediumWins++; else mediumLosses++; break;
            default:                  if (playerWon) hardWins++;   else hardLosses++;   break;
        }
    }

    public string ToJson() => JsonUtility.ToJson(this);

    public static GameStats FromJson(string json)
    {
        if (string.IsNullOrEmpty(json)) return new GameStats();
        try { return JsonUtility.FromJson<GameStats>(json) ?? new GameStats(); }
        catch (ArgumentException) { return new GameStats(); }
    }

    public static GameStats Load() => FromJson(PlayerPrefs.GetString(PrefKey, ""));

    public void Save()
    {
        PlayerPrefs.SetString(PrefKey, ToJson());
        PlayerPrefs.Save();
    }
}
