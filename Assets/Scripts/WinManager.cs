// WinManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WinManager : MonoBehaviour
{
    public static WinManager Instance { get; private set; }

    public GameObject winPanel;
    public TMP_Text winShotsText;

    private void Awake()
    {
        Instance = this; // No DontDestroyOnLoad - it lives in the scene
    }

    private void Start()
    {
        Time.timeScale = 1f;
        winPanel.SetActive(false);
    }

    public void ShowWin(int shots)
    {
        winPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        winShotsText.text = "Shots: " + shots;
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}