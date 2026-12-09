using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float startingTime = 60f;
    public float timeRemaining;
    public TMP_Text timerText;
    public MouseTrap mouseTrap;

    private bool isRunning = false;

    void Start()
    {
        timeRemaining = startingTime;
        UpdateDisplay();
    }

    void Update()
    {
        if (!isRunning)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
        timeRemaining = 0;
        isRunning = false;

        Debug.Log("TIME IS UP!");

        FindFirstObjectByType<MouseTrap>().RespawnPlayer();
}

        UpdateDisplay();
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void ResetTimer()
    {
        timeRemaining = startingTime;
        UpdateDisplay();
        isRunning = true;
    }

    private void UpdateDisplay()
    {
        timerText.text = "Time: " + Mathf.Ceil(timeRemaining);
    }
}