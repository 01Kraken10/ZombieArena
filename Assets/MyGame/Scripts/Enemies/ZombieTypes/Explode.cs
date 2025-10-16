using UnityEngine;

public class Explode : MonoBehaviour
{
    public float ExplodeRange;
    public LayerMask EnemiesLayer;
    private void Start()
    {
        Collider[] Enemies = Physics.OverlapSphere(transform.position, ExplodeRange, EnemiesLayer);
        for (int i = 0; i < Enemies.Length; i++)
        {
            Enemies[i].GetComponent<ZombieHp>().TakeDamage(1000);
        }
    }
    private void Update()
    {
        Destroy(gameObject, 3);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position, ExplodeRange);
        Gizmos.color = Color.yellow;
    }
}
