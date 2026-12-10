using System.Collections;
using UnityEngine;

// Hiệu ứng chọn / bay của một viên đá. Việc bắt click do GameManager xử lý tập trung.
public class RuneClicker : MonoBehaviour
{
    [Header("Cài đặt Chuyển động")]
    public float floatHeight = 0.5f;   // Độ cao bay lơ lửng
    public float moveSpeed = 5f;       // Tốc độ bay lên
    public float bobSpeed = 2.0f;      // Tốc độ nhấp nhô
    public float bobAmount = 0.1f;     // Biên độ nhấp nhô

    [Header("Cài đặt Màu sắc")]
    [ColorUsage(true, true)]
    public Color selectedColor = new Color(1f, 0.2f, 0f) * 3f; // Màu khi chọn

    private RuneFlicker flickerScript;
    private Collider myCollider;
    private Coroutine dissolve;
    private Vector3 baseScale = Vector3.one;

    private Vector3 defaultPosition;
    private Vector3 baseSelectedPosition;
    private bool isReady = false;

    [HideInInspector]
    public bool isSelected = false;

    /// <summary>Đã bị lấy khỏi bàn (đang tan biến hoặc đã ẩn): không còn được tính là đá còn lại.</summary>
    public bool IsTaken { get; private set; }

    void Awake()
    {
        flickerScript = GetComponent<RuneFlicker>();
        myCollider = GetComponent<Collider>();
    }

    // Hàm này được PileManager gọi để bắt đầu bay
    public void Initialize(Vector3 targetPosOnTable)
    {
        defaultPosition = targetPosOnTable;
        baseSelectedPosition = defaultPosition + Vector3.up * floatHeight;
        baseScale = transform.localScale;
        isReady = true; // Kích hoạt bay
    }

    void Update()
    {
        // Nếu chưa được kích hoạt thì nằm im
        if (!isReady || IsTaken) return;

        Vector3 targetPos;
        if (isSelected)
        {
            // Khi được chọn: Bay cao hơn + Nhấp nhô
            float bobbing = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            targetPos = baseSelectedPosition + Vector3.up * bobbing;
        }
        else
        {
            // Bình thường: Nằm trên mặt bàn
            targetPos = defaultPosition;
        }

        // Di chuyển mượt mà (Bay từ dưới đất lên)
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);
    }

    public void ToggleSelect()
    {
        isSelected = !isSelected;
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        if (flickerScript == null) return;

        if (isSelected)
        {
            // Dừng nhấp nháy và đổi sang màu đỏ cam
            flickerScript.enabled = false;
            flickerScript.SetEmission(selectedColor);
        }
        else
        {
            // Trả về màu cũ (bật lại script nhấp nháy)
            flickerScript.enabled = true;
        }
    }

    /// <summary>
    /// Lấy viên đá khỏi bàn: bay lên, thu nhỏ rồi biến mất. Nếu <paramref name="destroyWhenDone"/> là false
    /// thì chỉ ẩn đi để còn khôi phục được bằng <see cref="Restore"/> (hoàn tác).
    /// </summary>
    public void Take(bool destroyWhenDone)
    {
        if (IsTaken) return;
        IsTaken = true;
        if (myCollider != null) myCollider.enabled = false;
        dissolve = StartCoroutine(DissolveRoutine(destroyWhenDone));
    }

    IEnumerator DissolveRoutine(bool destroyWhenDone)
    {
        const float duration = 0.45f;
        Vector3 start = transform.position;
        if (flickerScript != null) flickerScript.SetEmission(selectedColor * 1.6f);

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            transform.position = start + Vector3.up * (0.9f * k);
            transform.localScale = baseScale * (1f - k * k);
            yield return null;
        }

        if (destroyWhenDone) Destroy(gameObject);
        else gameObject.SetActive(false);
    }

    /// <summary>Đưa viên đá đã bị lấy trở lại đúng chỗ cũ trên bàn.</summary>
    public void Restore()
    {
        if (dissolve != null) StopCoroutine(dissolve);
        dissolve = null;
        IsTaken = false;
        isSelected = false;
        gameObject.SetActive(true);
        transform.localScale = baseScale;
        transform.position = defaultPosition;
        if (myCollider != null) myCollider.enabled = true;
        if (flickerScript != null) flickerScript.enabled = true;
    }
}
