using UnityEngine;

/// <summary>F11 bật / tắt toàn màn hình. Khi thoát toàn màn hình thì quay lại kích thước cửa sổ trước đó.</summary>
public class ScreenModeToggle : MonoBehaviour
{
    public KeyCode toggleKey = KeyCode.F11;

    private int windowedWidth = 1280;
    private int windowedHeight = 720;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey)) Toggle();
    }

    public void Toggle()
    {
        if (Screen.fullScreen)
        {
            Screen.SetResolution(windowedWidth, windowedHeight, FullScreenMode.Windowed);
        }
        else
        {
            windowedWidth = Screen.width;
            windowedHeight = Screen.height;
            var display = Screen.mainWindowDisplayInfo;
            Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
        }
    }
}
