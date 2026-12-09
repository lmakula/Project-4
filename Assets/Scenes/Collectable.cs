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
            Destroy(other.gameObject);
            score++;
        }
    }

    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle();
            style.fontSize = 32;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
        }
        GUI.Label(new Rect(10, 10, 400, 50), "Score: " + score, style);
    }

}