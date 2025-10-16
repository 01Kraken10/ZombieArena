using UnityEngine;

public class MagnetZombie : ZombieHp
{
    bool IsMagnetting;
    public float MagnetRadius;
    public LayerMask CoinsLayer;
    public float MagnetForce;
    public Vector3 MagnetCenterOffset;
    public GameObject MagnetEffect;
    Vector3 StartPosition;
    private void Start()
    {
        StartPosition = transform.position;
    }
    void Update()
    {
        if(IsMagnetting)
        {
            Collider[] Coins = Physics.OverlapSphere(StartPosition, MagnetRadius, CoinsLayer);
            foreach(Collider coin in Coins)
            {
                coin.transform.position = Vector3.MoveTowards(coin.transform.position, StartPosition + MagnetCenterOffset, MagnetForce);
            }
        }
    }
    protected override void Die()
    {
        base.Die(); // вызвать стандартную смерть
        StartPosition = transform.position;
        IsMagnetting = true;
        GameObject SpawnedEffect = Instantiate(MagnetEffect, StartPosition, Quaternion.identity);
        Destroy(SpawnedEffect, 5f);

    }
}
