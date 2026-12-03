using UnityEngine;
using UnityEngine.AI;

public class Snake : MonoBehaviour
{
    public Transform Player;
    public GameObject LoseTextObject;   // drag your UI text here
    private NavMeshAgent navMeshAgent;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (Player != null)
        {
            navMeshAgent.SetDestination(Player.position);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            
        }
    }
}
