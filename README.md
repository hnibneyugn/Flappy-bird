# Flappy Bird — Unity 6

## Chơi trong Unity

1. Mở project bằng Unity **6000.6.0f1** hoặc phiên bản tương thích.
2. Mở `Assets/Scenes/Flappy Bird.unity` và bấm **Play**.
3. Bấm **CHƠI NGAY**, nhấn **Space**, click chuột hoặc chạm màn hình.
4. Mỗi lần vượt qua một cặp ống được một điểm. Chạm ống, mặt đất hoặc trần sẽ kết thúc vòng chơi.
5. Sau game over, bấm **CHƠI LẠI** hoặc nhấn Space để trở về màn hình bắt đầu. Chim đứng chờ; bấm **CHƠI NGAY** hoặc nhấn/chạm thêm lần nữa mới bắt đầu vòng tiếp theo. Kỷ lục được lưu bằng PlayerPrefs.

Scene lưu sẵn chim, nền, mặt đất, cặp ống, camera, UI và các component điều khiển. Khi chưa bấm Play, mở tab **Scene**, bật **2D** để bố trí như một scene Unity thông thường. HUD được tắt trong Edit Mode để không che phần bố trí; GameManager bật HUD khi chạy.

## Cấu trúc asset

Tài nguyên game nằm trong `Assets/Flappy Bird/`:

| Thư mục | Nội dung |
| --- | --- |
| `Scripts/` | `GameManager`, `BirdController`, `PipePair`, `PipeSpawner`, `GroundScroller`, `GameUI`, `GameAudio`, `PortraitCamera` |
| `Prefabs/` | `Bird`, `PipePair`, `Ground`, `HUD`, `GameAudio` |
| `Animations/` | Clip vỗ cánh `BirdFlap.anim`, Animator Controller `Bird.controller` |
| `Sprites/` | Sprite gốc; `Generated/` chứa ba frame chim, nền ban ngày và ống xanh |
| `Audio/` | Các clip vỗ cánh, qua ống và va chạm |
| `Editor/` | Công cụ dựng lại scene và kiểm tra gameplay, không đưa vào bản build |

`Assets/Scenes/Flappy Bird.unity` sử dụng các prefab này. Sprite, animation và âm thanh được tham chiếu trực tiếp, không nạp bằng đường dẫn Resources.

## Chỉnh trong Inspector

- **Bird prefab:** `BirdController` chỉnh lực vỗ cánh và trọng lực. Có `Rigidbody2D`, `CircleCollider2D`; đối tượng con `Visual` có SpriteRenderer và Animator. Mỗi lần bấm bay, chim ngẩng ngay +30°; khi không bấm tiếp, chim hạ dần xuống −30°. Trở về màn hình bắt đầu sẽ đặt góc về 0°.
- **PipePair prefab:** hai ống có BoxCollider2D, cùng Score Zone dạng trigger. `PipePair` chỉnh tốc độ và vị trí thu hồi ống.
- **Pipe Spawner trong scene:** chỉnh prefab, thời gian sinh ống, khoảng độ cao và vị trí sinh.
- **Ground prefab:** collider đứng yên, các tile hình ảnh cuộn bằng `GroundScroller` chỉ trong lúc chơi; màn hình bắt đầu và game over giữ nguyên mặt đất.
- **HUD prefab:** chỉnh Text, Button, màu sắc, kích thước và panel trong Canvas. Có thể bật prefab trong Edit Mode để xem trước UI.
- **GameAudio prefab:** gắn ba AudioClip và chỉnh AudioSource.
- **Game Manager:** các tham chiếu scene được gắn sẵn trong Inspector.

## Kiểm tra gameplay

Trong Play Mode, chọn **Tools → Flappy Bird → Check Gameplay (Play Mode)**. Có 36 kiểm tra, gồm gameplay/physics/asset, nút chơi lại, góc chim ±30°, mặt đất chỉ cuộn khi chơi và khung hình phủ kín ở các tỷ lệ 9:16, 1:1, 16:9. Kết quả xuất ra Console và `Temp/FlappyBirdGameplayCheck.txt`. Quá trình kiểm tra đặt lại vòng chơi và khôi phục kỷ lục ban đầu.

**Tools → Flappy Bird → Build Editable Scene** dựng lại scene và prefab mẫu; hãy lưu bản riêng nếu đã chỉnh bố cục hoặc prefab và muốn giữ các thay đổi đó. Bản scene trước lần chuyển cấu trúc đầu tiên được giữ trong `Backups/SampleScene.BeforeAssetRefactor.unity`.

## Build

Trong **File → Build Profiles**, chọn Windows hoặc nền tảng cần xuất, đảm bảo `Flappy Bird` có trong Scene List rồi bấm **Build**. Gameplay dùng Input System, hỗ trợ Space, chuột và cảm ứng. Camera phủ toàn bộ cửa sổ; nền và mặt đất tự điều chỉnh chiều ngang theo tỷ lệ màn hình.

## Unity package

Gói nộp bài: [Exports/FlappyBird.unitypackage](Exports/FlappyBird.unitypackage). Import vào project URP với Universal RP 17.6.0, Input System 1.20.0 và Unity UI 2.6.0 (hoặc phiên bản tương thích). Đặt Active Input Handling thành Input System Package (New) hoặc Both, rồi mở `Assets/Scenes/Flappy Bird.unity`.
