using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    public WaveData[] AllWaves;
    public Transform[] ZombieSpawnPoints;
    [SerializeField] WaveData CurrentWave;
    [SerializeField] float timer;
    [SerializeField] List<string> ZombieQueue = new List<string>();
    public bool IsWaveStarted;
    public float FirstWaveDelay;
    bool IsFirstWaveStarted;
    public Transform Player;
    float waveCooldown;
    public static int AliveZombieCount = 0;

    [Header("ZombieTypeLinks")]
    public FuelController fuelController;
    public Rigidbody PlayerRb;
    public ParticleSystem DashParticles;
    public GameObject MagnetParticles;


    void Start()
    {
        Invoke(nameof(StartFirstWave), FirstWaveDelay);
    }

    void StartFirstWave()
    {
        ChooseWave();
        StartWave(CurrentWave);
        IsFirstWaveStarted = true;
    }

    void Update()
    {
        if (!IsFirstWaveStarted) return;

        if (!IsWaveStarted)
        {
            StartWave(CurrentWave);
        }

        if (ZombieQueue.Count > 0)
        {
            timer += Time.deltaTime;
            if (timer >= CurrentWave.SpawnInterval)
            {
                SpawnZombie(ZombieQueue[0]);
                ZombieQueue.RemoveAt(0);
                timer = 0;
            }
        }
        else
        {
            waveCooldown -= Time.deltaTime;
            if (waveCooldown <= 0)
            {
                ChooseWave();
                IsWaveStarted = false;
                StartWave(CurrentWave);
            }
        }
    }

    void ChooseWave()
    {
        CurrentWave = AllWaves[Random.Range(0, AllWaves.Length)];
        waveCooldown = CurrentWave.TimeTimeToNextWave;
    }

    void StartWave(WaveData wave)
    {
        ZombieQueue.Clear();
        foreach (var zombieType in wave.ZombieTypes)
        {
            for (int i = 0; i < zombieType.ZombieCount; i++)
            {
                ZombieQueue.Add(zombieType.PoolName);
            }
        }
        Shuffle(ZombieQueue);
        IsWaveStarted = true;
    }

    void Shuffle(List<string> massive)
    {
        for (int i = 0; i < massive.Count; i++)
        {
            string selected = massive[i];
            int randomIndex = Random.Range(0, massive.Count);
            massive[i] = massive[randomIndex];
            massive[randomIndex] = selected;
        }
    }

    void SpawnZombie(string poolId)
    {
        if (AliveZombieCount <= 75)
        {
            Debug.Log(AliveZombieCount);
            Transform spawnPoint = ZombieSpawnPoints[Random.Range(0, ZombieSpawnPoints.Length)];
            GameObject zombie = ObjectPool.Instance.GetObject(poolId);
            zombie.transform.position = spawnPoint.position;
            zombie.GetComponent<ZombieController>().Initialize(Player, fuelController, this.PlayerRb, DashParticles, MagnetParticles);
            AliveZombieCount++;
        }
    }
}
