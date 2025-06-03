using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    
    public override void Init()
    {
        base.Init();

        UI_Needs = Managers.UI.MakeWorldSpaceUI<UI_Needs>(transform);

        StateMachine.RegisterState<StateIdleVehicle>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMoveVehicle>(Define.State.Move, this);

        ProbType = Define.ProbType.Vehicle;
        State = Define.State.Idle;
    }
}
