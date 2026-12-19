using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private LayerMask _playerMask;
    [SerializeField] private float _maxTime = 5f;
    [SerializeField] private float _playerDetactionDistance = 100f;
    private enum State
    {
        Patrol,
        Chase

    };
    private NavMeshAgent _agent;
    private State _state;
    private float _timer;
    private float _patrolSpeed;
    private Transform[] _patrolPoints;

    public event Action<IDamageble> PlayerAttack;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        InitPatrolPoints();
    }

    private void Start()
    {
        _timer = _maxTime;
        _patrolSpeed = _agent.speed;
        _state = State.Patrol;
        GoToNextPatrolPoint();
    }

    private void Update()
    {
        if(_timer > 0)
        {
            _timer -= Time.deltaTime;
        }

        if(_timer <= 0)
        {
            GoToNextPatrolPoint();
            _timer = _maxTime;
        }
    }

    private void InitPatrolPoints()
    {
        GameObject[] patrolObjects = GameObject.FindGameObjectsWithTag("Patrol");
        _patrolPoints = new Transform[patrolObjects.Length];

        for (int i = 0; i < patrolObjects.Length; i++)
        {
            _patrolPoints[i] = patrolObjects[i].transform;
        }
    }

    private void GoToNextPatrolPoint()
    {
        int index = UnityEngine.Random.Range(0, _patrolPoints.Length);

        if (NavMesh.SamplePosition(_patrolPoints[index].position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            _agent.SetDestination(hit.position);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 dir = (other.transform.position - transform.position).normalized;

            Ray ray = new Ray(transform.position, dir);

            Debug.DrawRay(transform.position, dir * _playerDetactionDistance);

            if (Physics.Raycast(ray, out RaycastHit hit, _playerDetactionDistance, _playerMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.TryGetComponent<IDamageble>(out var damageble))
                {
                    PlayerAttack?.Invoke(damageble);
                    MoveToPlayer(hit.collider.transform.position);
                    Debug.Log("Урон есть");
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _agent.speed = _patrolSpeed;
            GoToNextPatrolPoint();
        }

        
    }

    private void MoveToPlayer(Vector3 playerPos)
    {
        _state = State.Chase;

        _agent.speed = 2f;
        _agent.SetDestination(playerPos);
    }
}
