using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyPrefab;
    [SerializeField] private Transform[] _spawmPoints;
    [SerializeField] private float _maxTime = 5f;
    [SerializeField] private int _enemyToSpawn = 0;

    private float _timer;

    void Start()
    {
        _timer = _maxTime;
        Spawn();
    }


    void Update()
    {
        if (_timer > 0)
        {
            _timer -= Time.deltaTime;
        }

        if (_timer <= 0)
        {
            Spawn();
            _timer = _maxTime;
        }
    }

    private void Spawn()
    {
        _enemyToSpawn++;

        for(int i = 0; i < _enemyToSpawn; i++)
        {
            int index = Random.Range(0, _spawmPoints.Length);
            EnemyAI newEnemy = Instantiate(_enemyPrefab, _spawmPoints[index].position, Quaternion.identity);
        }
    }
}
