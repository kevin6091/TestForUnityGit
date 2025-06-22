using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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

    [Serializable]
    public class UpgradePrices
    {
        public int[] EmployeeCountUpgrade;
        public int[] EmployeeStackingUpgrade;
        public int[] EmployeeSpeedUpgrade;
        public int[] GrossUprgade;
        public int[] PlayerSpeedUpgrade;
        public int[] PlayerStackingUpgrade;
    }

    [Serializable]
    public struct UpgradePriceData : ILoader<Define.UpgradeType, List<int>>
    {
        public UpgradePrices upgradePrices;

        public Dictionary<Define.UpgradeType, List<int>> MakeDict()
        {
            Dictionary<Define.UpgradeType, List<int>> dict = new Dictionary<Define.UpgradeType, List<int>>();

            foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
            {
                if (type == UpgradeType.END) continue;

                FieldInfo fieldInfo = typeof(UpgradePrices).GetField(type.ToString());
                if (fieldInfo != null)
                {
                    int[] values = (int[])fieldInfo.GetValue(upgradePrices);
                    dict.Add(type, new List<int>(values));
                }
            }

            return dict;
        }
    }

    #endregion

    #region PlayData

    [Serializable]
    public class Upgrade       //  HR 룸
    {
        Upgrade()
        {
            EmployeeCountLevel = 1;
            EmployeeStackingLevel = 1;
            EmployeeSpeedLevel = 1;

            GrossLevel = 1;
            PlayerSpeedLevel = 1;
            PlayerStackingLevel = 1;
        }

        public int EmployeeCountLevel;      //  임플로이 개수

        public int EmployeeStackingLevel;
        public int EmployeeSpeedLevel;

        public int GrossLevel;              //  수익 레벨

        public int PlayerSpeedLevel;
        public int PlayerStackingLevel;
    }

    [Serializable]
    public class Infra                   //  플레이어가 진행하는것들, 테이블등 설치와 레벨업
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
    public class MissionClear
    {
        public string[] clearMissions;
    }

    [Serializable]
    public class PlayData
    {
        public Infra Infra;
        public Upgrade Upgrade;
        public Resource Resource;
        public MissionClear MissionClear;
    }

    #endregion
}