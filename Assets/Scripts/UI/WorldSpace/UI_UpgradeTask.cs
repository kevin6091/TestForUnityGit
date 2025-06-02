using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_UpgradeTask : UI_World
{
    enum Texts
    {
        NumberText,
    }

    enum Images
    {
        MoneyIcon,
        Frame,
        BackGround,
    }

    //enum GameObjects
    //{
    //    Child
    //}

    public override void Init()
    {
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images)); 

        //Image itemIcon = GetImage((int)Images.ItemIcon);
        //gameObject.SetActive(false);
    }

    private void Update()
    {
        //Transform parent = transform.parent;
        //transform.position = parent.position + Vector3.up * 2f;
        //Billboard();

        //Text numberText = GetText((int)Texts.NumberText);
        //numberText.text = $"{_needs.NumNeeds}";

        transform.LookAt(Vector3.up);
    }

    private void OnEnable()
    {
        StartCoroutine(Co_FadeinImage((int)Images.MoneyIcon, 0.2f));
        StartCoroutine(Co_FadeinImage((int)Images.BackGround, 0.2f));
    }
}
