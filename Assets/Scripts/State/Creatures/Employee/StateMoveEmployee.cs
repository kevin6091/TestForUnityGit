using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMoveEmployee : StateEmployee
{
    public StateMoveEmployee(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();

        Context.Anim.speed = Context.Stat.MoveSpeed / 3f;

        Context.Target.Events[TargetHolder.EventType.TargetChanged] -= OnTargetChanged;
        Context.Target.Events[TargetHolder.EventType.TargetChanged] += OnTargetChanged;

        Context.CrossFadeInFixedTimeAnim("MOVE", 0.2f);
        Context.LeanStacker(Quaternion.Euler(-40f, 0f, 0f), 0.2f);
        if (Context.SetDestinationToTarget() == false)
        {
            Context.State = Define.State.Idle;
        }
    }

    public override void Execute()
    {
        base.Execute();

        //  Context.RotateToTarget();
        Context.UpdateArm();

        if (Context.IsReachedTarget() ||
            Context.Agent.isStopped == true)
        {
            Context.State = Define.State.Idle;
            Context.Events[EmployeeController.EventType.TargetReached]?.Invoke(Context);
        }
    }

    public override void Exit()
    {
        base.Exit();

        Context.LeanStacker(Quaternion.Euler(10f, 0f, 0f), 0.15f);
        Context.LeanStacker(Quaternion.identity, 0.1f, 0.15f);
        Context.Agent.ResetPath();

        Context.Target.Events[TargetHolder.EventType.TargetChanged] -= OnTargetChanged;

        Context.Anim.speed = 1f;
    }

    private void OnTargetChanged()
    {
        if (null == Context.Target.TargetObj)
        {
            Context.State = Define.State.Idle;
            return;
        }

        Context.SetDestinationToTarget();
    }
}
