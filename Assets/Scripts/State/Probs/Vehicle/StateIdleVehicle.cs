using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateIdleVehicle : StateVehicle
{
    public StateIdleVehicle(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();

        //Context.CrossFadeInFixedTimeAnim("WAIT", 0.2f);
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
