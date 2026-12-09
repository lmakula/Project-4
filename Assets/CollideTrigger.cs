using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class CollideTrigger : MonoBehaviour
{
    public string nextScene;
   public static int score = 0;
   public static int requiredScore = 6;
   public TextMeshProUGUI holeText;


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
                holeText.gameObject.SetActive(true);
                holeText.text = "Need " + requiredScore + " points to continue. You have " + ScoreCounter.score;
                Debug.Log("Need " + requiredScore + " points. You have " + ScoreCounter.score);

                StartCoroutine(HideMessage());
            }
        }
    }
    private IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(3f);

        holeText.gameObject.SetActive(false);
    }
}
