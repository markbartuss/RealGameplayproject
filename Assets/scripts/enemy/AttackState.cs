using UnityEngine;
using UnityEngine.AI;

public class AttackState : State
{
    private Transform player;
    private float attackRange = 2f;
    private bool hasAttacked = false;
    private PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AttackState(StateMachine controller, NavMeshAgent agent, Transform player) : base(controller, agent)
    {

        this.player = player;
        playerHealth = player.GetComponent<PlayerHealth>();
    }
    // Update is called once per frame
    public override void Execute()
    {
        float distance = Vector3.Distance(agent.transform.position, player.position);

        if (distance <= attackRange && !hasAttacked)
        {
            Debug.Log("attacked");
            hasAttacked = true;
            GameManager.Instance.Cubes -= 3;
            playerHealth.Die();
        }

    }
}
