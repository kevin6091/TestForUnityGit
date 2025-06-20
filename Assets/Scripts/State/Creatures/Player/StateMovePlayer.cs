using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StateMovePlayer : StatePlayer, IKeyHandler
{
    public StateMovePlayer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter() 
    {
        base.Enter();

        Context.CrossFadeInFixedTimeAnim("MOVE", 0.2f);
        Context.LeanStacker(Quaternion.Euler(-40f, 0f, 0f), 0.2f);
    }

    public override void Execute() 
    {
        base.Execute();

        Context.Anim.SetFloat("speed", Context.Stat.MoveSpeed); 

        if(Context.MoveDirection.magnitude < Mathf.Epsilon)
        {
            Context.State = Define.State.Idle;
            return;
        }

        Context.Agent.Move(Context.MoveDirection * Time.deltaTime * Context.Stat.MoveSpeed);
        Context.transform.rotation = Quaternion.Slerp(Context.transform.rotation, Quaternion.LookRotation(Context.MoveDirection), 0.2f);

        Context.UpdateArm();
    }

    public override void Exit() 
    {
        base.Exit();

        Context.LeanStacker(Quaternion.Euler(10f, 0f, 0f), 0.15f);
        Context.LeanStacker(Quaternion.identity, 0.1f, 0.15f);
    }

    public void OnKeyboard()
    {
        return;
    }
}
