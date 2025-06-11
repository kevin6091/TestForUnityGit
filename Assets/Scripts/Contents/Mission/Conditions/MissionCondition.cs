using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MissionCondition : MonoBehaviour
{
    public enum MissionState
    {
        Disable,
        Enable,
        Complete,
    }

    public MissionState State { get; private set; } = MissionCondition.MissionState.Disable;

    public Action<MissionCondition> OnDisableHandler = null;
    public Action<MissionCondition> OnEnableHandler = null;
    public Action<MissionCondition> OnCompleteHandler = null;

    public virtual void Disable(MissionCondition condition)
    {
        State = MissionState.Disable;
        OnDisableHandler?.Invoke(this);
    }

    public virtual void Enable(MissionCondition condition)
    {
        State = MissionState.Enable;
        OnEnableHandler?.Invoke(this);
    }

    public virtual void Complete(MissionCondition condition)
    {
        State = MissionState.Complete;
        OnCompleteHandler?.Invoke(this);
    }
}
