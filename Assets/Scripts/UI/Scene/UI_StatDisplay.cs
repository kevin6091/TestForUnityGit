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

    enum TMPs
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

            TextMeshProUGUI text = GetTMP((int)TMPs.ValueText);
            text.text = $"{_value}";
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

    private void Awake()
    {
        Bind<Image>(typeof(Images));
        Bind<TextMeshProUGUI>(typeof(TMPs));
    }

    public override void Init()
    {

        if(Sprite != null)
        {
            Get<Image>((int)Images.Icon).sprite = Sprite;
        }
    }

    private void Update()
    {
    }
}
