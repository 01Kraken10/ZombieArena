using UnityEngine;

public class Coins : MonoBehaviour
{
    public int CoinPrice;
    public string PoolName;
    public bool IsPicked;
    private void OnEnable()
    {
        IsPicked = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player" && !IsPicked)
        {
            MoneyManager.instance.AddMoney(CoinPrice);
            ObjectPool.Instance.Return(PoolName, gameObject);
            IsPicked = true;
        }
    }
}
