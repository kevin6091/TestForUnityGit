using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UI_World : UI_Base
{
    public void Billboard()
    {
        transform.rotation = Camera.main.transform.rotation;
    }

    public void BilldboardY()
    {
        Vector3 camEulers = Camera.main.transform.eulerAngles;
        Vector3 srcEulers = transform.eulerAngles;

        transform.rotation = Quaternion.Euler(srcEulers.x, camEulers.y, srcEulers.z);
    }
}
