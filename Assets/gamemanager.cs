using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Gamemanager : MonoBehaviour
{
    [Header("UI Buttons")]
    public Button startButton;
    public Button restartButton;

    [Header("UI Panels & Texts")]
    public GameObject uiMenu;       // Canvas du menu start
    public GameObject winPanel;     // Panel résultat
    public Text winText;            // Texte "PlayerX Wins!"
    public Text timerText;          // Texte du timer

    [Header("Objects")]
    public Transform goal;           // Objectif (Goal)
    public float goalRadius = 1.5f;  // Distance pour compter "atteint"
    public Transform[] players;

    [Header("Timer Settings")]
    public float gameDuration = 120f; // durée en secondes
    private float timer;
    private bool gameRunning = false;

    void Start()
    {
        winPanel.SetActive(false);
        Time.timeScale = 0;
    }

    void Update()
    {
        if (gameRunning)
        {
            // Update Timer
            timer -= Time.deltaTime;
            timerText.text = Mathf.Ceil(timer).ToString();

            if (timer <= 0)
            {
                EndGame("Draw!");
            }

            // Vérifie si Player1 ou Player2 a atteint le Goal
            foreach (Transform player in players)
            {
                float dist = Vector3.Distance(player.position, goal.position);
                if (dist < goalRadius)
                {
                    EndGame(player.name + " Wins!");
                }
            }
        }
    }

    public void StartGame()
    {
        Debug.Log("Game Started!");
        uiMenu.SetActive(false); // cache menu

        // Reset timer
        timer = gameDuration;
        gameRunning = true;
        winPanel.SetActive(false);

        Time.timeScale = 1;
    }

    public void RestartGame()
    {
        Debug.Log("Game Restarted!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // recharge la scène
    }

    private void EndGame(string message)
    {
        gameRunning = false;
        winPanel.SetActive(true);
        winText.text = message;
    }
}
