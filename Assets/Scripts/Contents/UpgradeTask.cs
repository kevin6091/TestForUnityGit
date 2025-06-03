using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeTask : MonoBehaviour
{
    public InteractCollider InteractCollider { get; private set; } = null;
    public Progress Progress { get; private set; } = null;   

    public UI_UpgradeTask UI { get; private set; } = null;

    private void Awake()
    {
        InteractCollider = GetComponentInChildren<InteractCollider>();
        Progress = gameObject.GetOrAddComponent<Progress>();

        InteractCollider.TriggerEnterEvents += OnTriggerEnter;
        InteractCollider.TriggerStayEvents += OnTriggerStay;
        InteractCollider.TriggerExitEvents += OnTriggerExit;

        UI = gameObject.GetComponentInChildren<UI_UpgradeTask>();
    }

    private void OnTriggerEnter(Collider collision)
    {

    }

    private void OnTriggerStay(Collider collision)
    {
        if(collision.tag == "Player")
        {
            Progress.Process();
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        
    }

    
}
