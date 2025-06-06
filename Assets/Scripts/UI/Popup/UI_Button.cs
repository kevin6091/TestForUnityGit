using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Button : UI_Popup
{
    enum Buttons
    {
        Button,
    }

    enum Texts
    {
        Text,
    }

    enum Images
    {
        Icon,
    }

    public string Text
    {
        get
        {
            return GetText((int)Texts.Text).text;
        }

        set
        {
            GetText((int)Texts.Text).text = value;
        }
    }

    public Action ButtonClickedEvent = null;

    private void Awake()
    {
        Bind<Button>(typeof(Buttons));
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images));
    }

    public override void Init()
    {
        base.Init();

        GetButton((int)Buttons.Button).gameObject.BindEvent(OnButtonClicked);
    }

    public void OnButtonClicked(PointerEventData data)
    {
        ButtonClickedEvent?.Invoke();
    }
}
