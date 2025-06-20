using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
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

    Dictionary<GameObject, UI_Indicator> _usePhoneIndicators = new Dictionary<GameObject, UI_Indicator>();

    public override void Init()
    {
        Managers.Event.Subscribe(Define.Events.CustomerUsePhoneEnter, OnCustomerUsePhoneEnter);

        GameObject worldEventIndicatorObject = Get<GameObject>((int)GameObjects.WorldEventIndicator);
        UI_Indicator worldEventIndicator = worldEventIndicatorObject.GetComponent<UI_Indicator>();
        worldEventIndicator.Color = Color.red;

        GameObject upgradeIndicatorObject = Get<GameObject>((int)GameObjects.UpgradeIndicator);
        UI_Indicator upgradeIndicator = upgradeIndicatorObject.GetComponent<UI_Indicator>();
        upgradeIndicator.Color = Color.red;


        GameObject missionHandlerObject = GameObject.Find("@MissionHandler");
        
    }

    public void OnCustomerUsePhoneEnter()
    {
        List<CustomerController> customers = Managers.Customer.FindCustomers(
            (CustomerController customer) =>
            customer.State == Define.State.UsePhone && customer.gameObject.activeInHierarchy);

        foreach (CustomerController customer in customers)
        {
            if (_usePhoneIndicators.ContainsKey(customer.gameObject))
            {
                continue;
            }

            GameObject indicatorObject = Managers.Resource.Instantiate("UI/Scene/UI_Indicator");
            UI_Indicator indicator = indicatorObject.GetComponent<UI_Indicator>();
            indicator.transform.SetParent(transform);
            indicator.transform.localPosition = Vector3.zero;

            indicator.Color = Color.blue;
            indicator.Target = customer.gameObject;
            indicator.gameObject.SetActive(true);

            customer.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
            customer.Events[CreatureController.EventType.UsePhoneFinished] += OnUsePhoneFinished;

            _usePhoneIndicators.Add(customer.gameObject, indicator);

            break;
        }
    }

    private void OnUsePhoneFinished(CreatureController creature)
    {
        GameObject gameObject = creature.gameObject;

        if(_usePhoneIndicators.TryGetValue(gameObject, out UI_Indicator indicator) == true)
        {
            creature.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
            _usePhoneIndicators.Remove(creature.gameObject);
            Managers.Resource.Destroy(indicator.gameObject, 0f);
        }
    }
}
