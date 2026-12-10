# NIM 3D

Trò chơi **Nim 3D** làm bằng Unity: hai bên lần lượt bốc những viên đá rune đặt trên một tảng đá, **ai bốc được viên cuối cùng thì thắng**. Chơi được hai người (PvP) hoặc đấu với máy (PvE) ở ba mức khó, có âm thanh và hiệu ứng, thống kê thắng / thua, hoàn tác nước đi, giao diện Anh / Việt.

Dự án làm cho niên luận cơ sở ngành, gồm phần luật chơi viết thuần C# (có kiểm thử riêng), phần giao diện dựng lúc chạy và âm thanh tổng hợp bằng công thức, không dùng tệp âm thanh nào.

| Menu | Chọn ván chơi |
|---|---|
| ![Menu](docs/images/menu.png) | ![Cài đặt ván](docs/images/setup.png) |

| Tuỳ chọn âm lượng | Thống kê |
|---|---|
| ![Tuỳ chọn](docs/images/options.png) | ![Thống kê](docs/images/stats.png) |

> Ảnh chụp bằng công cụ chụp trong Editor nên chữ và vài chi tiết có thể khác bản chạy thật.

## Lưu ý về tài nguyên

Repo này **chỉ chứa mã nguồn và cấu hình dự án**. Các tài nguyên 3D và hình ảnh (thư mục `Textures` và `Models`, trừ prefab `Rune_Final`) không được đưa lên vì đến từ nguồn bên thứ ba (thư viện Fab, texture Poliigon, model cây, khung giao diện) mà giấy phép thường không cho phát tán tệp gốc. Vì vậy khi mở bằng Unity, scene sẽ thiếu mô hình, texture và khung giao diện (hiện màu hồng hoặc trống), nhưng **toàn bộ mã vẫn biên dịch được**. Muốn có bản đầy đủ, hãy tự thay bằng tài nguyên của bạn và gán lại vật liệu.

## Luật chơi

- Trên bàn có một đống đá (10 đến 70 viên, sinh ngẫu nhiên hoặc do bạn chọn).
- Mỗi lượt bốc từ 1 đến **N** viên, với N là 3, 4, 5 hoặc ngẫu nhiên từ 3 đến 5 (chọn ở màn Cài đặt).
- Bấm **CHỐT LƯỢT** (hoặc phím **Enter**) để xác nhận. Ai lấy viên cuối cùng thì thắng.

Mẹo: nếu số đá còn lại chia hết cho (N + 1) thì người sắp đi đang ở **thế thua**. Nước đi tốt nhất là đưa số đá về một bội của (N + 1), tức là bốc `số đá mod (N + 1)` viên.

## Tính năng

- Hai chế độ: **PvP** (hai người cùng máy) và **PvE** (đấu với máy).
- Máy có ba mức: **Dễ** (bốc ngẫu nhiên), **Trung bình** (khoảng 60% nước đi tối ưu) và **Khó** (luôn bốc tối ưu).
- Chọn **ai đi trước** (người chơi 1, người chơi 2 / máy, hoặc ngẫu nhiên) và **số đá ban đầu** (ngẫu nhiên hoặc 10, 15, 20, 25, 30, 40, 50). Ở PvE với số đá ngẫu nhiên, ván luôn được chọn để người chơi có cách thắng nếu chơi đúng, kể cả khi máy đi trước.
- **Gợi ý** 3 lần và **Hoàn tác** 3 lần mỗi ván (hoàn tác chỉ ở PvE). Hoàn tác trả lại cả nước của người chơi lẫn nước đáp trả của máy.
- **Âm thanh** tạo bằng công thức: chọn đá, bỏ chọn, bốc đá, bấm nút, gợi ý, thắng, thua và nhạc nền (24 giây, lặp liền mạch). Chỉ dùng sóng sin có bao hình, không có nhiễu trắng nên không bị rè.
- **Hiệu ứng**: đá bay lên, thu nhỏ rồi tan biến khi bị bốc; pháo giấy và chữ nhấp nhô ở màn thắng.
- **Tuỳ chọn**: thanh trượt âm lượng nhạc nền và âm thanh, được nhớ cho lần mở sau.
- **Thống kê** thắng / thua theo từng chế độ và mức khó, lưu lại giữa các lần chơi.
- **Tiếp tục** ván đang dở (lưu sau mỗi lượt), **Tạm dừng**, **Chơi lại**.
- Đổi ngôn ngữ **Anh / Việt** (được nhớ cho lần mở sau).
- Giao diện giữ tỉ lệ 16:9 trên mọi màn hình; **F11** bật / tắt toàn màn hình.

## Điều khiển

| Thao tác | Tác dụng |
|---|---|
| Chuột trái vào viên đá | Chọn / bỏ chọn (tối đa N viên) |
| CHỐT LƯỢT hoặc **Enter** | Xác nhận lượt |
| **Esc** | Tạm dừng / tiếp tục; nếu đang mở cửa sổ phụ (luật chơi, thống kê, tuỳ chọn) thì đóng cửa sổ đó trước |
| Space | Bật / tắt ngắm cảnh (chuột được khoá, di chuyển chuột để nhìn quanh) |
| F11 | Bật / tắt toàn màn hình |

## Thiết kế

- **`NimRules`** là C# thuần, không phụ thuộc Unity: xác định thế thua (`số đá % (N + 1) == 0`), nước đi tối ưu, nước đi của máy theo xác suất tối ưu (Dễ 0.0, Trung bình 0.6, Khó 1.0) và cách chọn số đá ban đầu để người đi trước ở thế thắng hoặc thua. Nhờ vậy luật được kiểm thử nhanh mà không cần mở scene.
- **Giao diện bổ sung dựng lúc chạy** (`ExtraUi`): nút Thống kê / Tuỳ chọn / Hoàn tác, ô chọn người đi trước và số đá, thanh trượt âm lượng đều được tạo bằng cách nhân bản các nút và panel có sẵn, nên không phải sửa scene.
- **Âm thanh** (`SoundSynth` + `AudioManager`): mỗi âm là một đoạn sóng sin có bao hình, bắt đầu và kết thúc ở biên độ gần 0 để không có tiếng tách; các bài test kiểm tra không NaN, không vượt biên độ và tín hiệu trơn.
- **Hoàn tác**: mỗi viên đá bị bốc chỉ được ẩn đi (`Take(destroyWhenDone: false)`) và có thể `Restore()`, nên trả lại được nước của cả hai bên.
- **Bắt chuột**: camera có `PhysicsRaycaster` nên không dùng được `IsPointerOverGameObject()`; thay vào đó dùng `RaycastAll` và chỉ xét kết quả của `GraphicRaycaster` để biết con trỏ có nằm trên giao diện hay không.
- **Lưu trữ** bằng `PlayerPrefs`: ván đang dở (`Save_*`), ngôn ngữ (`Lang`), thống kê (`Stats`, JSON), âm lượng (`Vol_Music`, `Vol_Sfx`).

## Chạy dự án

Yêu cầu: **Unity 6000.3.14f1** với Universal Render Pipeline 17.3.0 (xem `Packages/manifest.json`).

1. Clone repo, thêm tài nguyên 3D của bạn (xem phần Lưu ý về tài nguyên).
2. Mở thư mục bằng Unity Hub.
3. Mở scene `Assets/Scenes/SampleScene.unity` rồi bấm Play.

## Kiểm thử

Mở **Window > General > Test Runner**:

- **EditMode** (`Assets/Tests/EditMode`, 36 test): luật Nim (`NimRules`: thế thua, nước đi tối ưu, bot dễ / trung bình / khó, chọn số đá ban đầu theo người đi trước), thống kê (`GameStats`), bố cục giao diện (`UiAspectFit`) và âm thanh tổng hợp (`SoundSynth`).
- **PlayMode** (`Assets/Tests/PlayMode`, 22 test): chạy scene thật và kiểm tra luồng chơi: sinh đá, bốc đá, máy đáp trả, tiếp tục ván ở lượt máy, ngắm cảnh lúc máy đang đi, đổi ngôn ngữ, đường click thật vào viên đá, bố cục giao diện, hoàn tác, máy đi trước, phím Esc, ghi thống kê, âm lượng được lưu. Nhóm này cần scene đầy đủ tài nguyên.

Cả 58 test đều đạt khi chạy bằng Unity 6000.6.0f1 trên một bản sao của dự án có đủ tài nguyên. Chưa chạy trên đúng bản 6000.3.14f1.

Chạy bằng dòng lệnh:

```bash
Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults editmode.xml
Unity.exe -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults playmode.xml
```

## Cấu trúc

```
Assets/
  Scripts/          Mã trò chơi (assembly Nim.Runtime)
    NimRules.cs       Luật Nim và chiến thuật của máy (thuần C#)
    GameStats.cs      Thống kê thắng / thua (JSON trong PlayerPrefs)
    SoundSynth.cs     Tổng hợp âm thanh và nhạc nền bằng công thức
    AudioManager.cs   Phát âm thanh, âm lượng nhạc nền / hiệu ứng
    ExtraUi.cs        Dựng giao diện bổ sung lúc chạy
    UiAspectFit.cs    Giữ giao diện ở tỉ lệ 16:9
    ScreenModeToggle.cs  Phím F11 bật / tắt toàn màn hình
    GameManager.cs    Luồng ván chơi, giao diện, lưu / tải, ngôn ngữ
    PileManager.cs    Sinh và quản lý các viên đá
    RuneClicker.cs    Chuyển động, hiệu ứng chọn và tan biến của từng viên đá
    RuneFlicker.cs    Hiệu ứng nhấp nháy phát sáng
    CameraExploration.cs  Ngắm cảnh bằng camera
    ButtonHoverEffect.cs  Đổi màu chữ khi rê chuột vào nút
  Tests/            Kiểm thử EditMode và PlayMode
  Scenes/           SampleScene
  Materials/        Vật liệu
  Settings/         Cấu hình URP
docs/images/        Ảnh chụp giao diện
Packages/ ProjectSettings/   Cấu hình Unity
```

## Công nghệ

Unity 6000.3, C#, Universal Render Pipeline 17.3.0, uGUI, Unity Test Framework (EditMode và PlayMode).

## Giấy phép

Mã nguồn trong repo phát hành theo giấy phép MIT (xem `LICENSE`). Giấy phép này không áp dụng cho tài nguyên bên thứ ba, vốn không nằm trong repo.
