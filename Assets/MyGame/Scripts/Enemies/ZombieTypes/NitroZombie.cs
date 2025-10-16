using System.Collections;
using UnityEngine;
using UshiSoft.UACPF;

public class NitroZombie : ZombieHp
{
    public Rigidbody PlayerRb; //мне просто лень менять Rigidbody на SimpleCarController
                               //че приебался
    public float NitroTime;
    public ParticleSystem BoostParticle;
    protected override void Die()
    {
        base.Die(); // вызвать стандартную смерть

        PlayerRb.gameObject.GetComponent<SimpleCarController>().StartBoost(NitroTime);
        BoostParticle.Play();
    }
}
