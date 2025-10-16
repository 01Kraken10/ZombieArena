using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ZombieMove : MonoBehaviour
{
    public Transform Player;
    public float EnemySpeed;
    public float AttackDistance;
    public float RotationSpeed;
    public float RandomSpeed;
    public Rigidbody rb;
    public void Initialize(Transform _player)
    {
        Player = _player;
        EnemySpeed = Random.Range(EnemySpeed - RandomSpeed, EnemySpeed + RandomSpeed);
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Vector3.Distance(transform.position, Player.position) > AttackDistance)
        {
            Vector3 lookDir = (Player.position - transform.position).normalized;
            lookDir.y = 0f;
            //transform.position = Vector3.MoveTowards(
            //    transform.position,
            //    Player.position,
            //    EnemySpeed * Time.deltaTime
            //);
            Vector3 direction = (Player.position - transform.position).normalized;
            Vector3 nextPosition = rb.position + direction * EnemySpeed * Time.fixedDeltaTime;

            rb.MovePosition(nextPosition);

            if (lookDir != Vector3.zero)
            {
                Quaternion targerRotation = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targerRotation, RotationSpeed * Time.deltaTime);
            }
        }

    }
}
