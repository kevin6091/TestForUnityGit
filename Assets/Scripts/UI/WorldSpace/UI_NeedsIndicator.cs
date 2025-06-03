using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_NeedsIndicator : UI_World
{

    Vector3 _offset = Vector3.zero;
    public Vector3 Offset
    {
        get { return _offset; }
        set { _offset = value; }
    }

    enum Images
    {
        CenterPoint,
        Bar,
        BackGround,
        Icon,
    }

    public void Awake()
    {
        Bind<Image>(typeof(Images));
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
}
