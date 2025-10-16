using UnityEngine;

public class ZombieController : MonoBehaviour
{
    public ZombieMove zombieMove;
    public ZombieHp zombieHp;
    public float ZombieScore;
    public string ZombieID;
    public string DropPoolName;
    public Vector3 DropSpawnOffset;
    public Vector3 DropThrowForce;

    public Transform MainHips;
    Vector3 MainHipsPosition;
    public void Initialize(Transform _player, FuelController _fuelController = null, Rigidbody _playerRb = null, ParticleSystem _dashParticles = null, GameObject _magnetEffect = null)
    {
        MainHipsPosition = MainHips.localPosition;
        zombieMove.Initialize(_player);
        zombieHp.Initialize(this, _fuelController, _playerRb, _dashParticles, _magnetEffect); // ѕередаЄм ссылку на FuelController (может быть null)
    }
    private void Update()
    {
        if(MainHips.localPosition != MainHipsPosition && zombieHp.CurrentHp > 0)
        {
            MainHips.localPosition = MainHipsPosition;
        }
    }
    public void OnSpawn()
    {
        zombieMove.enabled = true;
        
    }
    public void OnDeath()
    {
        MainHips.localPosition = MainHipsPosition;
        GameManager.Instance.AddScore(ZombieScore);
        zombieMove.enabled = false;
        Invoke(nameof(ReturnToPool), 5f);
        GameObject CurrentDrop = ObjectPool.Instance.GetObject(DropPoolName);
        CurrentDrop.transform.position = transform.position + DropSpawnOffset;
        float RandomDirection = Random.Range(-1f, 1f);
        CurrentDrop.GetComponent<Rigidbody>().AddForce(new Vector3(RandomDirection * DropThrowForce.x, DropThrowForce.y, RandomDirection * DropThrowForce.z), ForceMode.Impulse);
    }
    void ReturnToPool()
    {
        ObjectPool.Instance.Return(ZombieID, gameObject);
    }
}

