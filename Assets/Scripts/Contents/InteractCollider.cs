using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractCollider : MonoBehaviour
{
    public Action<Collider> TriggerEnterEvents = null;
    public Action<Collider> TriggerStayEvents = null;
    public Action<Collider> TriggerExitEvents = null;

    private void OnTriggerEnter(Collider other)
    {
        TriggerEnterEvents?.Invoke(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TriggerStayEvents?.Invoke(other);
    }

    private void OnTriggerExit(Collider other)
    {
        TriggerExitEvents?.Invoke(other);
    }
}
