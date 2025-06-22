using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using TMPro;
using UnityEngine;
using UnityEngine.Diagnostics;

public class UI_MissionText : UI_Base
{
    enum TMPs
    {
        Text,
    }

    private void Awake()
    {
        Bind<TextMeshProUGUI>(typeof(TMPs));
    }

    private void OnEnable()
    {

    }

    public string Text
    {
        get { return GetTMP((int)TMPs.Text).text; } 
        set { GetTMP((int)TMPs.Text).text = value; EnterAnim(); }
    }

    public override void Init()
    {
        GetTMP((int)TMPs.Text).text = "";
    }

    void EnterAnim()
    {
        StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, Vector3.zero, transform.localScale * 1.5f, transform.localScale, 1f));
        StartCoroutine(Util.Co_RingingZ(gameObject, 40f, 0.2f, 2));
    }
}
