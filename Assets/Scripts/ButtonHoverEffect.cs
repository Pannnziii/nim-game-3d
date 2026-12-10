using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Cài đặt màu sắc")]
    public Color hoverColor = Color.yellow;
    private Color normalColor;

    private TextMeshProUGUI myText;
    private Button myButton;

    void Awake()
    {
        myText = GetComponentInChildren<TextMeshProUGUI>();
        myButton = GetComponent<Button>();
        if (myText != null) normalColor = myText.color;
    }

    // Nút bị ẩn khi chuột còn đang rê lên thì không có sự kiện Exit: trả màu gốc ở đây
    void OnDisable()
    {
        if (myText != null) myText.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Nút bị tắt (không tương tác được) thì KHÔNG đổi màu
        if (myButton != null && !myButton.interactable) return;
        if (myText != null) myText.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Khi chuột rời đi, luôn trả về màu gốc cho chắc
        if (myText != null) myText.color = normalColor;
    }
}
