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

        Context.CrossFadeInFixedTimeAnim("RUN", 0.2f);
        Context.LeanStacker(Quaternion.Euler(new Vector3(-5f, 0f, 0f)), 0.2f);
        Context.SetDestinationToTarget();

        Context.Target.Events[TargetHolder.EventType.TargetChanged] -= OnTargetChanged;
        Context.Target.Events[TargetHolder.EventType.TargetChanged] += OnTargetChanged;
    }

    public override void Execute()
    {
        base.Execute();

        Context.RotateToTarget();
        Context.UpdateArm();

        if (Context.IsReachedTarget())
        {
            Context.State = Define.State.Idle;
            Context.Events[EmployeeController.EventType.TargetReached]?.Invoke();
        }

        Debug.Log(Context.Target.TargetObj);
    }

    public override void Exit()
    {
        base.Exit();

        Context.LeanStacker(Quaternion.Euler(new Vector3(2f, 0f, 0f)), 0.15f);
        Context.LeanStacker(Quaternion.identity, 0.1f, 0.15f);
        Context.Agent.ResetPath();

        Context.Target.Events[TargetHolder.EventType.TargetChanged] -= OnTargetChanged;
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
