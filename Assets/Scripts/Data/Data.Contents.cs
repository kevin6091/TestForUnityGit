using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    #region Stat

    [Serializable]
    public struct Stat
    {
        public int level;
        public int maxStackSize;
        public float moveSpeed;
        public float rotateSpeed;
    }

    [Serializable]
    public struct StatData : ILoader<int, Stat>
    {
        public List<Stat> stats;

        public Dictionary<int, Stat> MakeDict()
        {
            Dictionary<int, Stat> dict = new Dictionary<int, Stat>();
            foreach (Stat stat in stats)
                dict.Add((int)stat.level, stat);
            return dict;
        }
    }

    #endregion

    #region Event
    [Serializable]
    public struct Event
    {
        public string sceneName;
        public float coolTime;
        public string eventName;
    }

    [Serializable]
    public struct EventData : ILoader<Define.Scene, Dictionary<Define.Events, Vector2>>
    {
        public List<Event> events;

        public Dictionary<Define.Scene, Dictionary<Define.Events, Vector2>> MakeDict()
        {
            Dictionary<Define.Scene, Dictionary<Define.Events, Vector2>> dict = new Dictionary<Define.Scene, Dictionary<Define.Events, Vector2>>();

            foreach (Event myEvent in events)
            {
                Define.Events eventType = (Define.Events)Enum.Parse(typeof(Define.Events), myEvent.eventName);
                Define.Scene sceneType = (Define.Scene)Enum.Parse(typeof(Define.Scene), myEvent.sceneName);

                if(dict.TryGetValue(sceneType, out Dictionary<Define.Events, Vector2> events) == false)
                {
                    events = new Dictionary<Events, Vector2>();
                    dict.Add(sceneType, events);
                }

                events.Add(eventType, new Vector2(myEvent.coolTime, myEvent.coolTime));
            }

            return dict;
        }
    }

    #endregion

    #region PlayData

    [Serializable]
    public class Upgrade       //  HR 룸
    {
        public int EmployeeCountLevel;      //  임플로이 개수

        public int EmployeeStackingLeve;
        public int EmployeeSpeedLevel;

        public int GrossLevel;              //  수익 레벨

        public int PlayerSpeedLevel;
        public int PlayerStackingLevel;
    }

    [Serializable]
    public class Infra          //  플레이어가 진행하는것들, 테이블등 설치와 레벨업
    {
        public int upgradeLevel;
    }

    [Serializable]
    public class Resource           //  돈 등 획득자원
    {
        public int Money;
        public int Gem;
        public double RealMoney;
    }

    [Serializable]
    public class PlayData
    {
        public Infra Infra;
        public Upgrade Upgrade;
        public Resource Resource;
    }

    #endregion
}