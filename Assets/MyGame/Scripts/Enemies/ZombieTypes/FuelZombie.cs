using UnityEngine;

public class FuelZombie : ZombieHp
{
    public FuelController fuelController;
    public float AddedFuel;
    protected override void Die()
    {
        base.Die(); // вызвать стандартную смерть

        fuelController.AddFuel(AddedFuel);
    }
}
