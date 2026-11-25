using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private EnemyData data;                     // les stats de ce type d'ennemi (partagées)
    private int health;                         // SA vie à lui (chaque ennemi a la sienne)

    private GameManager _gameManager;
    private WaveManager _waveManager;
    private Waypoints _waypoints;

    private int _waypointsIndex = 0;
    private bool _isDead = false;

    public void Init(GameManager newGameManager, WaveManager newWaveManager, Waypoints newWaypoints, EnemyData  newData)
    {
        _gameManager = newGameManager;
        _waveManager = newWaveManager;
        _waypoints = newWaypoints;
        
        data = newData;
        health = data.GetMaxHealth();
    }

    private void Update()
    {
        if (_isDead)
        {
            return;
        }
        Transform target = _waypoints.GetPoint(_waypointsIndex);

        transform.position = Vector3.MoveTowards(transform.position, target.position, data.GetSpeed() * Time.deltaTime);
        transform.LookAt(target.position);

        if (Vector3.Distance(transform.position, target.position) <= 0.05f)
        {
            _waypointsIndex++;

            if (_waypointsIndex >= _waypoints.GetCount())
            {
                ReachEnd();
            }
        }


    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _isDead = true;
        _gameManager.AddMoney(data.GetReward());
        _waveManager.EnemiesRemoved();
        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        _isDead = true;
        _gameManager.LoseLife(data.GetDamage());
        _waveManager.EnemiesRemoved();
        Destroy(gameObject);
    }
}        

