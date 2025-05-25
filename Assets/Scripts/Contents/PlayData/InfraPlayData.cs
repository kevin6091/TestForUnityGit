using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;





//[Serializable]
//public struct Stat
//{
//    public int level;
//    public int maxStackSize;
//    public float moveSpeed;
//    public float rotateSpeed;
//}

//[Serializable]
//public struct StatData : ILoader<int, Stat>
//{
//    public List<Stat> stats;

//    public Dictionary<int, Stat> MakeDict()
//    {
//        Dictionary<int, Stat> dict = new Dictionary<int, Stat>();
//        foreach (Stat stat in stats)
//            dict.Add((int)stat.level, stat);
//        return dict;
//    }
//}

//[Serializable]
//public class InfraPlayData : BasePlayData
//{
//    //  여러 기구들 정보 넣을 것
//    public int tableLevel = 0;

//    public override bool Load()
//    {
//        return true;
//    }

//    public override bool Save()
//    {
//        throw new System.NotImplementedException();
//    }
//}

//[Serializable]
//public struct StatData : ILoader<int, Stat>
//{
//    public List<Stat> stats;

//    public Dictionary<int, Stat> MakeDict()
//    {
//        Dictionary<int, Stat> dict = new Dictionary<int, Stat>();
//        foreach (Stat stat in stats)
//            dict.Add((int)stat.level, stat);
//        return dict;
//    }
//}