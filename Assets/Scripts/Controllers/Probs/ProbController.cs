using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public abstract class ProbController : MonoBehaviour
{
    enum EventType
    {
        END,
    }

    protected StateMachine _stateMachine = null;
    public StateMachine StateMachine { get { return _stateMachine; } private set { _stateMachine = value; } }
    public NavMeshObstacle Obstacle { get; private set; } = null;

    Dictionary<EventType, Action> Events = new Dictionary<EventType, Action>();

    public Define.ProbType ProbType { get; protected set; } = Define.ProbType.END;

    public Define.State State
    {
        get { return _stateMachine.CurStateType(); }
        set { _stateMachine.ChangeState(value); }
    }

    protected virtual void Start()
    {
        Init();
    }

    protected virtual void Update()
    {
        StateMachine.Execute();
    }

    public virtual void Init()
    {
        StateMachine = new StateMachine();
        Obstacle = gameObject.GetOrAddComponent<NavMeshObstacle>();

        MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
        Bounds combinedBounds = new Bounds(transform.position, Vector3.zero);

        foreach (MeshRenderer meshRenderer in meshRenderers)
        {
            if(meshRenderer.gameObject.tag != "Obstacle")
            {
                continue;
            }

            Bounds bounds = meshRenderer.bounds;
            combinedBounds.Encapsulate(bounds);
        }

        combinedBounds.min = transform.InverseTransformPoint(combinedBounds.min);
        combinedBounds.max = transform.InverseTransformPoint(combinedBounds.max);

        Obstacle.size = combinedBounds.size;
        Obstacle.center = combinedBounds.center;

        Obstacle.carving  = true;

        for (int i = 0; i < (int)EventType.END; ++i)
        {
            Events.Add((EventType)i, null);
        }
    }

    void OnDrawGizmos()
    {
        if (Obstacle != null)
        {
            //Gizmos.color = Color.red;
            //Gizmos.DrawWireCube(Obstacle.transform.position + Obstacle.center, Obstacle.size);

            MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
            Bounds combinedBounds = new Bounds(meshRenderers[0].transform.position, Vector3.zero);
        }
    }

}
