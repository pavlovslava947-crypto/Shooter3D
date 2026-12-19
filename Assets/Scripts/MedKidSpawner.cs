using UnityEngine;

public class MedKidSpawner : MonoBehaviour
{
    [SerializeField] private PlayerTreatment _kidPrefab;
    [SerializeField] private Transform[] _spawmPoints;
    [SerializeField] private float _maxTime = 5f;
    [SerializeField] private int _kidToSpawn = 0;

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
        _kidToSpawn++;

        for (int i = 0; i < _kidToSpawn; i++)
        {
            int index = Random.Range(0, _spawmPoints.Length);
            PlayerTreatment newKid = Instantiate(_kidPrefab, _spawmPoints[index].position, Quaternion.identity);
        }
    }
}
