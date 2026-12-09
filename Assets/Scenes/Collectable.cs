using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    public static int score = 0;
    static ScoreCounter instance;
    GUIStyle style;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PickUp"))
        {
<<<<<<< HEAD
<<<<<<< HEAD
            Destroy(other.gameObject);
=======
            other.gameObject.SetActive(false);

>>>>>>> ae82d4f223cf00bf4e895f520b040fe8f7be1f3e
=======
            other.gameObject.SetActive(false);

=======
            Destroy(other.gameObject);
>>>>>>> 8578e83d359da4f018f276d375c364e1ccca0739
>>>>>>> f388c7129334696575f7a2dcc02b9feb95ce0794
            score++;
        }
    }

    private void OnGUI()
    {
<<<<<<< HEAD
        if (style == null)
        {
            style = new GUIStyle();
            style.fontSize = 32;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
        }
        GUI.Label(new Rect(10, 10, 400, 50), "Score: " + score, style);
    }

=======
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
>>>>>>> df4e8215e570ee59387d1494a6010f63c25a5b2d
}