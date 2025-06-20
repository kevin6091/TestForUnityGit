using Data;
using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Comparers;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class UI_Popup_UpgradePlayer : UI_Popup
{
    enum GameObjects
    {
        SpeedUp,
        StackSizeUp,
        GrossUp,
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
        SyncButtonInfos(GameObjects.SpeedUp, Define.UpgradeType.PlayerSpeedUpgrade);

        GameObject stackSizeUp = Get<GameObject>((int)GameObjects.StackSizeUp);
        stackSizeUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler -= OnClickedStackSizeUp;
        stackSizeUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler += OnClickedStackSizeUp;
        SyncButtonInfos(GameObjects.StackSizeUp, Define.UpgradeType.PlayerStackingUpgrade);

        GameObject grossUp = Get<GameObject>((int)GameObjects.GrossUp);
        grossUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler -= OnClickedGrossUp;
        grossUp.gameObject.GetComponent<UI_UpgradeButton>().OnButtonClickedHandler += OnClickedGrossUp;
        SyncButtonInfos(GameObjects.GrossUp, Define.UpgradeType.GrossUprgade);
    }


    private void OnClickedSpeedUp()
    {
        Define.UpgradeType type = Define.UpgradeType.PlayerSpeedUpgrade;

        Managers.Upgrade.Upgrade(type);
        SyncButtonInfos(GameObjects.SpeedUp, type);
    }

    private void OnClickedStackSizeUp()
    {
        Define.UpgradeType type = Define.UpgradeType.PlayerStackingUpgrade;

        Managers.Upgrade.Upgrade(type);
        SyncButtonInfos(GameObjects.StackSizeUp, type);
    }

    private void OnClickedGrossUp()
    {
        Define.UpgradeType type = Define.UpgradeType.GrossUprgade;

        Managers.Upgrade.Upgrade(type);
        SyncButtonInfos(GameObjects.GrossUp, type);
    }

    private void SyncButtonInfos(GameObjects objectTYpe, Define.UpgradeType upgradeType)
    {
        GameObject buttonObject = Get<GameObject>((int)objectTYpe);
        UI_UpgradeButton upgradeButton = buttonObject.gameObject.GetComponent<UI_UpgradeButton>();

        if (Managers.Upgrade.GetCurUpgradePrice(upgradeType, out int price) == true &&
            Managers.Upgrade.GetCurrentUpgradeLevel(upgradeType, out int curLevel) == true)
        {
            upgradeButton.Level = curLevel;
            upgradeButton.Cost = price;
        }
    }

    private void OnClickedEscape(PointerEventData data)
    {
        Managers.UI.ClosePopupUI();
    }
}
