using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int playerScore;

    public Text scoreText;
    [SerializeField] private Text maxScoreText;
    public int totalScore;
    public GameObject gameOverScreen;
    public GameObject titleScreen;
    public BirdScript birdScript;
    public GameObject shopButton;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private ShopScript shopScript;
    [SerializeField] private Transform spawnPoint;

    public bool gameStarted = false;

    private void Start()
    {
        birdScript = GameObject.FindGameObjectWithTag("Bird").GetComponent<BirdScript>();
        birdScript.ApplySkin(shopScript.GetSelectedBirdPrefab());

        titleScreen.SetActive(true);
        gameOverScreen.SetActive(false);
        scoreText.enabled = false;

        maxScoreText.text = PlayerPrefs.GetInt("BestScore", 0).ToString();
        totalScore = PlayerPrefs.GetInt("TotalScore", 0);
    }
    public void addScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
        audioManager.PlayPoint();
    }

    public void startGame()
    {
        titleScreen.SetActive(false);
        gameStarted = true;
        birdScript.startBird();
        scoreText.enabled = true;
        shopButton.SetActive(false);
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        if (!gameStarted) return;

        gameOverScreen.SetActive(true);
        gameStarted = false;
        birdScript.birdIsAlive = false;
        totalScore += playerScore;
        SaveScore();
        audioManager.PlayGameOver();
    }

    public void SaveScore()
    {
        int savedScore = PlayerPrefs.GetInt("BestScore", 0);

        if (savedScore < playerScore)
        {
            PlayerPrefs.SetInt("BestScore", playerScore);

            savedScore = playerScore;
        }
        maxScoreText.text = savedScore.ToString();

        PlayerPrefs.SetInt("TotalScore", totalScore);
        PlayerPrefs.Save();
    }



}
