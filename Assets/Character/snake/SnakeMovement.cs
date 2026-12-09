using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SnakeMovement : MonoBehaviour
{
   
   public Transform Player;
   private NavMeshAgent NavMeshAgent;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      NavMeshAgent = GetComponent<NavMeshAgent>();  
    }

    // Update is called once per frame
    void Update()
    {
     if (Player !=null)
     {
        NavMeshAgent.SetDestination(Player.position);
     }   
    }
}