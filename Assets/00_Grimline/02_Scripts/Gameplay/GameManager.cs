using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Grimline.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        [Serializable]
        private sealed class Wave
        {
            [SerializeField] private int enemyCount = 20;
            [SerializeField] private GameObject[] enemyPrefabs = new GameObject[0];

            public int EnemyCount => enemyCount;
            public GameObject[] EnemyPrefabs => enemyPrefabs;
        }

        [SerializeField] private float waveDurationSeconds = 180f;
        [SerializeField] private int maxAliveEnemies = 6;
        [SerializeField] private float spawnIntervalSeconds = 5f;
        [SerializeField] private float nextWaveDelaySeconds = 5f;
        [SerializeField] private GameObject[] spawnPoints;
        [SerializeField] private Wave[] waves;

        public static GameManager Instance { get; private set; }
        public int CurrentWaveIndex => currentWaveIndex;
        public int CurrentStageNumber => currentWaveIndex + 1;
        public int TotalWaveStages => waves.Length;
        public bool IsWaitingForNextWave => isWaitingForNextWave;
        public bool IsPlayerDefeated => isPlayerDefeated;
        public float CurrentWaveRemainingSeconds => isPlayerDefeated
            ? playerDefeatRemainingSeconds
            : isWaveRunning
                ? Mathf.Max(0f, waveEndTime - Time.time)
                : 0f;
        public float NextWaveRemainingSeconds => isWaitingForNextWave ? Mathf.Max(0f, nextWaveStartTime - Time.time) : 0f;
        public PlayerCharacter Player => player;

        public event Action<int> WaveStarted;
        public event Action<int> WaveCompleted;
        public event Action<int> WaveFailed;
        public event Action AllWavesCompleted;

        private readonly List<Entry> activeEnemies = new();
        private readonly Dictionary<Entry, (Action diedHandler, int spawnPointIndex, EnemyController controller)> activeEnemyLookup
            = new Dictionary<Entry, (Action diedHandler, int spawnPointIndex, EnemyController controller)>();
        private PlayerCharacter player;
        private int currentWaveIndex;
        private int spawnedEnemyCount;
        private int defeatedEnemyCount;
        private float waveEndTime;
        private float nextSpawnTime;
        private float nextWaveStartTime;
        private bool isWaveRunning;
        private bool isWaitingForNextWave;
        private bool isPlayerDefeated;
        private float playerDefeatRemainingSeconds;
        private Wave CurrentWave => waves[currentWaveIndex];

        private void Awake()
        {
            Instance = this;
        }

        private void OnDisable()
        {
            player.Entry.Died -= HandlePlayerDied;
            Instance = null;
        }

        private async void Start()
        {
            while (SceneManager.GetActiveScene() != gameObject.scene)
                await Awaitable.NextFrameAsync();

            StartWaves();
        }

        private void Update()
        {
            if (isWaitingForNextWave)
            {
                if (Time.time >= nextWaveStartTime)
                    StartWave(currentWaveIndex + 1);

                return;
            }

            if (!isWaveRunning)
                return;

            TickEnemySpawning();

            if (defeatedEnemyCount >= CurrentWave.EnemyCount)
            {
                CompleteCurrentWave();
                return;
            }

            if (Time.time >= waveEndTime)
                FailCurrentWave();
        }

        private void StartWaves()
        {
            currentWaveIndex = 0;
            isWaitingForNextWave = false;
            isPlayerDefeated = false;
            StartWave(currentWaveIndex);
        }

        public void RegisterPlayer(PlayerCharacter playerCharacter)
        {
            player = playerCharacter;
            player.Entry.Died += HandlePlayerDied;
        }

        private void StartWave(int waveIndex)
        {
            currentWaveIndex = Mathf.Clamp(waveIndex, 0, waves.Length - 1);
            ValidateWaveConfiguration(CurrentWave);
            spawnedEnemyCount = 0;
            defeatedEnemyCount = 0;
            waveEndTime = Time.time + waveDurationSeconds;
            nextSpawnTime = Time.time;
            isWaveRunning = true;
            isWaitingForNextWave = false;

            SpawnInitialEnemies();
            WaveStarted?.Invoke(currentWaveIndex);
        }

        private void SpawnInitialEnemies()
        {
            int spawnCount = Mathf.Min(CurrentWave.EnemyCount, maxAliveEnemies);

            for (int i = 0; i < spawnCount; i++)
                SpawnEnemy();

            nextSpawnTime = Time.time + spawnIntervalSeconds;
        }

        private void TickEnemySpawning()
        {
            if (spawnedEnemyCount >= CurrentWave.EnemyCount || activeEnemies.Count >= maxAliveEnemies)
                return;

            if (Time.time < nextSpawnTime)
                return;

            SpawnEnemy();
            nextSpawnTime = Time.time + spawnIntervalSeconds;
        }

        private void SpawnEnemy()
        {
            GameObject[] enemyPrefabs = CurrentWave.EnemyPrefabs;

            List<int> validIndices = new();
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (!IsSpawnPointBlocked(i))
                    validIndices.Add(i);
            }

            if (validIndices.Count == 0)
                return;

            int spawnPointIndex = validIndices[UnityEngine.Random.Range(0, validIndices.Count)];
            int enemyPrefabIndex = UnityEngine.Random.Range(0, enemyPrefabs.Length);
            GameObject spawnPoint = spawnPoints[spawnPointIndex];
            GameObject enemyInstance = Instantiate(
                enemyPrefabs[enemyPrefabIndex],
                spawnPoint.transform.position,
                spawnPoint.transform.rotation);

            enemyInstance.TryGetComponent<Entry>(out var entry);
            enemyInstance.TryGetComponent<EnemyController>(out var controller);
            Action diedHandler = () => HandleEnemyDied(entry);
            activeEnemyLookup.Add(entry, (diedHandler, spawnPointIndex, controller));
            entry.Died += diedHandler;
            activeEnemies.Add(entry);
            spawnedEnemyCount++;
        }

        private bool IsSpawnPointBlocked(int spawnPointIndex)
        {
            foreach (var enemy in activeEnemyLookup.Values)
            {
                if (enemy.spawnPointIndex == spawnPointIndex && !enemy.controller.HasMoved)
                    return true;
            }

            return false;
        }

        private void ValidateWaveConfiguration(Wave wave)
        {
            if (spawnPoints.Length == 0)
                throw new InvalidOperationException("GameManager needs at least one spawn point for the wave system.");

            if (wave.EnemyPrefabs.Length == 0)
                throw new InvalidOperationException($"Wave {currentWaveIndex + 1} needs at least one enemy prefab.");
        }

        private void HandleEnemyDied(Entry enemy)
        {
            var activeEnemy = activeEnemyLookup[enemy];
            enemy.Died -= activeEnemy.diedHandler;
            activeEnemyLookup.Remove(enemy);
            activeEnemies.Remove(enemy);
            defeatedEnemyCount++;
        }

        private void HandlePlayerDied()
        {
            isPlayerDefeated = true;
            playerDefeatRemainingSeconds = isWaitingForNextWave
                ? Mathf.Max(0f, nextWaveStartTime - Time.time)
                : isWaveRunning
                    ? Mathf.Max(0f, waveEndTime - Time.time)
                    : 0f;
            isWaveRunning = false;
            isWaitingForNextWave = false;
        }

        private void CompleteCurrentWave()
        {
            isWaveRunning = false;
            player.Entry.Heal(3);
            WaveCompleted?.Invoke(currentWaveIndex);

            int nextWaveIndex = currentWaveIndex + 1;
            if (nextWaveIndex >= waves.Length)
            {
                AllWavesCompleted?.Invoke();
                return;
            }

            isWaitingForNextWave = true;
            nextWaveStartTime = Time.time + nextWaveDelaySeconds;
        }

        private void FailCurrentWave()
        {
            isWaveRunning = false;
            isWaitingForNextWave = false;

            ClearActiveEnemies();
            WaveFailed?.Invoke(currentWaveIndex);
        }

        private void ClearActiveEnemies()
        {
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                Entry enemy = activeEnemies[i];
                enemy.Died -= activeEnemyLookup[enemy].diedHandler;
                activeEnemyLookup.Remove(enemy);
                Destroy(enemy.gameObject);
            }

            activeEnemies.Clear();
            activeEnemyLookup.Clear();
        }
    }
}
