using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class StateMoveVehicle : StateVehicle
{
    public StateMoveVehicle(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();

        //Context.CrossFadeInFixedTimeAnim("WAIT", 0.2f);
    }

    public override void Execute()
    {
        base.Execute();

        if(Context.MoveToTarget(10.0f))
        {
            Context.State = Define.State.Idle;
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
