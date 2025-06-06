using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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

    public override void Init()
    {
        base.Init();

        Bind<GameObject>(typeof(GameObjects));

        GameObject escape = Get<GameObject>((int)GameObjects.Escape);
        escape.gameObject.GetComponent<UI_Button>().ButtonClickedEvent -= OnClickedEscape;
        escape.gameObject.GetComponent<UI_Button>().ButtonClickedEvent += OnClickedEscape;
        escape.gameObject.GetComponent<UI_Button>().Text = "";

        GameObject speedUp = Get<GameObject>((int)GameObjects.SpeedUp);
        speedUp.gameObject.GetComponent<UI_Button>().ButtonClickedEvent -= OnClickedSpeedUp;
        speedUp.gameObject.GetComponent<UI_Button>().ButtonClickedEvent += OnClickedSpeedUp;
        speedUp.gameObject.GetComponent<UI_Button>().Text = Managers.PlayData.UpgradeData.EmployeeSpeedLevel.ToString();

        GameObject stackSizeUp = Get<GameObject>((int)GameObjects.StackSizeUp);
        stackSizeUp.gameObject.GetComponent<UI_Button>().ButtonClickedEvent -= OnClickedStackSizeUp;
        stackSizeUp.gameObject.GetComponent<UI_Button>().ButtonClickedEvent += OnClickedStackSizeUp;
        stackSizeUp.gameObject.GetComponent<UI_Button>().Text = Managers.PlayData.UpgradeData.EmployeeStackingLevel.ToString();

        GameObject employeeCountUp = Get<GameObject>((int)GameObjects.EmployeeCountUp);
        employeeCountUp.gameObject.GetComponent<UI_Button>().ButtonClickedEvent -= OnClickedEmployeeCountUp;
        employeeCountUp.gameObject.GetComponent<UI_Button>().ButtonClickedEvent += OnClickedEmployeeCountUp;
        employeeCountUp.gameObject.GetComponent<UI_Button>().Text = Managers.PlayData.UpgradeData.EmployeeCountLevel.ToString();
    }

    private void OnClickedSpeedUp()
    {
        Managers.Data.Upgrade(Define.UpgradeType.EmployeeSpeedUpgrade);
        GameObject speedUp = Get<GameObject>((int)GameObjects.SpeedUp);
        speedUp.gameObject.GetComponent<UI_Button>().Text = (Managers.PlayData.UpgradeData.EmployeeSpeedLevel).ToString();
    }

    private void OnClickedStackSizeUp()
    {
        Managers.Data.Upgrade(Define.UpgradeType.EmployeeStackingUpgrade);
        GameObject stackSizeUp = Get<GameObject>((int)GameObjects.StackSizeUp);
        stackSizeUp.gameObject.GetComponent<UI_Button>().Text = (Managers.PlayData.UpgradeData.EmployeeStackingLevel).ToString();
    }

    private void OnClickedEmployeeCountUp()
    {
        Managers.Data.Upgrade(Define.UpgradeType.EmployeeCountUpgrade);
        GameObject employeeCountUp = Get<GameObject>((int)GameObjects.EmployeeCountUp);
        employeeCountUp.gameObject.GetComponent<UI_Button>().Text = (Managers.PlayData.UpgradeData.EmployeeCountLevel).ToString();
    }

    private void OnClickedEscape()
    {
        Managers.UI.ClosePopupUI();
    }
}
