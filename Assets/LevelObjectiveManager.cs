using UnityEngine;
using TMPro;

public class LevelObjectiveManager : MonoBehaviour
{
    [Header("Story Information")]
    public string levelTitle;
    [TextArea(3, 5)]
    public string story;
    public string objective;
    public GameObject timerObject;
    public GameTimer gameTimer;

    [Header("Level Settings")]
    public int requiredScore = 3;

    [Header("UI References")]
    public GameObject objectivePanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI storyText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI progressText;

    private void Start()
    {
       timerObject.SetActive(false);
        // Reset score when entering a new level
        ScoreCounter.score = 0;

        // Display the story
        titleText.text = levelTitle;
        storyText.text = story;
        objectiveText.text = objective;

        // Show introduction and pause game
        objectivePanel.SetActive(true);
        Time.timeScale = 0f;

        UpdateProgress();
    }

    private void Update()
    {
        UpdateProgress();
    }

    public void StartGame()
    {
        objectivePanel.SetActive(false);

        Time.timeScale = 1f;

        timerObject.SetActive(true);
        gameTimer.StartTimer();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UpdateProgress()
    {
        if (progressText != null)
        {
            progressText.text = "Cheese collected: "
                + ScoreCounter.score + " / " + requiredScore;
        }
    }
}
