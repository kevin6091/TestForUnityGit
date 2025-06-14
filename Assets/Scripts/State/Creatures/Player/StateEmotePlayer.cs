using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StateEmotePlayer : StatePlayer
{
    public StateEmotePlayer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    Coroutine _rotateCoroutine = null;

    public override void Enter()
    {
        base.Enter();

        Emote.EmoteType emoteType = Context.Emote.Type;

        switch (emoteType)
        {
            case Emote.EmoteType.Nice:
                Context.CrossFadeInFixedTimeAnim("EMOTE_NICE", 0.2f);
                break;

            default:
                Context.State = Define.State.Idle;
                break;
        }

        Context.Stacker.Render = false;

        _rotateCoroutine = Context.StartCoroutine(Context.Co_RotateToTarget_XZ(Camera.main.gameObject, 0.5f));
    }

    public override void Execute()
    {
        base.Execute();

        AnimatorStateInfo stateInfo = Context.Anim.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime >= 1f - Mathf.Epsilon && 
            Context.Anim.IsInTransition(0) == false)
        {
            Context.State = Define.State.Idle;
        }

        Context.UpdateArmToZero();
    }

    public override void Exit()
    {
        base.Exit();

        Context.Stacker.Render = true;

        if(_rotateCoroutine != null)
        {
            Context.StopCoroutine(_rotateCoroutine);
            _rotateCoroutine = null;
        }
    }
}
