using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoEvent
{
    public EventState EventState { get; set; } = EventState.Exit;

    public Action<EventState> Action = null;
    public Func<bool> Trigger { get; set; } = null;
}

public class EventManager : BaseManager
{
    public Dictionary<Define.Events, AutoEvent> AutoTriggerDict = new Dictionary<Define.Events, AutoEvent>();
    public Dictionary<Define.Events, Action> ManualTriggerDict = new Dictionary<Define.Events, Action>();

    public override void Init()
    {
        base.Init();

        for(int i = 0; i< (int)Define.Events.END; ++i)
        {
            AutoTriggerDict.Add((Define.Events)i, new AutoEvent());
            ManualTriggerDict.Add((Define.Events)i, null);
        }

        object obj = new AutoEvent();
        Type type = typeof(AutoEvent);

        var info = Convert.ChangeType(obj, type);
    }

    public override void OnUpdate()
    {
        foreach (AutoEvent autoEvent in AutoTriggerDict.Values)
        {
            if(autoEvent.Trigger == null)
            {
                continue;
            }    

            if(autoEvent.Trigger())
            {
                if(autoEvent.EventState == EventState.Exit)
                {
                    autoEvent.Action?.Invoke(EventState.Enter);
                    autoEvent.EventState = EventState.Enter;
                }

                else
                {
                    autoEvent.Action?.Invoke(EventState.Stay);
                    autoEvent.EventState = EventState.Stay;
                }
            }

            else
            {
                if (autoEvent.EventState == EventState.Enter ||
                    autoEvent.EventState == EventState.Stay)
                {
                    autoEvent.Action?.Invoke(EventState.Exit);
                    autoEvent.EventState = EventState.Exit;
                }
            }
        }
    }

    public override void Clear()
    {
        base.Clear();

        for(int i = 0; i < (int)Define.Events.END; ++i)
        {
            AutoEvent autoEvent = AutoTriggerDict[(Define.Events)i];
            autoEvent.Action = null;
            autoEvent.Trigger = null;
            autoEvent.EventState = EventState.Exit;

            ManualTriggerDict[(Define.Events)i] = null;
        }
    }
}
