using UnityEngine;
using UnityEngine.SceneManagement;

public class CollideTrigger : MonoBehaviour
{
    public string nextScene;
   public static int score = 0;
   public static int requiredScore = 3;


    public static void AddScore()
    {
        score++;
        Debug.Log("Score: " + score);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ScoreCounter.score >= requiredScore)
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                Debug.Log("Need " + requiredScore + " points. You have " + score);
            }
        }
    }
}
