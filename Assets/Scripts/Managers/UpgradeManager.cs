using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class UpgradeManager : BaseManager
{
    public Action<Define.UpgradeType, int> OnUpgradeHandler = null;
    public Action OnInfraUpgradeHandler = null;

    public override void Init()
    {
        base.Init();
    }

    public void Upgrade(Define.UpgradeType type)
    {
        if(GetCurrentUpgradeLevel(type, out int curLevel) == false)
        {
            return;
        }

        if(GetUpgradePrice(type, curLevel, out int price) == false)
        {
            return;
        }

        if(price > Managers.PlayData.ResourceData.Money)
        {
            return;
        }

        Managers.PlayData.ResourceData.Money -= price;
        Managers.Event.TriggerEvent(Define.Events.MoneyChanged);

        switch (type)
        {
            case Define.UpgradeType.PlayerStackingUpgrade:
                curLevel = ++Managers.PlayData.UpgradeData.PlayerStackingLevel;
                break;

            case Define.UpgradeType.PlayerSpeedUpgrade:
                curLevel = ++Managers.PlayData.UpgradeData.PlayerSpeedLevel;
                break;

            case Define.UpgradeType.GrossUprgade:
                curLevel = ++Managers.PlayData.UpgradeData.GrossLevel;
                break;

            case Define.UpgradeType.EmployeeStackingUpgrade:
                curLevel = ++Managers.PlayData.UpgradeData.EmployeeStackingLevel;
                break;

            case Define.UpgradeType.EmployeeSpeedUpgrade:
                curLevel = ++Managers.PlayData.UpgradeData.EmployeeSpeedLevel;
                break;

            case Define.UpgradeType.EmployeeCountUpgrade:
                curLevel = ++Managers.PlayData.UpgradeData.EmployeeCountLevel;
                break;
        }

        OnUpgradeHandler?.Invoke(type, curLevel);
    }

    public bool GetCurrentUpgradeLevel(Define.UpgradeType type, out int curLevel)
    {
        curLevel = 0;

        if(type >= Define.UpgradeType.END)
        {
            UnityEngine.Debug.Log($"Cant Access UpgradeLevel : UpgradeManager {type.ToString()}");
            return false;
        }
        
        switch(type)
        {
            case Define.UpgradeType.PlayerStackingUpgrade:
                curLevel = Managers.PlayData.UpgradeData.PlayerStackingLevel;
                break;

            case Define.UpgradeType.PlayerSpeedUpgrade:
                curLevel = Managers.PlayData.UpgradeData.PlayerSpeedLevel;
                break;

            case Define.UpgradeType.GrossUprgade:
                curLevel = Managers.PlayData.UpgradeData.GrossLevel;
                break;

            case Define.UpgradeType.EmployeeStackingUpgrade:
                curLevel = Managers.PlayData.UpgradeData.EmployeeStackingLevel;
                break;

            case Define.UpgradeType.EmployeeSpeedUpgrade:
                curLevel = Managers.PlayData.UpgradeData.EmployeeSpeedLevel;
                break;

            case Define.UpgradeType.EmployeeCountUpgrade:
                curLevel = Managers.PlayData.UpgradeData.EmployeeCountLevel;
                break;
        }

        return true;
    }

    private bool GetUpgradePrice(Define.UpgradeType type, int curLevel, out int price)
    {
        int idx = curLevel - 1;
        price = 0;

        if (type >= Define.UpgradeType.END ||
            idx >= Managers.Data.UpgradePriceDict[type].Count)
        {
            UnityEngine.Debug.Log($"Cant Access UpgradePrice : UpgradeManager {type.ToString()}");
            return false;
        }

        price =  Managers.Data.UpgradePriceDict[type][idx];
        return true;
    }

    public bool GetCurUpgradePrice(Define.UpgradeType type, out int price)
    {
        price = 0;
        if(GetCurrentUpgradeLevel(type, out int curLevel) == false)
        {
            return false;
        }

        if (GetUpgradePrice(type, curLevel, out price) == false)
        {
            return false;
        }           

        return true;
    }
}
