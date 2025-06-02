using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Indicators : UI_Base
{
    enum GameObjects
    {
        UpgradeIndicator,
        WorldEventIndicator,
    }

    private void Awake()
    {
        Bind<GameObject>(typeof(GameObjects));
    }

    public override void Init()
    {
        Managers.Event.Subscribe(Define.Events.CustomerUsePhone, OnCustomerUsePhone);

        GameObject worldEventIndicatorObject = Get<GameObject>((int)GameObjects.WorldEventIndicator);
        UI_Indicator worldEventIndicator = worldEventIndicatorObject.GetComponent<UI_Indicator>();
        worldEventIndicator.Color = Color.red;

        GameObject upgradeIndicatorObject = Get<GameObject>((int)GameObjects.UpgradeIndicator);
        UI_Indicator upgradeIndicator = upgradeIndicatorObject.GetComponent<UI_Indicator>();
        upgradeIndicator.Color = Color.red;
    }

    public void OnCustomerUsePhone()
    {
        GameObject indicatorObject = Get<GameObject>((int)GameObjects.WorldEventIndicator);
        indicatorObject.SetActive(true);

        CustomerController customer = Managers.Customer.FindCustomer((CustomerController customer) => customer.State == Define.State.UsePhone);

        if(customer != null )
        {
            indicatorObject.GetComponent<UI_Indicator>().Target = customer.gameObject;
        }
    }
}
