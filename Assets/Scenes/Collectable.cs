using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    public static int score = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            score++;

            Debug.Log("Score: " + score);
        }
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 75;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(10, 10, 400, 50), "Score: " + score, style);
    }

    public void resetScore() {
        score = 0;
        Debug.Log("Score reset");
    }
}