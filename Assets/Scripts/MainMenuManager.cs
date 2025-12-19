using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro; // Bắt buộc thêm dòng này để dùng TextMeshPro

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Loading Phong Cách Mới")]
    public GameObject loadingPanel;   // Cái Panel chứa ảnh nền to đùng
    public Slider sleekProgressBar;   // Thanh trượt mỏng
    public TextMeshProUGUI percentageText; // Chữ hiện số % (vd: "99 %")
    
    [Header("Nội dung chữ chạy (Flavor Text)")]
    public TextMeshProUGUI flavorTextDisplay; // Chỗ hiện chữ góc trái dưới
    [TextArea(3,5)]
    public string[] flavorTipsList; // Danh sách các câu tips để random

    // Hàm PlayGame và QuitGame giữ nguyên như cũ...
    public void PlayGame() { StartCoroutine(LoadLevelProStyle()); }
    public void QuitGame() { Application.Quit(); }

    IEnumerator LoadLevelProStyle()
    {
        // 1. Setup ban đầu
        loadingPanel.SetActive(true); // Hiện màn hình loading
        sleekProgressBar.value = 0;
        percentageText.text = "0 %";

        // Chọn random một câu tips trong danh sách để hiện
        if (flavorTipsList.Length > 0 && flavorTextDisplay != null)
        {
            flavorTextDisplay.text = flavorTipsList[Random.Range(0, flavorTipsList.Length)];
        }

        // --- BẮT ĐẦU GIẢ LẬP LOAD TRONG 3 GIÂY ---
        float duration = 3.0f; // Cho lâu hơn chút để ngắm ảnh đẹp
        float timer = 0;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float currentProgress = Mathf.Clamp01(timer / duration); // Giá trị từ 0.0 đến 1.0

            // Cập nhật thanh Slider
            sleekProgressBar.value = currentProgress;

            // Cập nhật chữ phần trăm (Nhân 100 và làm tròn)
            percentageText.text = Mathf.RoundToInt(currentProgress * 100) + " %";

            yield return null; // Chờ frame tiếp theo
        }
        // --- KẾT THÚC GIẢ LẬP ---

        // Chốt hạ cho đẹp
        sleekProgressBar.value = 1;
        percentageText.text = "100 %";
        yield return new WaitForSeconds(0.5f); // Dừng 0.5s ở 100% cho người chơi sướng

        // 2. Load Scene thật (Nhớ đúng tên scene nha!)
        SceneManager.LoadScene("Scene_01_Intro");
    }
}