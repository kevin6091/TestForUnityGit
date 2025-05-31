using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_StatDisplay : UI_Base
{
    enum Images
    {
        Icon,
    }

    enum Texts
    {
        ValueText,
    }

    private int _value = 0;
    public int Value 
    {
        get { return _value; } 
        set
        {
            _value = value;
        }
    }

    private Sprite _sprite = null;
    public Sprite Sprite
    {
        get { return _sprite; }
        set 
        {
            _sprite = value; 

            Image image = Get<Image>((int)Images.Icon);
            if(image != null)
            {
                image.sprite = _sprite;
            }
        }
    }

    public override void Init()
    {
        Bind<Image>(typeof(Images));
        Bind<Text>(typeof(Texts));

        if(Sprite != null)
        {
            Get<Image>((int)Images.Icon).sprite = Sprite;
        }
    }

    private void Update()
    {
        Text text = GetText((int)Texts.ValueText);
        text.text = $"{_value}";
    }
}
