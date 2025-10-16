using Unity.Burst.CompilerServices;
using UnityEngine;

public class FrontSaw : MonoBehaviour
{
    public string EnemyTag;
    public float SawDamage; 
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == EnemyTag)
        {
            //other.gameObject.GetComponent<ZombieHp>().TakeDamage(SawDamage);
            IDamageable damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(SawDamage);
            }
        }
    }
}
