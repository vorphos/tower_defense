using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
   [SerializeField] private GameManager gameManager;
   [SerializeField] private Waypoints waypoints;
   
   private LevelData _levelData;
   private float _countdown;
   
   private int _currentWave = 0;
   private int _enemiesAlive = 0;
   private bool _isSpawning = false;

   private void Start()
   {
       _levelData = gameManager.GetLevel();
       _countdown = _levelData.GetFirstCountdown();
   }
   
   public int GetWaveNumber()
   {
       return _currentWave;
   }
   
   public int GetWaveCount()
   {
       return _levelData.GetWaveCount();
   }

   public int GetEnemiesAlive()
   {
       return _enemiesAlive;
   }
   
   public float GetCountDown()
   {
       return _countdown;
   }
   
  
    public void EnemiesRemoved()
    {
        _enemiesAlive--;
    }

    private void Update()
    {
        if (gameManager.IsGameOver()) return;
        if (_isSpawning || _enemiesAlive > 0) return;
        
        if (_currentWave >= _levelData.GetWaveCount())
        {
         gameManager.EndGame(true);
         return;
        }
        
        _countdown -= Time.deltaTime;
        if (_countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            _countdown = _levelData.GetTimeBetweenWaves();
        }
        
    }
    
    public void StartWaveNow()
    {
        if (!IsWaiting())
        {
            return;
        }
        _countdown = 0f;
    }

    public bool IsWaiting()
    {
        return !_isSpawning && _enemiesAlive == 0 && _currentWave < _levelData.GetWaveCount();
    }

    private IEnumerator SpawnWave()
    {
        _isSpawning = true;
        WaveData wave = _levelData.GetWave(_currentWave);
        _currentWave++;

        foreach (WaveGroup group in wave.GetGroups())
        {
            for (int i = 0; i < group.GetCount(); i++)
            {
                SpawnEnemy(group.GetEnemy());
                yield return new WaitForSeconds(group.GetSpawnInterval());
            }
        }
        
        _isSpawning = false;
        
    }

    private void SpawnEnemy(EnemyData data)
    {
        Transform start = waypoints.GetPoint(0);
        GameObject enemyObj = Instantiate(data.GetPrefab(), start.position, start.rotation);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(gameManager, this, waypoints, data);

        _enemiesAlive++;
    }
}
