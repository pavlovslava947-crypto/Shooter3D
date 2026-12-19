using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class EnemyAttacker : MonoBehaviour
{
    [SerializeField] private float _damage = 20f;
    [SerializeField] private float _attackColldown = 2.5f;

    private EnemyAI _enemyAI;
    private float _nextAttackTime;

    private void Awake()
    {
        _enemyAI = GetComponent<EnemyAI>();
    }
    void Start()
    {
        _enemyAI.PlayerAttack += OnPlayerAttack;
    }

    private void OnDisable()
    {
        _enemyAI.PlayerAttack -= OnPlayerAttack;
    }

    private void OnPlayerAttack(IDamageble target)
    {
        if (Time.time < _nextAttackTime) return;

        _nextAttackTime = Time.time + _attackColldown;

        target.TakeDamage(_damage);
    }
    
}
