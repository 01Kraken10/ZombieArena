using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float RotateSpeed;
    [SerializeField] Vector3 RotateDirection;
    void Update()
    {
        transform.Rotate(RotateDirection * RotateSpeed);
    }
}
