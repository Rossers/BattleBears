using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIController : Unit {

    public float shootInterval;
    public float range;

    private NavMeshAgent agent;
    private Outpost currentOutpost;
    private HealthStation currentStation;
    private Unit currentEnemy;
    private State currentState;
    // shootOffset variable so the AI doesn't shoot at the feet, but at the chest.
    private Vector3 shootOffset = new Vector3(0, 1.5f, 0);
    // When AI's health is <= healThreshold/5 of their max health, they will go heal.
    private int healThreshold = 3; // Should be less than 5.

    // Enum is a new variable type which can only have the 
    // values we declare inside the enum.
    private enum State
    {
        Idle, // = 0
        MovingToOutpost,
        MovingToHealthStation, 
        ChasingEnemy // = 3
    }

	protected override void Start ()
    {
        base.Start();
        agent = GetComponent<NavMeshAgent>();
        SetState(State.Idle);
	}

    private void SetState (State newState)
    {
        // Stops all coroutines on this MonoBehavior object.
        // Makes sure we are never in two states at the same time.
        StopAllCoroutines();
        currentState = newState;
        switch (currentState)
        {
            case State.Idle:
                StartCoroutine(OnIdle());
                break;
            case State.MovingToOutpost:
                StartCoroutine(OnMovingToOutpost());
                break;
            case State.MovingToHealthStation:
                StartCoroutine(OnMovingToHealthStation());
                break;
            case State.ChasingEnemy:
                StartCoroutine(OnChasingEnemy());
                break;
        }
    }

    IEnumerator OnIdle() 
    {
        // Code outside of below While loop is called once per OnIdle() call.
        if (health > GameManager.instance.maxHealth * (healThreshold / 5) )
        {
            while (currentOutpost == null)
            {
                LookForOutpost();
                // yield return null pauses execution for one frame.
                yield return null;
            }
            SetState(State.MovingToOutpost);
        }
        else
        {
            SetState(State.MovingToHealthStation);
        }
    }

    IEnumerator OnMovingToOutpost()
    {
        // Code outside of below While loop is called once per OnMovingToOutpost() call.
        // We set our AI's target once, the outpost doesn't move so no need to 
        // recalculate the path.
        agent.SetDestination(currentOutpost.transform.position);
        while (!(currentOutpost.team == this.team && currentOutpost.captureValue == 1))
        {
            LookForEnemy();
            // yield return null pauses execution for one frame.
            yield return null;
        }
        // When the outpost is fully captured, we go back to Idle.
        currentOutpost = null;
        SetState(State.Idle);
    }

    IEnumerator OnMovingToHealthStation()
    {
        // Code outside of below While loop is called once per OnMovingToHealthStation() call.
        LookForHealthStation();
        agent.SetDestination(currentStation.transform.position);
        while (health < GameManager.instance.maxHealth)
        {
            LookForEnemy();
            // yield return null pauses execution for one frame.
            yield return null;
        }
        SetState(State.Idle);
    }

    IEnumerator OnChasingEnemy()
    {
        // Code outside of below While loop is called once per OnChasingEnemy() call.
        float shootTimer = 0;
        while (currentEnemy.health > 0)
        {
            shootTimer += Time.deltaTime;
            // If enemy is out of range, chase him and move towards him.
            if (Vector3.Distance(transform.position, currentEnemy.transform.position) > range)
            {
                agent.SetDestination(currentEnemy.transform.position);
            }
            else
            {
                agent.ResetPath(); // Clear the path so they don't move while shooting.
                if (shootTimer >= shootInterval)
                {
                    ShootLasers(currentEnemy.transform.position + shootOffset, currentEnemy.transform);
                    shootTimer = 0;
                }
            }
            
            // yield return null pauses execution for one frame.
            yield return null;
        }
        currentEnemy = null;
        SetState(State.Idle);
    }

    void Update()
    {
        // Send current speed of agent to movement animation every frame.
        anim.SetFloat("VerticalSpeed", agent.velocity.magnitude);
	}

    void LookForOutpost()
    {
        int r = Random.Range(0, GameManager.instance.outposts.Length);
        currentOutpost = GameManager.instance.outposts[r];
    }

    void LookForHealthStation()
    {
        int r = Random.Range(0, GameManager.instance.stations.Length);
        currentStation = GameManager.instance.stations[r];
    }

    void LookForEnemy()
    {
        Collider[] surroundingColliders = Physics.OverlapSphere(transform.position, range);
        foreach(Collider c in surroundingColliders)
        {
            Unit otherUnit = c.GetComponent<Unit>();
            if (otherUnit !=  null && otherUnit.team != team && otherUnit.health > 0 
                && CanSee(otherUnit.transform.position + shootOffset, otherUnit.transform))
            {
                currentEnemy = otherUnit;
                SetState(State.ChasingEnemy);
                return; // Enemy found, don't need to keep searching.
            }
        }
    }

    protected override void Die()
    {
        base.Die();
        StopAllCoroutines();
        agent.Stop(); // Stops the naveMesh agent from moving to objectives.
        Destroy(GetComponent<Collider>());
    }
}
