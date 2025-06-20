using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class StateEatCustomer : StateCustomer
{
    public StateEatCustomer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();

        Context.CrossFadeInFixedTimeAnim("EAT", 0.2f);

        //Context.CrossFadeInFixedTimeSeparateAnim("EAT", "SIT", 0.2f);

        //Context.Agent.updatePosition = false;
        //Context.StartCoroutine(Context.Co_LerpToObject_Wrap(Context.Target.TargetObj, 0.2f));
        //Context.StartCoroutine(Context.Co_SlerpRotationToObject(Context.Target.TargetObj, 0.2f));
    }

    public override void Execute()
    {
        base.Execute();

        Context.UpdateArm();
    }

    public override void Exit()
    {
        base.Exit();

        Context.Agent.updatePosition = true;

        Context.EndSeparateAnim(0.2f);
    }
}
