using UnityEngine;
using UnityEngine.AI;

public class ChaseState : State
{
    private Transform player;
    private float attackRange = 1.2f;

    public ChaseState(StateMachine controller, NavMeshAgent agent, Transform player) : base(controller, agent)
    {

        this.player = player;

    }


    public override void Execute()
    {
        agent.SetDestination(player.position);

        float distance = Vector3.Distance(agent.transform.position, player.position);

        if (distance <= attackRange)
        {
            controller.ChangeState(new AttackState(controller, agent, player));
            return;
        }
    }

}

