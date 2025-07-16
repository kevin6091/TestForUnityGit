using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Needs : UI_World
{
    enum TMPs
    {
        NumberText,
    }

    enum Images
    {
        ItemIcon,
        BackGround,
    }

    private Needs _needs = null;

    public void SetUpNeeds(Needs needs)
    {
        if(_needs != null)
        {
            _needs.enoughEvent -= OnEnoughNeeds;
        }

        _needs = needs;

        if (_needs != null)
        {
            _needs.enoughEvent -= OnEnoughNeeds;
            _needs.enoughEvent += OnEnoughNeeds;
        }
    }

    public override void Init()
    {       
        Bind<TextMeshProUGUI>(typeof(TMPs));
        Bind<Image>(typeof(Images));

        Image itemIcon = GetImage((int)Images.ItemIcon);
        gameObject.SetActive(false);
    }

    private void Update()
    {
        Transform parent = transform.parent;
        transform.position = parent.position + Vector3.up * 2f;
        Billboard();

        TextMeshProUGUI numberText = GetTMP((int)TMPs.NumberText);
        numberText.text = $"{_needs.NumNeeds}";
    }

    private void OnEnable()
    {
        StartCoroutine(Co_FadeinImage((int)Images.ItemIcon, 0.2f));
        StartCoroutine(Co_FadeinImage((int)Images.BackGround, 0.2f));
    }

    private void OnEnoughNeeds()
    {
        gameObject.SetActive(false);
    }
}
