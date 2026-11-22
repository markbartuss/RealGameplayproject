using NUnit.Framework.Constraints;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PatrolState : State
{
    private List<Transform> waypoints;

    private int currentWaypoint = 0;


    public PatrolState(StateMachine controller, NavMeshAgent agent, List<Transform> waypoints) : base(controller, agent)
    {
        this.waypoints = waypoints;
    }
    public override void Execute()
    {

        if (!agent.pathPending && agent.remainingDistance < 0.5f) // had to add to make waypoints random as the enemies would go to the same position
        {
            int randomWaypoint;

            do //starts a loop and run code inside 
            {
                randomWaypoint = Random.Range(0, waypoints.Count);
            }
            while (randomWaypoint == currentWaypoint && waypoints.Count > 1) ;//if the number is the same it does the code again

            currentWaypoint = randomWaypoint;

            agent.SetDestination(waypoints[currentWaypoint].position);

        }

    }

}