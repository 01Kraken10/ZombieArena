using UnityEngine;

public class GoldZombie : ZombieHp
{
    protected override void Die()
    {
        base.Die(); // вызвать стандартную смерть

        MoneyManager.instance.MoneyEvent();
    }
}
