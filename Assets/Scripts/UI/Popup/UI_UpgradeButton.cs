using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_UpgradeButton : UI_Base
{
    enum GameObjects
    {
        PurchaseButton,
    }

    enum TMPs
    {
        CostText,
        LevelText,
    }

    public int Cost
    {
        get
        {
            return int.Parse(GetTMP((int)TMPs.CostText).text);
        }

        set
        {
            float result = (float)value;
            int devideTimes = 0;
            while (result >= 1000)
            {
                result *= 0.001f;
                ++devideTimes;
            }

            string text = result.ToString();

            if (devideTimes == 1)
            {
                text += "K";
            }

            else if (devideTimes == 2)
            {
                text += "M";
            }

            GetTMP((int)TMPs.CostText).text = text;
        }
    }

    public int Level
    {
        get
        {
            return int.Parse(GetTMP((int)TMPs.LevelText).text);
        }

        set
        {
            GetTMP((int)TMPs.LevelText).text = value.ToString();
        }
    }

    public Action OnButtonClickedHandler = null;

    private void Awake()
    {
        Bind<GameObject>(typeof(GameObjects));
        Bind<TextMeshProUGUI>(typeof(TMPs));
    }

    public override void Init()
    {
        TextMeshProUGUI tmp = GetTMP((int)TMPs.CostText);
        tmp.raycastTarget = false;

        GameObject purchaseButtonObject = Get<GameObject>((int)GameObjects.PurchaseButton);
        purchaseButtonObject.BindEvent(OnButtonClicked);
    }

    public void OnButtonClicked(PointerEventData data)
    {
        OnButtonClickedHandler?.Invoke();
    }
}
