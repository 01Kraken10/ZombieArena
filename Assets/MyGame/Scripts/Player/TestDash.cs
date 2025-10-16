using UnityEngine;

public class TestDash : MonoBehaviour
{
    public float DashForce;
    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        if( Input.GetKeyDown(KeyCode.F))
        {
            Dash();
        }
    }
    void Dash()
    {
        rb.AddForce(transform.forward * DashForce, ForceMode.Acceleration);
    }
}
