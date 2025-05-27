using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Needs : UI_World
{
    enum Texts
    {
        NumberText,
    }

    enum Images
    {
        ItemIcon,
        BackGround,
    }

    Needs _needs = null;

    public override void Init()
    {       
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images));

        Image itemIcon = GetImage((int)Images.ItemIcon);

        _needs = transform.parent.GetComponent<CustomerController>().Needs;
        _needs.enoughEvent += OnEnoughNeeds;
    }

    private void Update()
    {
        Transform parent = transform.parent;
        transform.position = parent.position + Vector3.up * 2f;
        Billboard();

        Text numberText = GetText((int)Texts.NumberText);
        numberText.text = $"{_needs.NumNeeds}";
    }

    private void OnEnoughNeeds()
    {
        gameObject.SetActive(false);
    }
}
