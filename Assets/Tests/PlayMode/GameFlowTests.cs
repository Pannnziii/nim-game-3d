using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Kiem tra luong choi that: nap SampleScene, dieu khien GameManager qua API public.
public class GameFlowTests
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
        Assert.IsNotNull(gm, "Khong tim thay GameManager trong scene");
    }

    [TearDown]
    public void Teardown()
    {
        Time.timeScale = 1f;
        PlayerPrefs.DeleteAll();
    }

    IEnumerator StartGame(int modeIndex)
    {
        gm.OnClickPlayFromMenu();
        gm.dropdownMode.value = modeIndex;      // 0 = PvP, 1 = PvE
        gm.dropdownMaxTake.value = 0;           // toi da 3
        gm.OnClickStartNewGame();
        yield return new WaitForSeconds(6f);    // doi da sinh xong
    }

    [UnityTest]
    public IEnumerator NewGame_SpawnsStones()
    {
        yield return StartGame(0);
        Assert.Greater(Stones(), 0, "Ván mới không sinh viên đá nào");
    }

    [UnityTest]
    public IEnumerator PvP_TakeStones_ReducesCountAndSwitchesTurn()
    {
        yield return StartGame(0);
        int before = Stones();
        var stone = Object.FindFirstObjectByType<RuneClicker>();
        gm.CheckStone(stone);
        gm.EndTurn();
        yield return null; yield return null;
        Assert.AreEqual(before - 1, Stones());
    }

    [UnityTest]
    public IEnumerator PvE_BotMovesAfterPlayer()
    {
        yield return StartGame(1);
        int before = Stones();
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        yield return new WaitForSeconds(6f);
        Assert.Less(Stones(), before - 1, "May khong di sau luot nguoi choi");
    }

    [UnityTest]
    public IEnumerator Continue_OnBotTurn_BotStillMoves()
    {
        yield return StartGame(1);
        PlayerPrefs.SetInt("Save_Mode", 1);
        PlayerPrefs.SetInt("Save_Diff", 1);
        PlayerPrefs.SetInt("Save_MaxRule", 3);
        PlayerPrefs.SetInt("Save_HintUsed", 0);
        PlayerPrefs.SetInt("Save_Turn", 0);          // den luot may
        PlayerPrefs.SetInt("Save_RemainingStones", 12);
        gm.OnClickContinue();
        yield return new WaitForSeconds(5f);
        int before = Stones();
        yield return new WaitForSeconds(5f);
        Assert.Less(Stones(), 12, "Tiep tuc van o luot may: may dung im, khong di");
    }

    [UnityTest]
    public IEnumerator Exploration_DuringBotTurn_BotMoveNotLost()
    {
        yield return StartGame(1);
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        yield return new WaitForSeconds(0.5f);       // may dang suy nghi
        int mid = Stones();
        gm.SetExplorationMode(true);                 // bam Space
        yield return new WaitForSeconds(5f);
        gm.SetExplorationMode(false);
        yield return new WaitForSeconds(1f);
        Assert.Less(Stones(), mid, "Bam Space luc may di lam mat nuoc di cua may");
    }

    [UnityTest]
    public IEnumerator LanguageToggle_OnEndScreen_KeepsWinnerName()
    {
        yield return StartGame(0);
        PlayerPrefs.SetInt("Save_Mode", 0);
        PlayerPrefs.SetInt("Save_MaxRule", 3);
        PlayerPrefs.SetInt("Save_Turn", 1);
        PlayerPrefs.SetInt("Save_RemainingStones", 1);
        gm.OnClickContinue();
        yield return new WaitForSeconds(4f);
        gm.CheckStone(Object.FindFirstObjectByType<RuneClicker>());
        gm.EndTurn();
        yield return null; yield return null;
        StringAssert.Contains("Player 1", gm.txtWinnerResult.text);
        gm.ToggleLanguage();
        yield return null;
        StringAssert.Contains("Người chơi 1", gm.txtWinnerResult.text, "Doi ngon ngu o man ket thuc lam mat ten nguoi thang");
    }

    [UnityTest]
    public IEnumerator LanguageToggle_WhilePaused_StaysPaused()
    {
        yield return StartGame(0);
        gm.TogglePauseState();
        Assert.AreEqual(0f, Time.timeScale);
        gm.ToggleLanguage();
        yield return null;
        Assert.AreEqual(0f, Time.timeScale, "Doi ngon ngu luc tam dung lam game tu chay lai");
    }
}
