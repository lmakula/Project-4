using UnityEngine;

public class MouseTrap : MonoBehaviour
{
    public Transform respawnPoint;
    public GameTimer gameTimer;
    public CheeseManager cheeseManager;

    public void RespawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.position = respawnPoint.position;
        player.transform.rotation = respawnPoint.rotation;

        if (controller != null)
            controller.enabled = true;

        ScoreCounter.score = 0;

        gameTimer.ResetTimer();

        cheeseManager.RespawnCheeses();

        

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RespawnPlayer();
        }
    }
}