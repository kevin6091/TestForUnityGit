using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateIdlePlayer : StatePlayer, IKeyHandler
{
    public StateIdlePlayer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    Coroutine _animLoopCoroutine = null;

    public override void Enter() 
    {
        base.Enter();

        _animLoopCoroutine = Context.StartCoroutine(Co_RandAnimLoop());
    }

    public override void Execute() 
    {
        base.Execute();

        Context.UpdateArm();
    }

    public override void Exit() 
    { 
        base.Exit();

        if(_animLoopCoroutine != null)
        {
            Context.StopCoroutine(_animLoopCoroutine);
            _animLoopCoroutine = null;
        }
    }

    public void OnKeyboard()
    {
        return;
    }

    private IEnumerator Co_RandAnimLoop()
    {
        int rand = UnityEngine.Random.Range(1, 7);
        string animTag = $"IDLE_{rand}";

        Context.CrossFadeInFixedTimeAnim(animTag, 0.2f);

        yield return null;
        while (Context.Anim.IsInTransition(0))
        {
            yield return null;
        }

        while(true)
        {
            AnimatorStateInfo info = Context.Anim.GetCurrentAnimatorStateInfo(0);
            if (info.normalizedTime >= 1f)
            {
                _animLoopCoroutine = Context.StartCoroutine(Co_RandAnimLoop());
                yield break;
            }

            yield return null;
        }
    }
}
