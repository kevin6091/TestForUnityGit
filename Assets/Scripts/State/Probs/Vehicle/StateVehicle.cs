using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateVehicle : State
{
    VehicleController _context;
    protected VehicleController Context { get { return _context; } }

    public StateVehicle(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine)
    {
        _context = (VehicleController)context;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Execute()
    {
        base.Execute();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
