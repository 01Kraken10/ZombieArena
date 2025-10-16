using UnityEngine;
using UnityEngine.UI;
using UshiSoft.UACPF;

public class FuelController : MonoBehaviour
{
    public float MaxFuel;
    public float CurentFuel;
    float FuelChangeSpeed;
    CarControllerBase CarController;
    public float MoveFuelChangeSpeed, StoppedFuelChangeSpeed;
    public Transform FuelImg;
    private void Awake()
    {
        CurentFuel = MaxFuel;
        CarController = GetComponent<CarControllerBase>();
    }
    private void Update()
    {
        if(CarController.Speed > 1)
        {
            FuelChangeSpeed = MoveFuelChangeSpeed;            
        }
        else if (CarController.Speed <= 1)
        {
            FuelChangeSpeed = StoppedFuelChangeSpeed;
        }

        CurentFuel -= FuelChangeSpeed * Time.deltaTime;
        CurentFuel = Mathf.Max(CurentFuel, 0f);

        FuelImg.localScale = new Vector3(CurentFuel/MaxFuel, 1, 1);

        if (CurentFuel <= 0)
        {
            RoundController.Instance.Lose();
        }
    }
    public void AddFuel(float _fuel)
    {
        CurentFuel += _fuel;
        CurentFuel = Mathf.Clamp(CurentFuel, 0, MaxFuel);
    }
}
