using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshHandler : MonoBehaviour
{
    [SerializeField]
    List<NavMeshData> navMeshes = new List<NavMeshData>();

    [SerializeField]
    private int _curIdx = 0;

    public int CurIdx
    {
        get { return _curIdx; }
        set
        {
            if (value >= navMeshes.Count)
            {
                return;
            }

            if (value != _curIdx)
            {
                _curIdx = value;
                NavMesh.RemoveAllNavMeshData();
                NavMesh.AddNavMeshData(navMeshes[_curIdx]);

                Managers.Event.TriggerEvent(Define.Events.NavMeshChanged);
            }
        }
    }

    private void Awake()
    {

    }

    private void Start()
    {
        if (Managers.PlayData.IsClearedMission("Mission_BuildBridge"))
        {
            OnBuildBridge();
        }

        else
        {
            Managers.Event.Subscribe(Define.Events.BuildBridge, OnBuildBridge);
        }

        NavMesh.RemoveAllNavMeshData();
        NavMesh.AddNavMeshData(navMeshes[_curIdx]);
    }

    private void OnDestroy()
    {
        NavMesh.RemoveAllNavMeshData();
    }

    private void OnBuildBridge()
    {
        ++CurIdx;
    }
}
