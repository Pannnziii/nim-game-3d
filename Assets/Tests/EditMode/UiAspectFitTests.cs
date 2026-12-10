using NUnit.Framework;
using UnityEngine;

public class UiAspectFitTests
{
    const float Ref = 16f / 9f;

    [Test]
    public void SameAspect_FillsScreen()
    {
        UiAspectFit.ComputeAnchors(Ref, Ref, out var min, out var max);
        Assert.AreEqual(Vector2.zero, min);
        Assert.AreEqual(Vector2.one, max);
    }

    [Test]
    public void FourByThree_LeavesBarsAboveAndBelow()
    {
        UiAspectFit.ComputeAnchors(4f / 3f, Ref, out var min, out var max);
        Assert.AreEqual(0f, min.x); Assert.AreEqual(1f, max.x);
        Assert.AreEqual((1f - 0.75f) / 2f, min.y, 1e-4f);
        Assert.AreEqual((1f + 0.75f) / 2f, max.y, 1e-4f);
    }

    [Test]
    public void UltraWide_LeavesBarsOnTheSides()
    {
        UiAspectFit.ComputeAnchors(21f / 9f, Ref, out var min, out var max);
        Assert.AreEqual(0f, min.y); Assert.AreEqual(1f, max.y);
        Assert.AreEqual(1f, max.x - min.x + 0f, 0.3f);
        Assert.Less(max.x - min.x, 1f);
        // Vùng giữ đúng tỉ lệ 16:9 khi tính trên màn hình 21:9
        float screenW = 21f / 9f, screenH = 1f;
        Assert.AreEqual(Ref, (max.x - min.x) * screenW / ((max.y - min.y) * screenH), 1e-3f);
    }

    [TestCase(1.0f)] [TestCase(1.6f)] [TestCase(2.4f)] [TestCase(0.5f)]
    public void Result_AlwaysKeepsReferenceAspect_AndIsCentered(float aspect)
    {
        UiAspectFit.ComputeAnchors(aspect, Ref, out var min, out var max);
        float areaAspect = (max.x - min.x) * aspect / (max.y - min.y);
        Assert.AreEqual(Ref, areaAspect, 1e-3f);
        Assert.AreEqual(1f, min.x + max.x, 1e-4f);
        Assert.AreEqual(1f, min.y + max.y, 1e-4f);
    }

    [Test]
    public void InvalidAspect_FallsBackToFullScreen()
    {
        UiAspectFit.ComputeAnchors(0f, Ref, out var min, out var max);
        Assert.AreEqual(Vector2.zero, min);
        Assert.AreEqual(Vector2.one, max);
    }
}
