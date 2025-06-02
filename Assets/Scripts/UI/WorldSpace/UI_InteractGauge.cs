using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_InteractGauge : UI_World
{
    float _ratio = 0f;
    public float Ratio 
    {
        get { return _ratio; } 
        set
        {
            _ratio = value;
            Image fillMaskImage = GetImage((int)Images.FillMask);
            fillMaskImage.fillAmount = _ratio;
        }
    }
    enum Texts
    {
        RemainMoneyText,
    }

    enum Images
    {
        Mask,
        BackGround,
        FillMask,
        Frame,
        Icon,
        END,
    }

    public void Awake()
    {
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images));
    }

    public override void Init()
    {

    }

    private void Update()
    {
        Transform parent = transform.parent;
        transform.position = parent.position + Vector3.up * 2f;
        Billboard();
    }

    private void OnEnable()
    {
        for(int i = 0; i < (int)Images.END; ++i)
        {
            StartCoroutine(Co_FadeinImage(i, 0.2f));
        }
    }
}
