using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Giữ các màn hình giao diện (menu, cài đặt, tạm dừng...) đúng tỉ lệ thiết kế 16:9 ở giữa màn hình,
/// thay vì kéo dãn theo cửa sổ. Phần thừa hai bên (hoặc trên dưới) để trống, thấy cảnh 3D phía sau.
/// Đặt trên Canvas; tác động lên các RectTransform con trực tiếp của Canvas.
/// </summary>
public class UiAspectFit : MonoBehaviour
{
    public float referenceWidth = 16f;
    public float referenceHeight = 9f;

    private RectTransform[] panels;
    private int lastW, lastH;

    void Awake()
    {
        var list = new List<RectTransform>();
        foreach (Transform child in transform)
            if (child is RectTransform r) list.Add(r);
        panels = list.ToArray();
    }

    /// <summary>Thêm một panel tạo lúc chạy game vào danh sách được giữ tỉ lệ.</summary>
    public void Register(RectTransform panel)
    {
        if (panels == null) Awake();
        var list = new List<RectTransform>(panels) { panel };
        panels = list.ToArray();
        if (lastH > 0) Apply(lastW / (float)lastH);
    }

    void OnEnable() { ApplyCurrent(); }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH) ApplyCurrent();
    }

    void ApplyCurrent()
    {
        lastW = Screen.width; lastH = Screen.height;
        if (lastH > 0) Apply(lastW / (float)lastH);
    }

    /// <summary>Đặt neo của mọi panel cho màn hình có tỉ lệ <paramref name="screenAspect"/> (rộng / cao).</summary>
    public void Apply(float screenAspect)
    {
        if (panels == null) Awake();
        ComputeAnchors(screenAspect, referenceWidth / referenceHeight, out Vector2 min, out Vector2 max);
        foreach (var p in panels)
        {
            if (p == null) continue;
            p.anchorMin = min;
            p.anchorMax = max;
        }
    }

    /// <summary>Vùng (theo toạ độ neo 0..1) lớn nhất có tỉ lệ <paramref name="refAspect"/> nằm gọn giữa màn hình.</summary>
    public static void ComputeAnchors(float screenAspect, float refAspect, out Vector2 min, out Vector2 max)
    {
        if (screenAspect <= 0f || refAspect <= 0f) { min = Vector2.zero; max = Vector2.one; return; }

        if (screenAspect > refAspect)        // màn hình rộng hơn: chừa hai bên
        {
            float w = refAspect / screenAspect;
            min = new Vector2((1f - w) * 0.5f, 0f);
            max = new Vector2((1f + w) * 0.5f, 1f);
        }
        else                                  // màn hình cao hơn: chừa trên dưới
        {
            float h = screenAspect / refAspect;
            min = new Vector2(0f, (1f - h) * 0.5f);
            max = new Vector2(1f, (1f + h) * 0.5f);
        }
    }
}
