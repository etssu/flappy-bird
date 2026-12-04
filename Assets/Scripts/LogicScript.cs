using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int playerScore;

    public Text scoreText;
    [SerializeField] private Text maxScoreText;
    public GameObject gameOverScreen;
    public GameObject titleScreen;
    public BirdScript birdScript;

    public bool gameStarted = false;

    private void Start()
    {
        birdScript = GameObject.FindGameObjectWithTag("Bird").GetComponent<BirdScript>();

        titleScreen.SetActive(true);
        gameOverScreen.SetActive(false);
        scoreText.enabled = false;

        maxScoreText.text = PlayerPrefs.GetInt("BestScore", 0).ToString();
    }
    public void addScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
    }

    public void startGame()
    {
        titleScreen.SetActive(false);
        gameStarted = true;
        birdScript.startBird();
        scoreText.enabled = true;
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        gameStarted = false;
        birdScript.birdIsAlive = false;
        saveScore();
    }

    private void saveScore()
    {
        int savedScore = PlayerPrefs.GetInt("BestScore", 0);
        if (savedScore < playerScore)
        {
            PlayerPrefs.SetInt("BestScore", playerScore);
            PlayerPrefs.Save();
            savedScore = playerScore;
        }
        maxScoreText.text = savedScore.ToString();
    }

}
