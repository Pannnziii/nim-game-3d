using UnityEngine;

public class CameraExploration : MonoBehaviour
{
    [Header("Cài đặt Góc nhìn")]
    public float lookSensitivity = 2.0f; // Độ nhạy chuột
    public float smoothSpeed = 5.0f;     // Tốc độ quay về bàn đá
    public Vector2 lookLimits = new Vector2(-60f, 60f); // Giới hạn nhìn lên/xuống

    [Header("Kết nối")]
    public GameManager gameManager;

    // Trạng thái (nguồn sự thật là GameManager.IsExploring để không lệch nhau)
    private bool isExploring = false;
    private Vector3 defaultPosition;
    private Quaternion defaultRotation;

    // Biến xoay chuột
    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        // Lưu lại vị trí ban đầu (lúc đang nhìn bàn đá)
        defaultPosition = transform.position;
        defaultRotation = transform.rotation;

        // Lấy góc xoay hiện tại để khi chuyển chế độ không bị giật
        rotationX = transform.localEulerAngles.x;
        rotationY = transform.localEulerAngles.y;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // 1. Nhấn Space để đổi chế độ (chỉ khi đang trong ván)
        if (Input.GetKeyDown(KeyCode.Space) && gameManager != null && gameManager.CanExplore)
        {
            gameManager.SetExplorationMode(!gameManager.IsExploring);
        }

        // 2. Đồng bộ với GameManager (ván kết thúc cũng tự thoát ngắm cảnh)
        bool wantExplore = gameManager != null && gameManager.IsExploring;
        if (wantExplore != isExploring) ApplyExploration(wantExplore);

        // 3. Xử lý Camera
        if (isExploring) HandleFreeLook();
        else ReturnToTable();
    }

    void ApplyExploration(bool exploring)
    {
        isExploring = exploring;

        if (isExploring)
        {
            // Bắt đầu khám phá: Khóa chuột vào giữa màn hình
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            // Cập nhật lại biến xoay theo góc hiện tại của camera (để mượt)
            Vector3 currentRot = transform.localEulerAngles;
            rotationX = currentRot.x;
            if (rotationX > 180) rotationX -= 360; // Chuẩn hóa góc âm
            rotationY = currentRot.y;
        }
        else
        {
            // Quay về chơi: Mở khóa chuột
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleFreeLook()
    {
        // Lấy input chuột
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, lookLimits.x, lookLimits.y);

        // Xoay Camera
        transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);
    }

    void ReturnToTable()
    {
        // Di chuyển mượt về vị trí gốc
        transform.position = Vector3.Lerp(transform.position, defaultPosition, Time.deltaTime * smoothSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, defaultRotation, Time.deltaTime * smoothSpeed);
    }
}
