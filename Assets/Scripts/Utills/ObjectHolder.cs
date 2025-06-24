using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectHolder : MonoBehaviour
{
    public Action EnterEvents;
    public Action LeaveEvents;

    private GameObject _holdObject = null;
    public GameObject HoldObject
    {
        get { return _holdObject; }
        set 
        {
            bool isLeave = false;
            bool isEnter = false;

            if(null != value)
            {
                isEnter = true;
            }
            
            if (null == value && 
                _holdObject != null)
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
                LeaveEvents?.Invoke();
            }

            if(isEnter)
            {
                EnterEvents?.Invoke();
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
