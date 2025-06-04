using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Progress : MonoBehaviour
{
    private float _curProcess = 0f;
    private float _maxProcess = 1f;
    private float _progressPerSec = 0.5f;

    public float CurProgress { get { return _curProcess; } private set { _curProcess = value; ProgressChangedEvents?.Invoke(this); } }
    public float MaxProgress { get { return _maxProcess; } set { _maxProcess = value; } }
    public float ProgressPerSec { get { return _progressPerSec; } set { _progressPerSec = value; } }
    public void MyReset() { CurProgress = 0f; }

    public float ProgressRatio { get { return Mathf.Clamp(_curProcess / _maxProcess, 0f, 1f); } }

    public Action<Progress> ProgressChangedEvents = null;
    public Action<Progress> ProgressCompleteEvents = null;
    public Func<Progress, bool> ProgressDecorator = null;

    public void Process()
    {
        if(ProgressRatio >= 1f)
        {
            return;
        }

        if (ProgressDecorator == null)
        {
            UnityEngine.Debug.Log("Setup Progress Decorator in UpgradeTask");
            return;
        }

        if (ProgressDecorator(this) == false)
        {
            return;
        }

        CurProgress += Time.deltaTime * ProgressPerSec * MaxProgress;

        if (CurProgress >= _maxProcess)
        {
            ProgressComplete();
        }
    }

    private void ProgressComplete()
    {
        ProgressCompleteEvents?.Invoke(this);
    }
}
