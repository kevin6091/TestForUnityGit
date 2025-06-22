using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class VehicleController : ProbController
{
    private Needs _needs = null;
    public Needs Needs
    {
        get { return _needs; }
        set
        {
            _needs = value;
            if (_UI_Needs != null)
            {
                _UI_Needs.SetUpNeeds(Needs);
            }
        }
    }

    private UI_Needs _UI_Needs = null;
    public UI_Needs UI_Needs
    {
        get { return _UI_Needs; }
        set
        {
            _UI_Needs = value;
            if (_UI_Needs != null)
            {
                _UI_Needs.SetUpNeeds(Needs);
            }
        }
    }
    public int WaitingLineIndex { get; set; } = 0;
    public TargetHolder Target { get; set; } = null;
    public bool IsStoped { get; set; } = false;
    public bool IsTopReached { get { return IsStoped && WaitingLineIndex == 0; } }
    public Action DequeueAction { get; set; } = null;
    public bool IsSatisfiedNees { get; set; } = false;
    public int NumItem { get; set; } = 0;
    public Transform TargetTransform { get; set; } = null;


    public override void Init()
    {
        base.Init();

        UI_Needs = Managers.UI.MakeWorldSpaceUI<UI_Needs>(transform);

        StateMachine.RegisterState<StateIdleVehicle>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMoveVehicle>(Define.State.Move, this);

        ProbType = Define.ProbType.Vehicle;
        State = Define.State.Idle;

        Target = gameObject.GetOrAddComponent<TargetHolder>();

        TargetTransform = transform;
    }

    public bool MoveToTarget(float moveSpeed)
    {
        Target.DirectionXZ(out Vector3 dir);
        if(dir.magnitude <= Target.Range)
        {
            return true;
        }

        float dist = Mathf.Min(moveSpeed * Time.deltaTime, dir.magnitude);
        dir = dir.normalized;
        transform.position += dir * dist;

        return false;
    }
}
