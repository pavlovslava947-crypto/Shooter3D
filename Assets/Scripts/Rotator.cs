using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;
    
    void Update()
    {
        Vector3 dir = new Vector3(0f, 1f * _rotationSpeed *  Time.deltaTime, 0f).normalized;
        transform.Rotate(dir);
    }
}
