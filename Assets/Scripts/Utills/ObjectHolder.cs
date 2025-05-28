using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectHolder : MonoBehaviour
{
    public Action LeavEvents;

    private GameObject _holdObject = null;
    public GameObject HoldObject 
    {
        get { return _holdObject; }
        set { if (null == value && _holdObject != null) LeavEvents?.Invoke(); _holdObject = value; }
    }

    public bool IsEmpty { get { return HoldObject == null; } }
}
