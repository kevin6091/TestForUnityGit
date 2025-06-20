using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_WorldText : UI_World
{
    public string Text
    {
        get
        {
            return GetTMP((int)TMPs.Text).text;
        }

        set
        {
            GetTMP((int)TMPs.Text).text = value;
        }
    }

    public float FontSize
    {
        get { return GetTMP((int)TMPs.Text).fontSize; }
        set { GetTMP((int)TMPs.Text).fontSize = value; }
    }

    Vector3 _offset = Vector3.zero;
    public Vector3 Offset
    {
        get { return _offset; }
        set { _offset = value; }
    }

    enum TMPs
    {
        Text,
    }

    public void Awake()
    {
        Bind<TextMeshProUGUI>(typeof(TMPs));
    }

    public override void Init()
    {

    }

    private void Update()
    {
        Transform parent = transform.parent;
        transform.position = parent.position + Offset;
        Billboard();
    }

    private void OnEnable()
    {
        Enter();
    }

    private void Enter()
    {
        StartCoroutine(Util.Co_LerpLocalScaleSin(this.gameObject, Vector3.zero, transform.localScale * 1.2f, transform.localScale, 0.5f));
    }

    public void Destroy()
    {
        StartCoroutine(Util.Co_LerpLocalScale(this.gameObject, transform.localScale, Vector3.zero, 0.2f));
        Managers.Resource.Destroy(gameObject, 0.2f);
    }
}
