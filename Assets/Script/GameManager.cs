using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public AudioSource audioSource;
    public static GameManager instance;
    public Text scoreText;
    private int score =0;
    public GameObject StartPanel;
    public GameObject PausePanel;
    public GameObject PauseButton;
    public bool GameStarted = false;
    public bool isPause =true;
    public int highScore =0;
    public Text highScoreText;
    public GameObject GameUI;
    public GameObject Player;
    public AudioClip SourceSound;
    public AudioClip PausseSound;
    

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        Time.timeScale=0f;
        PausePanel.SetActive(false);
        StartPanel.SetActive(true);
        GameUI.SetActive(false);
        Player.SetActive(false);
        PauseButton.SetActive(false);
        highScore =PlayerPrefs.GetInt("HighScore",0);
       highScoreText.text = highScore.ToString();
    }
    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
        audioSource.PlayOneShot(SourceSound);
        if(score > highScore)
        {   
            highScore = score;
            PlayerPrefs.SetInt("HighScore",highScore);
            PlayerPrefs.Save();
            highScoreText.text =highScore.ToString();
        }
    }
    public void StartGame()
    {
        GameStarted =true;
        StartPanel.SetActive(false);
        GameUI.SetActive(true);
        Player.SetActive(true);
        PauseButton.SetActive(true);
        Time.timeScale= 1f;
    }
    public void PauseGame()
    {
        isPause =true;
        PausePanel.SetActive(true);
        audioSource.PlayOneShot(PausseSound);
        GameUI.SetActive(false);
        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        isPause = false;
        PausePanel.SetActive(false);
        GameUI.SetActive(true);
        Time.timeScale=1f;
    }
   public void RetryGame()
    {
        Time.timeScale =1f;
         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex );
    }
}
