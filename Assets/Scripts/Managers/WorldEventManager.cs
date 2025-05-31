using Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WorldEventManager : BaseManager
{
    Dictionary<Define.Scene, Dictionary<Define.Events, Vector2>> _loopEvents;

    public override void Init()
    {
        EventData eventData = Managers.Data.LoadJson<Data.EventData, Define.Scene, Dictionary<Define.Events, Vector2>>("EventData");
        _loopEvents = eventData.MakeDict();
    }

    public override void OnUpdate()
    {
        Define.Scene curScene = Managers.Scene.CurrentScene.SceneType;
        if (curScene == Define.Scene.END)
        {
            return;
        }

        KeyValuePair<Define.Events, Vector2>[] loopEvents = _loopEvents[curScene].ToArray();
        for (int i = 0; i < loopEvents.Length; ++i)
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

            _loopEvents[curScene][eventType] = timer;
        }
    }
}
