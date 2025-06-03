using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_WorldText : UI_World
{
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

    Vector3 _offset = Vector3.zero;
    public Vector3 Offset
    {
        get { return _offset; }
        set { _offset = value; }
    }

    enum Texts
    {
        Text,
    }

    public void Awake()
    {
        Bind<Text>(typeof(Texts));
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
