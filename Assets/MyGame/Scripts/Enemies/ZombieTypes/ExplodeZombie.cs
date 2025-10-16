using UnityEngine;

public class ExplodeZombie : ZombieHp
{
    public GameObject ExplodeObject;
    protected override void Die()
    {
        base.Die(); // вызвать стандартную смерть

        Instantiate(ExplodeObject, transform.position, Quaternion.identity);
    }
}
