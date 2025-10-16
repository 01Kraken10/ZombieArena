using UnityEngine;

public class SpikyZombie : ZombieHp
{
    public FuelController fuelController;
    public float DamageForce;
    protected override void Die()
    {
        base.Die(); // вызвать стандартную смерть

        fuelController.AddFuel(-DamageForce);
    }
}
