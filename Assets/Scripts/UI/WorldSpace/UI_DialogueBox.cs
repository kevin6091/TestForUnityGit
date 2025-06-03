using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_DialogueBox : UI_World
{
    enum Texts
    {
        Text,
    }

    enum Images
    {
        Image,
    }

    public override void Init()
    {
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images));
    }

    private void Update()
    {
        Transform parent = transform.parent;
        transform.position = parent.position + Vector3.up * 2.5f + transform.right * 0.5f;
        Billboard();
    }

    private void OnEnable()
    {
        StartCoroutine(Co_FadeinImage((int)Images.Image, 0.2f));
    }

    private void ReleaseAnim(float time)
    {
        StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, Vector3.zero, time));
    }

    private void OnEnoughNeeds()
    {
        gameObject.SetActive(false);
    }
}
