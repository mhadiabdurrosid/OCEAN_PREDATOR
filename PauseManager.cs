using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    private bool isPaused = false;

    // ✅ TAMBAHAN: assign Button "Save Game" di Inspector
    // Lalu di Button → OnClick() → pilih PauseManager → SaveGame()
    [Header("Save Game (Tambahan)")]
    public TextMeshProUGUI saveButtonText;   // Text di tombol Save Game (opsional)

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1;
        }
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("main menu");
    }

    // ✅ FUNGSI BARU: dipanggil dari Button "Save Game" → OnClick()
    public void SaveGame()
    {
        // Ambil data player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            Debug.LogWarning("⚠️ SaveGame: Player tidak ditemukan!");
            return;
        }

        // Ambil coin dari SharkController
        SharkController shark = playerObj.GetComponent<SharkController>();
        int currentCoin = (shark != null) ? shark.coin : 0;

        // Simpan pakai PlayerPrefs
        PlayerPrefs.SetInt("SavedCoin",    currentCoin);
        PlayerPrefs.SetFloat("SavedPosX",  playerObj.transform.position.x);
        PlayerPrefs.SetFloat("SavedPosY",  playerObj.transform.position.y);
        PlayerPrefs.SetString("SavedScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.SetString("SavedTime",  System.DateTime.Now.ToString("dd/MM HH:mm"));
        PlayerPrefs.Save();

        Debug.Log($"💾 SAVED | Coin: {currentCoin} | Pos: {playerObj.transform.position}");

        // Feedback: ganti teks tombol sementara
        if (saveButtonText != null)
            StartCoroutine(SaveFeedback());
    }

    System.Collections.IEnumerator SaveFeedback()
    {
        string original = saveButtonText.text;
        saveButtonText.text = "✅ Tersimpan!";
        yield return new WaitForSecondsRealtime(1.5f); // Realtime karena timeScale = 0
        saveButtonText.text = original;
    }
}