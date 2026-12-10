using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Kiem tra cac chuc nang bo sung: hoan tac, thong ke, phim tat, ai di truoc, am luong.
public class FeatureTests
{
    GameManager gm;

    static int Stones()
    {
        int n = 0;
        foreach (var r in Object.FindObjectsByType<RuneClicker>(FindObjectsSortMode.None)) if (!r.IsTaken) n++;
        return n;
    }

    [UnitySetUp]
    public IEnumerator Setup()
    {
        PlayerPrefs.DeleteAll();
        Time.timeScale = 1f;
        yield return SceneManager.LoadSceneAsync("SampleScene");
        yield return null;
        gm = Object.FindFirstObjectByType<GameManager>();
        Assert.IsNotNull(gm);
    }

    [TearDown]
    public void Teardown()
    {
        Time.timeScale = 1f;
        PlayerPrefs.DeleteAll();
    }

    IEnumerator Start(int mode, int difficulty = 0, int first = 0, int stonesChoice = 0)
    {
        gm.OnClickPlayFromMenu();
        gm.dropdownMode.value = mode;
        gm.dropdownDifficulty.value = difficulty;
        gm.dropdownMaxTake.value = 0;
        gm.Ui.dropdownFirst.value = first;
        gm.Ui.dropdownStones.value = stonesChoice;
        gm.OnClickStartNewGame();
        yield return new WaitForSeconds(6f);
    }

    [UnityTest]
    public IEnumerator ExtraUi_IsBuilt()
    {
        Assert.IsNotNull(gm.Ui.btnStats);
        Assert.IsNotNull(gm.Ui.btnOptions);
        Assert.IsNotNull(gm.Ui.btnUndo);
        Assert.IsNotNull(gm.Ui.sliderMusic);
        Assert.AreEqual(3, gm.dropdownDifficulty.options.Count, "thieu muc Trung binh");
        yield return null;
    }

    [UnityTest]
    public IEnumerator CustomStoneCount_IsRespected()
    {
        yield return Start(0, stonesChoice: 2);      // 15 vien
        Assert.AreEqual(ExtraUi.StoneChoices[2], Stones());
    }

    [UnityTest]
    public IEnumerator Undo_RestoresStonesAndTurn()
    {
        yield return Start(1, stonesChoice: 4);      // 25 vien, PvE
        int before = Stones();
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        // May dang nghi: chua duoc hoan tac
        yield return new WaitForSeconds(0.3f);
        Assert.IsFalse(gm.CanUndo, "Khong duoc hoan tac khi may dang di");
        yield return new WaitForSeconds(6f);           // may di xong
        Assert.Less(Stones(), before - 1);
        Assert.IsTrue(gm.CanUndo);
        gm.OnClickUndo();
        yield return null;
        Assert.AreEqual(before, Stones(), "Hoan tac phai tra lai ca da cua nguoi va may");
        Assert.IsFalse(gm.CanUndo, "Moi nuoc chi hoan tac mot lan");
    }

    [UnityTest]
    public IEnumerator Undo_IsLimitedToThreeUses()
    {
        yield return Start(1, stonesChoice: 7);      // 50 vien
        for (int i = 0; i < 3; i++)
        {
            gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
            gm.EndTurn();
            yield return new WaitForSeconds(6f);
            Assert.IsTrue(gm.CanUndo, $"lan {i + 1}");
            gm.OnClickUndo();
            yield return null;
        }
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        yield return new WaitForSeconds(6f);
        Assert.IsFalse(gm.CanUndo, "Qua 3 lan hoan tac");
    }

    [UnityTest]
    public IEnumerator Undo_NotAvailableInPvP()
    {
        yield return Start(0);
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        yield return null;
        Assert.IsFalse(gm.CanUndo);
    }

    [UnityTest]
    public IEnumerator BotFirst_BotMovesWithoutPlayerInput()
    {
        yield return Start(1, first: 1, stonesChoice: 4);   // may di truoc
        Assert.Less(Stones(), 25, "May chon di truoc nhung khong di");
    }

    [UnityTest]
    public IEnumerator Escape_TogglesPause()
    {
        yield return Start(0);
        gm.HandleEscape();
        Assert.AreEqual(0f, Time.timeScale, "Esc phai tam dung");
        gm.HandleEscape();
        Assert.AreEqual(1f, Time.timeScale, "Esc lan hai phai tiep tuc");
    }

    [UnityTest]
    public IEnumerator Escape_ClosesOptionsBeforePausing()
    {
        yield return Start(0);
        gm.Ui.panelOptions.SetActive(true);
        gm.HandleEscape();
        Assert.IsFalse(gm.Ui.panelOptions.activeSelf);
        Assert.AreEqual(1f, Time.timeScale, "Esc dong cua so truoc, chua tam dung");
    }

    [UnityTest]
    public IEnumerator Win_RecordsStats()
    {
        yield return Start(0);
        PlayerPrefs.SetInt("Save_Mode", 0);
        PlayerPrefs.SetInt("Save_MaxRule", 3);
        PlayerPrefs.SetInt("Save_Turn", 1);
        PlayerPrefs.SetInt("Save_RemainingStones", 1);
        gm.OnClickContinue();
        yield return new WaitForSeconds(4f);
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        yield return null;
        Assert.AreEqual(1, GameStats.Load().pvpPlayer1Wins);
        gm.OnClickStats();
        StringAssert.Contains("1", gm.Ui.txtStatsBody.text);
    }

    [UnityTest]
    public IEnumerator VolumeSliders_PersistToPrefs()
    {
        yield return null;
        gm.Ui.sliderMusic.value = 0.2f;
        gm.Ui.sliderSfx.value = 0.5f;
        Assert.AreEqual(0.2f, PlayerPrefs.GetFloat(AudioManager.KeyMusic), 0.001f);
        Assert.AreEqual(0.5f, PlayerPrefs.GetFloat(AudioManager.KeySfx), 0.001f);
        Assert.AreEqual(0.2f, gm.Audio.MusicVolume, 0.001f);
    }
}
