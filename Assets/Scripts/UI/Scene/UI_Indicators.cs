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

    [SerializeField]
    List<Color> _colors;

    private void Awake()
    {
        Bind<GameObject>(typeof(GameObjects));
    }

    Dictionary<GameObject, UI_Indicator> _indicators = new Dictionary<GameObject, UI_Indicator>();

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

    public void AddUpgradeIndicator(GameObject targetObject)
    {
        if (_indicators.ContainsKey(targetObject))
        {
            return;
        }

        UI_Indicator indicator = CreateIndicator(targetObject, _colors[0]);
        if (indicator)
        {
            _indicators.Add(targetObject, indicator);
        }
    }

    public void RemoveUpgradeIndicator(GameObject targetObject)
    {
        if (_indicators.TryGetValue(gameObject, out UI_Indicator indicator) == true)
        {
            _indicators.Remove(targetObject.gameObject);
            Managers.Resource.Destroy(indicator.gameObject, 0f);
        }
    }

    public void OnCustomerUsePhoneEnter()
    {
        List<CustomerController> customers = Managers.Customer.FindCustomers(
            (CustomerController customer) =>
            customer.State == Define.State.UsePhone && customer.gameObject.activeInHierarchy);

        foreach (CustomerController customer in customers)
        {
            if (_indicators.ContainsKey(customer.gameObject))
            {
                continue;
            }

            UI_Indicator indicator = CreateIndicator(customer.gameObject, Color.blue);

            customer.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
            customer.Events[CreatureController.EventType.UsePhoneFinished] += OnUsePhoneFinished;

            _indicators.Add(customer.gameObject, indicator);

            break;
        }
    }

    private UI_Indicator CreateIndicator(GameObject targetObject, Color color)
    {
        GameObject indicatorObject = Managers.Resource.Instantiate("UI/Scene/UI_Indicator");
        UI_Indicator indicator = indicatorObject.GetComponent<UI_Indicator>();
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.zero;

        indicator.Color = color;
        indicator.Target = targetObject;
        indicator.gameObject.SetActive(true);

        return indicator;
    }

    private void OnUsePhoneFinished(CreatureController creature)
    {
        GameObject gameObject = creature.gameObject;

        if (_indicators.TryGetValue(gameObject, out UI_Indicator indicator) == true)
        {
            creature.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
            _indicators.Remove(creature.gameObject);
            Managers.Resource.Destroy(indicator.gameObject, 0f);
        }
    }
}
