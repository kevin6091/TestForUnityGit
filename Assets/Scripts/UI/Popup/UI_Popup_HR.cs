using Data;
using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class UI_Popup_HR : UI_Popup
{
    enum GameObjects
    {
        SpeedUp,
        StackSizeUp,
        EmployeeCountUp,
        Escape,
    }

    private void Awake()
    {
        Bind<GameObject>(typeof(GameObjects));
    }

    public override void Init()
    {
        base.Init();

        GameObject escape = Get<GameObject>((int)GameObjects.Escape);
        escape.BindEvent(OnClickedEscape);

        GameObject speedUp = Get<GameObject>((int)GameObjects.SpeedUp);
        speedUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler -= OnClickedSpeedUp;
        speedUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler += OnClickedSpeedUp;
        SyncButtonInfos(GameObjects.SpeedUp, Define.UpgradeType.EmployeeSpeedUpgrade);

        GameObject stackSizeUp = Get<GameObject>((int)GameObjects.StackSizeUp);
        stackSizeUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler -= OnClickedStackSizeUp;
        stackSizeUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler += OnClickedStackSizeUp;
        SyncButtonInfos(GameObjects.StackSizeUp, Define.UpgradeType.EmployeeStackingUpgrade);

        GameObject employeeCountUp = Get<GameObject>((int)GameObjects.EmployeeCountUp);
        employeeCountUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler -= OnClickedEmployeeCountUp;
        employeeCountUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler += OnClickedEmployeeCountUp;
        SyncButtonInfos(GameObjects.EmployeeCountUp, Define.UpgradeType.EmployeeCountUpgrade);
    }


    private void OnClickedSpeedUp()
    {
        Managers.Upgrade.Upgrade(Define.UpgradeType.EmployeeSpeedUpgrade);
        SyncButtonInfos(GameObjects.SpeedUp, Define.UpgradeType.EmployeeSpeedUpgrade);
    }

    private void OnClickedStackSizeUp()
    {
        Managers.Upgrade.Upgrade(Define.UpgradeType.EmployeeStackingUpgrade);
        SyncButtonInfos(GameObjects.StackSizeUp, Define.UpgradeType.EmployeeStackingUpgrade);
    }

    private void OnClickedEmployeeCountUp()
    {
        Managers.Upgrade.Upgrade(Define.UpgradeType.EmployeeCountUpgrade);
        SyncButtonInfos(GameObjects.EmployeeCountUp, Define.UpgradeType.EmployeeCountUpgrade);
    }

    private void SyncButtonInfos(GameObjects objectTYpe, Define.UpgradeType upgradeType)
    {
        GameObject speedUp = Get<GameObject>((int)objectTYpe);
        UI_UpgradeButton upgradeButton = speedUp.gameObject.GetComponent<UI_UpgradeButton>();

        if (Managers.Upgrade.GetCurUpgradePrice(upgradeType, out int price) == true &&
            Managers.Upgrade.GetCurrentUpgradeLevel(upgradeType, out int curLevel) == true)
        {
            upgradeButton.Level = curLevel;
            upgradeButton.Cost = price;
        }

        else
        {
        }
    }

    private void OnClickedEscape(PointerEventData data)
    {
        Managers.UI.ClosePopupUI();
    }
}
