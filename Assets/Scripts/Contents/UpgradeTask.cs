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

    float _curProcess = 0f;
    float _maxProcess = 1f;
    float _processPerSec = 0.5f;

    //  Action _inProcess = null;
    Action<Define.ProbType> _task = null;

    void Awake()
    {
        InteractCollider = GetComponentInChildren<InteractCollider>();

        InteractCollider.TriggerEnterEvents += OnTriggerEnter;
        InteractCollider.TriggerStayEvents += OnTriggerStay;
        InteractCollider.TriggerExitEvents += OnTriggerExit;
    }

    private void OnTriggerEnter(Collider collision)
    {

    }

    private void OnTriggerStay(Collider collision)
    {
        if(collision.tag == "Player")
        {
            Process();
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if(collision.tag == "Player")
        {
            ResetProcess();
        }
    }

    private void Process()
    {
        _curProcess += Time.deltaTime * _processPerSec;

        if (_curProcess >= _maxProcess)
        {
        }
    }

    private void ResetProcess()
    {
        _curProcess = 0f;
    }
}
