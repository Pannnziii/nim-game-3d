using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Kiểm tra đường click thật: từ điểm trên màn hình tới viên đá được chọn.
public class ClickPathTests
{
    GameManager gm;

    [UnitySetUp]
    public IEnumerator Setup()
    {
        PlayerPrefs.DeleteAll();
        Time.timeScale = 1f;
        yield return SceneManager.LoadSceneAsync("SampleScene");
        yield return null;
        gm = Object.FindFirstObjectByType<GameManager>();
        gm.OnClickPlayFromMenu();
        gm.dropdownMode.value = 0;
        gm.dropdownMaxTake.value = 0;
        gm.OnClickStartNewGame();
        yield return new WaitForSeconds(8f);
    }

    [TearDown]
    public void Teardown() { Time.timeScale = 1f; PlayerPrefs.DeleteAll(); }

    [Test]
    public void ClickOnVisibleStone_PicksAStone()
    {
        var cam = Camera.main;
        int visible = 0, picked = 0;
        foreach (var s in Object.FindObjectsByType<RuneClicker>(FindObjectsSortMode.None))
        {
            Vector3 sp = cam.WorldToScreenPoint(s.transform.position);
            if (sp.z <= 0 || sp.x < 0 || sp.y < 0 || sp.x > Screen.width || sp.y > Screen.height) continue;
            visible++;
            if (gm.PickStoneAt(sp) != null) picked++;
        }
        Assert.Greater(visible, 5, "Không có đủ viên đá trong khung hình để kiểm tra");
        Assert.AreEqual(visible, picked, "Có viên đá nhìn thấy nhưng click vào không chọn được");
    }

    [Test]
    public void ClickingAStonePoint_SelectsIt()
    {
        var cam = Camera.main;
        foreach (var s in Object.FindObjectsByType<RuneClicker>(FindObjectsSortMode.None))
        {
            Vector3 sp = cam.WorldToScreenPoint(s.transform.position);
            if (sp.z <= 0 || sp.x < 0 || sp.y < 0 || sp.x > Screen.width || sp.y > Screen.height) continue;
            var picked = gm.PickStoneAt(sp);
            Assert.IsNotNull(picked);
            gm.CheckStone(picked);
            Assert.IsTrue(picked.isSelected, "Click xong nhưng viên đá không được chọn");
            return;
        }
        Assert.Fail("Không có viên đá nào trong khung hình");
    }

    [Test]
    public void ClickOnConfirmButton_DoesNotPickStone()
    {
        var rt = (RectTransform)gm.btnConfirm.transform;
        Vector3[] c = new Vector3[4];
        rt.GetWorldCorners(c);
        Vector2 center = (c[0] + c[2]) * 0.5f;   // Canvas Overlay: toạ độ thế giới = toạ độ màn hình
        Assert.IsNull(gm.PickStoneAt(center), "Click vào nút giao diện không được xuyên xuống đá");
    }
}
