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

    enum Sprites
    {
        Money,
        Gem,
    }

    [SerializeField]
    List<Sprite> _Sprites = new List<Sprite>();

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));

        Managers.Event.Subscribe(Define.Events.MoneyChanged, OnMoneyChanged);
        Managers.Event.Subscribe(Define.Events.GemGain, OnGemChanged);

        UI_StatDisplay moneyDisplay = Get<GameObject>((int)GameObjects.MoneyDisplay).GetOrAddComponent<UI_StatDisplay>();
        moneyDisplay.Sprite = _Sprites[(int)Sprites.Money];
        moneyDisplay.Value = Managers.PlayData.ResourceData.Money;

        UI_StatDisplay gemDisplay = Get<GameObject>((int)GameObjects.GemDisplay).GetOrAddComponent<UI_StatDisplay>();
        gemDisplay.Sprite = _Sprites[(int)Sprites.Gem];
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
