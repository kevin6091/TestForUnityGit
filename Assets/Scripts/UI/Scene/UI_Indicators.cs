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
    }

    public void OnCustomerUsePhoneEnter()
    {
        List<CustomerController> customers = Managers.Customer.FindCustomers((CustomerController customer) => true);

        foreach (CustomerController customer in customers)
        {
            if (customer == null ||
                customer.gameObject.activeInHierarchy == false)
            {
                continue;
            }

            if (customer.State == Define.State.UsePhone)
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
    }

    private void OnUsePhoneFinished(CreatureController creature)
    {
        CustomerController eraseCustomer = null;
        UI_Indicator eraseIndicator = null;
        foreach(KeyValuePair<GameObject, UI_Indicator> pair in _usePhoneIndicators)
        {
            GameObject gameObject = pair.Key;
            CustomerController customer = gameObject.GetComponent<CustomerController>();    

            if(customer.State != Define.State.UsePhone)
            {
                eraseCustomer = customer;
                eraseIndicator = pair.Value;
                break;
            }
        }

        if(eraseCustomer != null)
        {
            eraseCustomer.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
            _usePhoneIndicators.Remove(eraseCustomer.gameObject);
            Managers.Resource.Destroy(eraseIndicator.gameObject, 0f);
        }
    }
}
