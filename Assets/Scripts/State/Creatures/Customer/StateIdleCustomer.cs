using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateIdleCustomer : StateCustomer
{
    public StateIdleCustomer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();
        Context.CrossFadeInFixedTimeAnim("WAIT", 0.2f);

        Context.Needs.enoughEvent -= OnNeedsEnough;
        Context.Needs.enoughEvent += OnNeedsEnough;
    }

    public override void Execute()
    {
        base.Execute();
        Context.UpdateArm();
    }

    public override void Exit()
    {
        base.Exit();

        Context.Needs.enoughEvent -= OnNeedsEnough;
    }

    private void OnNeedsEnough()
    {
        Context.Events[CreatureController.EventType.NeedsEnough]?.Invoke(Context);
    }
}
