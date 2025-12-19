using UnityEngine;
using UnityEngine.EventSystems; // Bắt buộc có dòng này để bắt sự kiện chuột

public class ButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("Kéo object AudioManager vào đây")]
    public AudioSource source;

    [Header("Kéo file âm thanh vào đây")]
    public AudioClip hoverSound;
    public AudioClip clickSound;

    // Hàm này tự chạy khi chuột lướt vào (Hover)
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound != null && source != null)
        {
            source.PlayOneShot(hoverSound); // PlayOneShot giúp âm thanh chồng lên nhau không bị ngắt quãng
        }
    }

    // Hàm này tự chạy khi click chuột
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null && source != null)
        {
            source.PlayOneShot(clickSound);
        }
    }
}