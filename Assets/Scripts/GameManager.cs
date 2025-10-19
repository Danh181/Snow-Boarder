using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverUI;
    public Text scoreText;
    public Text highScoreText;
    public GameObject pauseMenuUI;
    public GameObject gameStartUI;
    public GameObject logo;
    public GameObject GameManual;
    public GameObject memberTeam;

    [Header("Leaderboard UI")]
    public GameObject leaderboardUI;      // panel chứa top 5
    public Text[] leaderboardTexts;       // 5 text để show điểm

    [Header("Background Music")]
    public AudioSource bgmSource;
    public AudioClip mainTheme;

    private bool playerFinished = false;
    private int score = 0;
    private int highScore = 0;
    private float airTimeTimer = 0f;
    private Transform player;
    private bool playerGrounded = false;
    private bool isGamePaused = false;

    private List<int> topScores = new List<int>();

    // lưu vị trí & rotation ban đầu của player để reset khi BackToMenu
    private Vector3 playerStartPos;
    private Quaternion playerStartRot;

    public void SetGrounded(bool grounded)
    {
        playerGrounded = grounded;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 0f;
        gameStartUI.SetActive(true);
        GameManual.SetActive(true);
        pauseMenuUI.SetActive(false);
        memberTeam.SetActive(true);
        leaderboardUI.SetActive(false);

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        if (bgmSource != null && mainTheme != null)
        {
            bgmSource.loop = true;
            bgmSource.clip = mainTheme;
            bgmSource.Play();
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerStartPos = player.position;
            playerStartRot = player.rotation;
        }

        // load điểm
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        LoadTopScores();

        UpdateScoreUI();
        UpdateHighScoreUI();
    }

    public void ShowGameOverUI()
    {
        if (gameOverUI != null) gameOverUI.SetActive(true);
        playerFinished = true;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            UpdateHighScoreUI();
        }

        UpdateTopScores(score);
    }

    void Update()
    {
        // nếu đang ở màn Start (chưa bấm Enter) chỉ chờ Enter để Start game
        if (gameStartUI.activeSelf || GameManual.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                StartGame();
            }
            return;
        }

        if (playerFinished && Input.GetKeyDown(KeyCode.Return))
        {
            ResetGame();
        }

        if (player != null)
        {
            if (!playerGrounded)
            {
                airTimeTimer += Time.deltaTime;
                if (airTimeTimer >= 1f)
                {
                    AddScore(10);
                    airTimeTimer = 0f;
                }
            }
            else
            {
                airTimeTimer = 0f;
            }
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePauseGame();
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            ToggleMusic();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    // -------- SCORE ----------
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }

    // -------- RESET ----------
    public void ResetGame()
    {
        // reset and reload scene
        score = 0;
        UpdateScoreUI();
        playerFinished = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // BackToMenu: về Start UI mà không reload scene — cần reset mọi trạng thái
    public void BackToMenu()
    {
        // reset game data
        score = 0;
        UpdateScoreUI();
        playerFinished = false;
        isGamePaused = false;
        airTimeTimer = 0f;

        // hide panels that should be off in menu
        leaderboardUI.SetActive(false);
        pauseMenuUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);

        // reset player (pos, rotation, physics, internal state)
        ResetPlayerToStart();

        // show start UI
        gameStartUI.SetActive(true);
        GameManual.SetActive(true);
        logo.SetActive(true);
        memberTeam.SetActive(true);

        // pause game while at menu
        Time.timeScale = 0f;
    }

    // -------- PAUSE ----------
    private void TogglePauseGame()
    {
        isGamePaused = !isGamePaused;
        Time.timeScale = isGamePaused ? 0f : 1f;
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(isGamePaused);
    }

    // -------- MUSIC ----------
    private void ToggleMusic()
    {
        if (bgmSource != null)
        {
            bgmSource.mute = !bgmSource.mute;
        }
    }

    // -------- START ----------
    private void StartGame()
    {
        Time.timeScale = 1f;
        if (gameStartUI != null) gameStartUI.SetActive(false);
        if (GameManual != null) GameManual.SetActive(false);
        if (logo != null) logo.SetActive(false);
        if (memberTeam != null) memberTeam.SetActive(false);
    }

    // -------- LEADERBOARD ----------
    private void LoadTopScores()
    {
        topScores.Clear();
        for (int i = 0; i < 5; i++)
        {
            topScores.Add(PlayerPrefs.GetInt("TopScore" + i, 0));
        }
    }

    private void SaveTopScores()
    {
        for (int i = 0; i < topScores.Count; i++)
        {
            PlayerPrefs.SetInt("TopScore" + i, topScores[i]);
        }
        PlayerPrefs.Save();
    }

    private void UpdateTopScores(int newScore)
    {
        topScores.Add(newScore);
        topScores.Sort((a, b) => b.CompareTo(a)); // sort giảm dần
        if (topScores.Count > 5)
            topScores.RemoveAt(topScores.Count - 1);
        SaveTopScores();
    }

    public void ShowLeaderboard()
    {
        if (leaderboardUI == null) return;
        leaderboardUI.SetActive(true);

        for (int i = 0; i < leaderboardTexts.Length; i++)
        {
            if (i < topScores.Count)
                leaderboardTexts[i].text = (i + 1) + ". " + topScores[i];
            else
                leaderboardTexts[i].text = (i + 1) + ". ---";
        }
    }

    public void HideLeaderboard()
    {
        if (leaderboardUI != null) leaderboardUI.SetActive(false);
    }

    // -------- helper reset player ----------
    private void ResetPlayerToStart()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player == null) return;

        // reset transform
        player.position = playerStartPos;
        player.rotation = playerStartRot;

        // reset physics
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 3f;
        }

        // reset player internal state via a method in PlayerController
        var pc = player.GetComponent<PlayerController>();
        if (pc != null)
            pc.ResetState();

        // ensure no scoring while in menu
        playerGrounded = true;
    }
}
