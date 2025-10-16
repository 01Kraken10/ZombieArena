using UnityEngine;

[CreateAssetMenu(fileName = "New Wave", menuName = "Zombie/Wave Data")]
public class WaveData : ScriptableObject
{
    [System.Serializable]
    public class ZombieType
    {
        public string PoolName;
        public int ZombieCount;
    }

    public ZombieType[] ZombieTypes;
    public float SpawnInterval;
    public float TimeTimeToNextWave;
}
