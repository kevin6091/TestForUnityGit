using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateIdleEmployee : StateEmployee
{
    public StateIdleEmployee(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();
        AnimatorClipInfo[] info = Context.Anim.GetCurrentAnimatorClipInfo(0);
        Context.CrossfadeAnim("WAIT", 0.2f);
        info = Context.Anim.GetCurrentAnimatorClipInfo(0);
        int a = 0;
        a++;
    }

    public override void Execute()
    {
        base.Execute();

        Context.UpdateArm();
        AnimatorClipInfo[] info = Context.Anim.GetCurrentAnimatorClipInfo(0);
        int a = 0;
        a++;
    }

    public override void Exit()
    {
        base.Exit();
    }
}
