using UnityEngine;

public class RuneFlicker : MonoBehaviour
{
    [Header("Hiệu ứng Nhấp nháy (Idle)")]
    public float baseIntensity = 1.5f; // Độ sáng nền
    public float flickerSpeed = 4.0f;  // Tốc độ nháy
    public float amplitude = 0.8f;     // Độ chênh lệch sáng tối
    public int materialIndex = 1;

    private Material[] instancedMaterials;
    private Material runeMaterial;
    private Color baseEmissionColor;
    private static readonly int EmissionColorProperty = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        SetupMaterial();
    }

    // Tách hàm này ra để nếu bị tắt đi bật lại nó vẫn tìm lại được màu gốc
    void SetupMaterial()
    {
        if (runeMaterial != null) return; // Đã setup rồi thì thôi

        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer == null) return;

        // Truy cập .materials tạo bản sao vật liệu: chỉ làm một lần và tự huỷ ở OnDestroy.
        instancedMaterials = renderer.materials;
        if (materialIndex >= instancedMaterials.Length) return;

        runeMaterial = instancedMaterials[materialIndex];
        if (runeMaterial.HasProperty(EmissionColorProperty))
        {
            // Lấy màu gốc hiện tại (thường là Texture màu xanh)
            baseEmissionColor = runeMaterial.GetColor(EmissionColorProperty);
            runeMaterial.EnableKeyword("_EMISSION");
        }
    }

    void OnEnable()
    {
        // Khi được RuneClicker bật lại, đảm bảo material đã sẵn sàng
        SetupMaterial();
    }

    void OnDestroy()
    {
        if (instancedMaterials == null) return;
        foreach (var m in instancedMaterials) if (m != null) Destroy(m);
    }

    /// <summary>Đặt màu phát sáng cố định (dùng khi viên đá đang được chọn).</summary>
    public void SetEmission(Color color)
    {
        SetupMaterial();
        if (runeMaterial != null) runeMaterial.SetColor(EmissionColorProperty, color);
    }

    void Update()
    {
        if (runeMaterial == null) return;

        // Công thức nhấp nháy hình Sin
        float wave = Mathf.Sin(Time.time * flickerSpeed);
        float dynamicIntensity = baseIntensity + (wave * amplitude);

        // Giới hạn không cho âm (tránh bị đen thui)
        if (dynamicIntensity < 0.2f) dynamicIntensity = 0.2f;

        // Cập nhật màu
        runeMaterial.SetColor(EmissionColorProperty, baseEmissionColor * dynamicIntensity);
    }
}
