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
        set 
        {
            bool isLeave = false;
            
            if (null == value && _holdObject != null)
            {
                isLeave = true;
            }

            if (null != value)
            {
                IsUsed = true;
            }

            _holdObject = value;

            if(isLeave)
            {
                LeavEvents?.Invoke();
            }
        }
    }

    public bool IsEmpty { get { return HoldObject == null; } }
    public bool IsUsed { get; private set; } = false;
    public void Clear()
    {
        IsUsed = false;
    }
}
