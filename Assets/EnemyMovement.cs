using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player;

    private NavMeshAgent navMeshAgent;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
{
    if (navMeshAgent == null || player == null)
        return;

    if (navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
    {
        navMeshAgent.SetDestination(player.position);

        

        
    }
}
}