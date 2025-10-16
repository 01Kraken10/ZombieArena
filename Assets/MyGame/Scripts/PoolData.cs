using UnityEngine;

[CreateAssetMenu(menuName = "Pooling/Pool Object Config")]
public class PoolData : ScriptableObject
{
    public string PoolID;
    public GameObject PoolObject;
    public int PoolScale;
}
