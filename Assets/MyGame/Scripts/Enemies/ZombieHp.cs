using UnityEngine;

public class ZombieHp : MonoBehaviour, IDamageable
{
    public float CurrentHp;
    public Rigidbody[] AllBones;
    public Animator animator;
    public Collider MyCollider;
    public ZombieController zombieController;
    public Material DieMaterial, AliveMaterial;
    public SkinnedMeshRenderer ZombieMesh;
    public Rigidbody MainRb;
    public Transform MainHips;
    Vector3 MainHipsPosition;
    public void Initialize(ZombieController _zombieController, FuelController _fuelController = null, Rigidbody _playerRigidbody = null, ParticleSystem _dashParticles = null, GameObject _magnetEffect = null)
    {
        AllBones = GetComponentsInChildren<Rigidbody>();
        animator = GetComponent<Animator>();
        MyCollider = GetComponent<Collider>();
        zombieController = _zombieController;

        // Если это FuelZombie, то инициализируем fuelController
        if (_fuelController != null && TryGetComponent<FuelZombie>(out var fuelZombie))
        {
            fuelZombie.fuelController = _fuelController;
        }
        if (_fuelController != null && TryGetComponent<SpikyZombie>(out var spikyZombie))
        {
            spikyZombie.fuelController = _fuelController;
        }
        if (_dashParticles != null && _playerRigidbody != null && TryGetComponent<NitroZombie>(out var nitroZombie))
        {
            
            nitroZombie.PlayerRb = _playerRigidbody;
            nitroZombie.BoostParticle = _dashParticles;
        }
        if (_magnetEffect != null && TryGetComponent<MagnetZombie>(out var magnetZombie))
        {
            magnetZombie.MagnetEffect = _magnetEffect;
        }
    }

    public void TakeDamage(float damage)
    {
        CurrentHp -= damage;
        if (CurrentHp <= 0)
        {
            Die();
        }
    }
    private void OnEnable()
    {
        MainRb.isKinematic = false;
        MainHips.position = MainHips.position;
        MyCollider.enabled = true;
        foreach (Rigidbody CurrentBone in AllBones)
        {
            CurrentBone.constraints = RigidbodyConstraints.FreezePositionX;
            CurrentBone.constraints = RigidbodyConstraints.FreezePositionZ;
            CurrentBone.constraints = RigidbodyConstraints.FreezeRotation;
        }

        GetComponent<ZombieController>().OnSpawn();
        ZombieMesh.material = AliveMaterial;
        animator.enabled = true;
        CurrentHp = 1;
    }
    protected virtual void Die()
    {
        MainRb.isKinematic = true;
        MainHipsPosition = MainHips.position;

        MyCollider.enabled = false;
        foreach (Rigidbody CurrentBone in AllBones)
        {
            CurrentBone.freezeRotation = false;
            CurrentBone.constraints = RigidbodyConstraints.None;
        }

        WaveController.AliveZombieCount--;

        GetComponent<ZombieController>().OnDeath();
        ZombieMesh.material = DieMaterial;

        animator.enabled = false;
    }
}
