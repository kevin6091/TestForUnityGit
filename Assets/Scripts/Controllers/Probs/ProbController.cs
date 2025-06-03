using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Transactions;
using Unity.VisualScripting;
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
    public TargetHolder Target { get; private set; }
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
        Target = gameObject.GetOrAddComponent<TargetHolder>();

        Obstacle.carving = true;

        for(int i = 0; i < (int)EventType.END; ++i)
        {
            Events.Add((EventType)i, null);
        }
    }

    public bool MoveToTarget(float moveSpeed)
    {
        Target.DirectionXZ(out Vector3 dir);
        if (dir.magnitude <= Target.Range)
        {
            return true;
        }

        float dist = Mathf.Min(moveSpeed * Time.deltaTime, dir.magnitude);
        dir = dir.normalized;
        transform.position += dir * dist;
        return false;
    }
}
