using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoEvent
{
    public Define.EventState EventState { get; set; } = Define.EventState.Exit;

    public Action<Define.EventState> Action = null;
    public Func<bool> Trigger { get; set; } = null;
}

public class EventManager : BaseManager
{
    private Dictionary<Define.Events, AutoEvent> _autoTriggerDict = new Dictionary<Define.Events, AutoEvent>();
    private Dictionary<Define.Events, Action> _manualTriggerDict = new Dictionary<Define.Events, Action>();

    public void SubscribeManual(Define.Events eventType, Action listner)
    {
        _manualTriggerDict[eventType] -= listner;
        _manualTriggerDict[eventType] += listner;
    }

    public void UnsubscribeManual(Define.Events eventType, Action listner)
    {
        _manualTriggerDict[eventType] -= listner;
    }


    public void SubscribeAuto(Define.Events eventType, Action<Define.EventState> listner)
    {
        _autoTriggerDict[eventType].Action -= listner;
        _autoTriggerDict[eventType].Action += listner;
    }

    public void UnsubscribeAuto(Define.Events eventType, Action<Define.EventState> listner)
    {
        _autoTriggerDict[eventType].Action -= listner;
    }

    public void SetTriggerAuto(Define.Events eventType, Func<bool> trigger)
    {
        _autoTriggerDict[eventType].Trigger = trigger;
    }

    public void TriggerEvent(Define.Events eventType)
    {
        _manualTriggerDict[eventType]?.Invoke();
    }

    public override void Init()
    {
        base.Init();

        for(int i = 0; i< (int)Define.Events.END; ++i)
        {
            _autoTriggerDict.Add((Define.Events)i, new AutoEvent());
            _manualTriggerDict.Add((Define.Events)i, null);
        }

        object obj = new AutoEvent();
        Type type = typeof(AutoEvent);

        var info = Convert.ChangeType(obj, type);
    }

    public override void OnUpdate()
    {
        foreach (AutoEvent autoEvent in _autoTriggerDict.Values)
        {
            if(autoEvent.Trigger == null)
            {
                continue;
            }    

            if(autoEvent.Trigger())
            {
                if(autoEvent.EventState == Define.EventState.Exit)
                {
                    autoEvent.Action?.Invoke(Define.EventState.Enter);
                    autoEvent.EventState = Define.EventState.Enter;
                }

                else
                {
                    autoEvent.Action?.Invoke(Define.EventState.Stay);
                    autoEvent.EventState = Define.EventState.Stay;
                }
            }

            else
            {
                if (autoEvent.EventState == Define.EventState.Enter ||
                    autoEvent.EventState == Define.EventState.Stay)
                {
                    autoEvent.Action?.Invoke(Define.EventState.Exit);
                    autoEvent.EventState = Define.EventState.Exit;
                }
            }
        }
    }

    public override void Clear()
    {
        base.Clear();

        for(int i = 0; i < (int)Define.Events.END; ++i)
        {
            AutoEvent autoEvent = _autoTriggerDict[(Define.Events)i];
            autoEvent.Action = null;
            autoEvent.Trigger = null;
            autoEvent.EventState = Define.EventState.Exit;

            _manualTriggerDict[(Define.Events)i] = null;
        }
    }
}
