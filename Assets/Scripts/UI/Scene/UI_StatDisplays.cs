using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UI_StatDisplays : UI_Base
{
    enum GameObjects
    {
        MoneyDisplay,
        GemDisplay,
    }

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));

        Managers.Event.Subscribe(Define.Events.MoneyChanged, OnMoneyChanged);
        Managers.Event.Subscribe(Define.Events.GemGain, OnGemChanged);

        Sprite[] sprites = Resources.LoadAll<Sprite>("Sprites/Icon/icons");
        Sprite moneySprite = sprites.FirstOrDefault(s => s.name == "icons_17");
        Sprite gemSprite = sprites.FirstOrDefault(s => s.name == "icons_57");

        UI_StatDisplay moneyDisplay = Get<GameObject>((int)GameObjects.MoneyDisplay).GetOrAddComponent<UI_StatDisplay>();
        moneyDisplay.Sprite = moneySprite;
        moneyDisplay.Value = Managers.PlayData.ResourceData.Money;

        UI_StatDisplay gemDisplay = Get<GameObject>((int)GameObjects.GemDisplay).GetOrAddComponent<UI_StatDisplay>();
        gemDisplay.Sprite = gemSprite;
        gemDisplay.Value = Managers.PlayData.ResourceData.Gem;
    }

    private void OnMoneyChanged()
    {
        int curMoney = Managers.PlayData.ResourceData.Money;
        ChangeDisplayValue(GameObjects.MoneyDisplay, curMoney);
    }

    private void OnGemChanged()
    {
        int curGem = Managers.PlayData.ResourceData.Gem;
        ChangeDisplayValue(GameObjects.GemDisplay, curGem);
    }

    private void ChangeDisplayValue(GameObjects type, int value)
    {
        Get<GameObject>((int)type).GetComponent<UI_StatDisplay>().Value = value;
    }
}
