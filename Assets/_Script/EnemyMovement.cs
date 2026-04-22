using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] protected Transform player;
    [SerializeField] protected NavMeshAgent navMeshAgent;
    void Start()
    {
        player = GameObject.Find("Player").transform;
        navMeshAgent = GetComponent<NavMeshAgent>();

    }


    void Update()
    {
        if(player  != null)
        {
            navMeshAgent.SetDestination(player.position);
        }
    }
}
