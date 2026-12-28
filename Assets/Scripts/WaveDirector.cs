using System;
using UnityEngine;

public class WaveDirector : MonoBehaviour
{
    public event Action<int, int> OnWaveBegin;
    public event Action OnWaveClear;
    public event Action OnAllWavesCleared;
    public event Action<int> OnRemainingEnemiesChanged;
    public event Action<float> OnRestTimeChanged;
    
    [SerializeField] Wave[] waves;
    [SerializeField] EnemySpawner spawner;
    [SerializeField] EnemyRegistry registry;
    
    int currentWaveIndex;
    int totalSpawnCount;
    int lastRemainingCount = -1;
    
    float spawnTimer;
    float restTimer;

    bool isResting;
    bool finished;
    
    void OnEnable() => GameFlow.OnGameStateChanged += HandleGameStateChanged;

    void OnDisable() => GameFlow.OnGameStateChanged -= HandleGameStateChanged;

    void Start() {
        if (waves.Length > 0)
            BeginWave(0);
    }

    void Update() {
        // 所有波次结束
        if (finished || currentWaveIndex >= waves.Length)
            return;

        // 波间休整
        if (isResting) {
            restTimer -= Time.deltaTime;
            OnRestTimeChanged?.Invoke(restTimer);

            // 休整结束
            if (restTimer <= 0f) {
                isResting = false;
                BeginWave(currentWaveIndex + 1);
            }
            
            return;
        }
        
        // 更新刷怪逻辑
        WaveSpawnTick();
    }

    void WaveSpawnTick() {
        Wave wave = waves[currentWaveIndex];

        NotifyRemainingEnemies();

        // 本波已经刷够数量，等待敌人全部死亡
        if (totalSpawnCount >= wave.TotalSpawn) {
            if (registry.AliveCount == 0)
                BeginRest();
            
            return;
        }
        
        spawnTimer -= Time.deltaTime;

        // 等待刷怪间隔，或等待场上腾出位置
        if (spawnTimer > 0f || registry.AliveCount >= wave.AliveCount) 
            return;
        
        spawner.SpawnZombie();
        totalSpawnCount++;
        spawnTimer = wave.SpawnInterval;
    }
    
    void HandleGameStateChanged(GameState state) {
        enabled =
            state is GameState.Playing or GameState.WaveClear;
    }

    void BeginRest() {
        // 最后一波完成，游戏胜利
        if (currentWaveIndex >= waves.Length - 1) {
            finished = true;
            OnAllWavesCleared?.Invoke();
            return;
        }

        isResting = true;
        restTimer = waves[currentWaveIndex].restDuration;
        
        OnRestTimeChanged?.Invoke(restTimer);
        OnWaveClear?.Invoke();
    }

    void BeginWave(int index) {
        currentWaveIndex = index;
        totalSpawnCount = 0;
        spawnTimer = 0f;

        lastRemainingCount = -1;

        OnWaveBegin?.Invoke(currentWaveIndex, waves.Length);
        NotifyRemainingEnemies();
    }

    void NotifyRemainingEnemies() {
        int remaining = waves[currentWaveIndex].TotalSpawn
                        - totalSpawnCount
                        + registry.AliveCount;

        if (remaining == lastRemainingCount) 
            return;

        lastRemainingCount = remaining;
        OnRemainingEnemiesChanged?.Invoke(remaining);
    }
}

[Serializable]
public struct Wave
{
    public int TotalSpawn;
    public float SpawnInterval;
    public int AliveCount;
    public float restDuration;
}