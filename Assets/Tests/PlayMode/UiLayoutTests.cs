using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class UiLayoutTests
{
    [UnityTest]
    public IEnumerator Panels_FollowScreenAspect_NotStretched()
    {
        PlayerPrefs.DeleteAll();
        yield return SceneManager.LoadSceneAsync("SampleScene");
        yield return null; yield return null;

        var fit = Object.FindFirstObjectByType<UiAspectFit>(FindObjectsInactive.Include);
        Assert.IsNotNull(fit, "Canvas thiếu UiAspectFit");
        var gm = Object.FindFirstObjectByType<GameManager>();

        UiAspectFit.ComputeAnchors(Screen.width / (float)Screen.height, 16f / 9f, out var min, out var max);
        foreach (var panel in new[] { gm.panelMainMenu, gm.panelSettings, gm.panelInGame, gm.panelEndGame, gm.panelPause, gm.panelTutorial })
        {
            var rt = (RectTransform)panel.transform;
            Assert.AreEqual(min.x, rt.anchorMin.x, 1e-4f, panel.name);
            Assert.AreEqual(min.y, rt.anchorMin.y, 1e-4f, panel.name);
            Assert.AreEqual(max.x, rt.anchorMax.x, 1e-4f, panel.name);
            Assert.AreEqual(max.y, rt.anchorMax.y, 1e-4f, panel.name);
        }
    }

    [UnityTest]
    public IEnumerator F11Toggle_IsInScene()
    {
        yield return SceneManager.LoadSceneAsync("SampleScene");
        yield return null;
        var t = Object.FindFirstObjectByType<ScreenModeToggle>();
        Assert.IsNotNull(t, "Scene thiếu ScreenModeToggle");
        Assert.AreEqual(KeyCode.F11, t.toggleKey);
    }
}
