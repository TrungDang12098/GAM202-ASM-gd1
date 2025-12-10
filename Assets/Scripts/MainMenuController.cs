using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Đã thay đổi từ int sang string để nhập TÊN Scene
    public string gameSceneName = "SampleScene"; // Thay "SampleScene" bằng tên Scene Game của bạn

    // public string settingsSceneName = "Settings"; // Ví dụ cho Scene Settings

    // --- 1. Chức năng PLAY ---
    // Phương thức này được gọi khi người dùng click vào nút "Play"
    public void PlayGame()
    {
        // Sử dụng tên Scene (string) thay vì Index (int)
        SceneManager.LoadScene(gameSceneName);

        Debug.Log("Chuyển Scene Game: " + gameSceneName);
    }

    // --- 2. Chức năng SETTING (Ví dụ) ---
    public void OpenSettings()
    {
        Debug.Log("Mở cài đặt...");
        // SceneManager.LoadScene(settingsSceneName);
    }

    // --- 3. Chức năng QUIT ---
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Thoát Game...");
    }
}