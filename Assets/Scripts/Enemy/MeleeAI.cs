using System;
using UnityEngine;
using UnityEngine.AI;

public class MeleeAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
        else
        {
           Console.WriteLine("Player not found by MeleeAI.");
        }
    }
}
