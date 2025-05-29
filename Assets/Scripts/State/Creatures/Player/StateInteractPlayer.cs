using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateInteractPlayer : StatePlayer
{
    public StateInteractPlayer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();
        Context.CrossFadeInFixedTimeAnim("INTERACT", 0.2f);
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
