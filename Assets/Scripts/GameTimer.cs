//using UnityEngine;
//using TMPro;

//public class GameTimer : MonoBehaviour
//{
//    [SerializeField] float timeRemaining = 60f;
//    [SerializeField] TextMeshProUGUI timerText;
//    [SerializeField] GameObject gameOverText;

//    bool isGameOver = false;

//    void Update()
//    {
//        if (isGameOver) return;

//        timeRemaining -= Time.deltaTime;

//        if (timeRemaining <= 0 )
//        {
//            timeRemaining = 0;
//            EndGame();
//        }

//        UpdateTimerUI();
//    }

//    void UpdateTimerUI()
//    {
//        int seconds = Mathf.CeilToInt(timeRemaining);
//        timerText.text = seconds.ToString();
//    }

//    void EndGame()
//    {
//        isGameOver = true;

//        gameOverText.SetActive(true);


//    }
//}

//using UnityEngine;
//using TMPro;

//public class GameTimer : MonoBehaviour
//{
//    [SerializeField] float timeRemaining = 60f;
//    [SerializeField] TextMeshProUGUI timerText;
//    [SerializeField] GameObject gameOverText;

//    bool isGameOver = false;

//    void Update()
//    {
//        if (isGameOver) return;

//        timeRemaining -= Time.deltaTime;

//        // When the timer hits 0
//        if (timeRemaining <= 0)
//        {
//            // Check if ScoreManager exists and if the score is greater than 0
//            if (ScoreManager.instance != null && ScoreManager.instance.score > 0)
//            {
//                // Reset the timer back to 60
//                timeRemaining = 60f;
//                Debug.Log("Time reset because player has a positive score!");


//            }
//            else
//            {
//                // If score is 0 or negative, end the game
//                timeRemaining = 0;
//                EndGame();
//            }
//        }

//        UpdateTimerUI();
//    }

//    void UpdateTimerUI()
//    {
//        int seconds = Mathf.CeilToInt(timeRemaining);
//        timerText.text = seconds.ToString();
//    }

//    void EndGame()
//    {
//        isGameOver = true;
//        gameOverText.SetActive(true);

//        // Optional: Freeze the game like you did in GameManager
//        // Time.timeScale = 0f;
//    }
//}

//using UnityEngine;
//using TMPro;

//public class GameTimer : MonoBehaviour
//{
//    [SerializeField] float timeRemaining = 60f;
//    [SerializeField] TextMeshProUGUI timerText;
//    [SerializeField] TextMeshProUGUI gameOverText;

//    bool isGameOver = false;

//    void Update()
//    {
//        if (isGameOver) return;

//        timeRemaining -= Time.deltaTime;

//        // 1. Update the visual UI FIRST. This guarantees it won't get stuck at 1
//        // even if something below it fails.
//        UpdateTimerUI();

//        if (timeRemaining <= 0)
//        {
//            // Check if ScoreManager exists and score is positive
//            if (ScoreManager.instance != null && ScoreManager.instance.score > 0)
//            {
//                timeRemaining = 60f;
//                Debug.Log("Time reset because player has a positive score!");
//            }
//            else
//            {
//                // Score is 0 or negative: end the game
//                timeRemaining = 0;
//                UpdateTimerUI(); // Force it to visually display 0
//                EndGame();
//            }
//        }
//    }

//    void UpdateTimerUI()
//    {
//        int seconds = Mathf.CeilToInt(timeRemaining);
//        timerText.text = seconds.ToString();
//    }

//    void EndGame()
//    {
//        isGameOver = true;

//        // 2. Safety check: prevents a crash if you forgot to assign the text in Unity
//        if (gameOverText != null)
//        {
//            gameOverText.gameObject.SetActive(true);
//        }
//        else
//        {
//            Debug.LogError("Game Over Text is missing! Please drag it into the GameTimer script in the Inspector.");
//        }

//        // 3. Actually freeze the game (this was missing from the GameTimer!)
//        Time.timeScale = 0f; 
//    }
//}

using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [SerializeField] float timeRemaining = 60f;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI gameOverText;

    [Header("Reset Telegraph Settings")]
    [SerializeField] TextMeshProUGUI resetNoticeText; // New text to show "Time Extended!"
    [SerializeField] float noticeDisplayTime = 2f;    // How many seconds the text stays on screen

    bool isGameOver = false;
    float noticeTimer = 0f;

    void Start()
    {
        // 1. Hide the UI texts when the game starts so they don't stay stuck on screen
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (resetNoticeText != null) resetNoticeText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isGameOver) return;

        // 2. Timer to hide the reset notice after a few seconds
        if (noticeTimer > 0)
        {
            noticeTimer -= Time.deltaTime;
            if (noticeTimer <= 0 && resetNoticeText != null)
            {
                resetNoticeText.gameObject.SetActive(false);
            }
        }

        timeRemaining -= Time.deltaTime;
        UpdateTimerUI();

        if (timeRemaining <= 0)
        {
            if (ScoreManager.instance != null && ScoreManager.instance.score >= 0)
            {
                // Reset time
                timeRemaining = 60f;

                // 3. Telegraph to the player what just happened!
                if (resetNoticeText != null)
                {
                    resetNoticeText.text = "Time Extended!"; // Change this message to whatever you want
                    resetNoticeText.gameObject.SetActive(true);
                    noticeTimer = noticeDisplayTime; // Start counting down to hide the message
                }

                Debug.Log("Time reset because player has a positive score!");
            }
            else
            {
                timeRemaining = 0;
                UpdateTimerUI();
                EndGame();
            }
        }
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = seconds.ToString();
    }

    void EndGame()
    {
        isGameOver = true;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("Game Over Text is missing! Please drag it into the GameTimer script in the Inspector.");
        }

        Time.timeScale = 0f;
    }
}