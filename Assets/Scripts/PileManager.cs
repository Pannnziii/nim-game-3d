using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PileManager : MonoBehaviour
{
    [Header("1. Nguyên liệu")]
    public GameObject runePrefab;      // Kéo Prefab Rune_Final
    public Texture[] runeTextures;     // Ảnh rune
    public GameObject magicCircle;     // Vòng tròn ma thuật

    [Header("2. Cấu hình Vùng Sinh")]
    public BoxCollider spawnAreaBox;   // Kéo SpawnArea_Box
    public LayerMask tableLayer;       // Chọn layer Ground
    public float surfaceOffset = 0.02f;

    [Header("3. Số lượng & Hiệu ứng")]
    public int minStones = 30;
    public int maxStones = 50;
    public float rotationSpeed = 50f;
    public float stoneRadius = 0.3f;   // Bán kính chuẩn 0.3

    const int MaxSpawnAttempts = 10000;

    private readonly List<RuneClicker> activeStones = new List<RuneClicker>();
    private readonly List<Vector3> reservedSpots = new List<Vector3>();
    private readonly System.Random rng = new System.Random();
    private Coroutine ritual;

    /// <summary>Đang sinh đá: chưa cho người chơi hay máy thao tác.</summary>
    public bool IsSpawning { get; private set; }

    static bool IsLive(RuneClicker s) => s != null && !s.IsTaken && s.gameObject.activeInHierarchy;

    /// <summary>Số viên đá còn trên bàn (không tính viên đã bị lấy đi).</summary>
    public int RemainingCount
    {
        get
        {
            int n = 0;
            for (int i = 0; i < activeStones.Count; i++)
                if (IsLive(activeStones[i])) n++;
            return n;
        }
    }

    /// <summary>Ghi các viên đá còn lại vào danh sách <paramref name="buffer"/> (xoá nội dung cũ).</summary>
    public void GetActiveStones(List<RuneClicker> buffer)
    {
        buffer.Clear();
        for (int i = 0; i < activeStones.Count; i++)
            if (IsLive(activeStones[i]))
                buffer.Add(activeStones[i]);
    }

    void Update()
    {
        if (magicCircle != null && magicCircle.activeSelf)
            magicCircle.transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    // --- HÀM 1: NEW GAME (Sinh đúng số lượng do GameManager chọn) ---
    public void StartNewGame(int count)
    {
        if (spawnAreaBox == null) { Debug.LogError("Lỗi: Chưa kéo SpawnArea_Box vào PileManager!"); return; }
        BeginRitual(count);
    }

    // --- HÀM 2: LOAD GAME (Sinh đúng số lượng đã lưu) ---
    public void LoadSavedGame(int exactCount)
    {
        if (spawnAreaBox == null) return;
        BeginRitual(exactCount);
    }

    void BeginRitual(int count)
    {
        if (ritual != null) StopCoroutine(ritual);   // tránh hai lượt sinh đá chạy chồng nhau
        ritual = StartCoroutine(SummonRitual(count));
    }

    IEnumerator SummonRitual(int targetCount)
    {
        IsSpawning = true;

        // 1. Xóa sạch đá cũ
        foreach (var s in activeStones) if (s != null) Destroy(s.gameObject);
        activeStones.Clear();
        reservedSpots.Clear();

        if (magicCircle != null) magicCircle.SetActive(true);

        int spawnedCount = 0;
        int attempts = 0;
        Bounds bounds = spawnAreaBox.bounds;

        // 2. Vòng lặp sinh đá
        while (spawnedCount < targetCount && attempts < MaxSpawnAttempts)
        {
            attempts++;
            float rndX = Random.Range(bounds.min.x, bounds.max.x);
            float rndZ = Random.Range(bounds.min.z, bounds.max.z);
            Vector3 rayOrigin = new Vector3(rndX, bounds.max.y + 5f, rndZ);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 100f, tableLayer))
            {
                bool isCrowded = false;
                foreach (Vector3 spot in reservedSpots)
                {
                    if (Vector3.Distance(hit.point, spot) < stoneRadius) { isCrowded = true; break; }
                }

                if (!isCrowded)
                {
                    spawnedCount++;
                    reservedSpots.Add(hit.point);
                    SpawnStone(hit.point);
                    yield return null;
                }
            }
        }

        if (spawnedCount < targetCount)
            Debug.LogWarning($"PileManager: chỉ sinh được {spawnedCount}/{targetCount} viên đá (hết {MaxSpawnAttempts} lần thử). Hãy giảm stoneRadius hoặc mở rộng SpawnArea.");

        IsSpawning = false;   // số đá đã chốt; phần dưới chỉ là hiệu ứng

        yield return new WaitForSeconds(1.0f);
        if (magicCircle != null) magicCircle.SetActive(false);
        ritual = null;
    }

    void SpawnStone(Vector3 tablePos)
    {
        // 1. Tạo đá ở dưới đất sâu 3m
        Vector3 startPos = tablePos + Vector3.down * 3.0f;
        Quaternion rot = Quaternion.Euler(-90, Random.Range(0, 360), 0);

        GameObject stone = Instantiate(runePrefab, startPos, rot);
        stone.transform.localScale = Vector3.one * 0.3f; // Scale nhỏ 0.3
        stone.transform.SetParent(transform);

        // 2. Tính vị trí đích trên mặt bàn
        float heightOffset = 0f;
        Collider col = stone.GetComponent<Collider>();
        if (col != null) heightOffset = col.bounds.extents.y;
        Vector3 finalPos = tablePos + Vector3.up * (heightOffset + surfaceOffset);

        // 3. Random họa tiết
        if (runeTextures != null && runeTextures.Length > 0)
        {
            Renderer r = stone.GetComponentInChildren<Renderer>();
            if (r != null && r.materials.Length > 1)
            {
                Material runeMat = r.materials[1];
                runeMat.SetTexture("_EmissionMap", runeTextures[Random.Range(0, runeTextures.Length)]);
                runeMat.EnableKeyword("_EMISSION");
            }
        }

        // 4. Bỏ Rigidbody: đá được di chuyển bằng script, không cần vật lý
        Rigidbody rb = stone.GetComponent<Rigidbody>();
        if (rb != null) Destroy(rb);

        // 5. Kích hoạt Script bay lên
        RuneClicker clicker = stone.GetComponent<RuneClicker>();
        if (clicker != null)
        {
            activeStones.Add(clicker);
            clicker.Initialize(finalPos);
        }
        else
        {
            Debug.LogError("Prefab đá thiếu component RuneClicker.");
            Destroy(stone);
        }
    }
}
