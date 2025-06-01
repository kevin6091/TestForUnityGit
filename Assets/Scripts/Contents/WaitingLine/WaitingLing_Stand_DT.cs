using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitingLing_Stand_DT : MonoBehaviour
{
    public List<GameObject> WayPoints { get; } = new List<GameObject>();

    void Awake()
    {
        for(int i = 0; i < 8; i++)
        {
            WayPoints.Add(Util.FindChild(gameObject, $"WayPoint_{i}", true));
        }
    }
}
