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

    private IEnumerator Co_RandAnimLoop(float waitTime = 0f)
    {
        yield return new WaitForSeconds(Mathf.Max(waitTime - 0.4f, 0f));

        int rand = UnityEngine.Random.Range(1, 7);
        string animTag = $"IDLE_{rand}";

        Context.CrossFadeInFixedTimeAnim(animTag, 0.2f);

        yield return null;
        while (Context.Anim.IsInTransition(0))
        {
            yield return null;
        }

        AnimatorClipInfo[] clipInfo = Context.Anim.GetCurrentAnimatorClipInfo(0);
        if (clipInfo.Length > 0)
        {
            _animLoopCoroutine = Context.StartCoroutine(Co_RandAnimLoop(clipInfo[0].clip.length));
        }
        else
        {
            Debug.LogWarning("No AnimatorClipInfo found on layer 0.");
            _animLoopCoroutine = Context.StartCoroutine(Co_RandAnimLoop(1.0f)); // fallback duration
        }

    }
}
