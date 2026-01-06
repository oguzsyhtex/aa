using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public int score = 0;
    public Text scoreText;
    public GameObject nextLevelPanel;
    public Button nextLevelButton;
    public Button restartButton;
    private int scoreToWin = 12;
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        scoreText.text = "0";
        nextLevelPanel.SetActive(false);

        nextLevelButton.onClick.AddListener(NextLevel);
        restartButton.onClick.AddListener(RestartLevel);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        if (score>=scoreToWin)
        {
            LevelComplete();
        }
    }

    void LevelComplete()
    {
        nextLevelPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }



    public void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }


}
