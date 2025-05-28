using Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



public class WorldEventManager : BaseManager
{
    Dictionary<Define.Events, Vector2> _loopEvents;

    public override void Init()
    { 
        _loopEvents = new Dictionary<Define.Events, Vector2>();

        EventData eventData = Managers.Data.LoadJson<Data.EventData, Define.Events, Vector2>("EventData");
        _loopEvents = eventData.MakeDict();
    }

    public override void OnSceneChanged()
    {
        EventData eventData = Managers.Data.LoadJson<Data.EventData, Define.Events, Vector2>("EventData");
        _loopEvents = eventData.MakeDict();
    }

    public override void OnUpdate() 
    {
        KeyValuePair<Define.Events, Vector2>[] loopEvents = _loopEvents.ToArray();
        for(int i = 0; i < loopEvents.Length; ++i)
        {
            KeyValuePair<Define.Events, Vector2> pair = loopEvents[i];
            Define.Events eventType = pair.Key;
            Vector2 timer = pair.Value;

            timer.y -= Time.deltaTime;
            if (timer.y < Mathf.Epsilon)
            {
                timer.y += timer.x;

                Managers.Event.TriggerEvent(eventType);
            }

            _loopEvents[eventType] = timer;
        }
    }

    public override void Clear() 
    { 
        if(_loopEvents != null )
        {
            _loopEvents.Clear();
        }
    }
}
