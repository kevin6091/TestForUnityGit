using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateUsePhoneCustomer : StateCustomer
{
    Coroutine _coroutine = null;
    float _progress = 0f;

    public StateUsePhoneCustomer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();
        Context.CrossFadeInFixedTimeAnim("USE_PHONE", 0.2f);

        _coroutine = null;
        Context.InteractCollider.TriggerEnterEvents -= OnTriggerEnter;
        Context.InteractCollider.TriggerEnterEvents += OnTriggerEnter;

        Context.InteractCollider.TriggerStayEvents -= OnTriggerStay;
        Context.InteractCollider.TriggerStayEvents += OnTriggerStay;

        Context.InteractCollider.TriggerExitEvents -= OnTriggerExit;
        Context.InteractCollider.TriggerExitEvents += OnTriggerExit;
    }

    public override void Execute()
    {
        base.Execute();
    }

    public override void Exit()
    {
        base.Exit();

        if (_coroutine != null)
        {
            Context.StopCoroutine(_coroutine);
        }

        Context.InteractCollider.TriggerEnterEvents -= OnTriggerEnter;
        Context.InteractCollider.TriggerStayEvents -= OnTriggerStay;
        Context.InteractCollider.TriggerExitEvents -= OnTriggerExit;

        Context.Events[CreatureController.EventType.UsePhoneFinished]?.Invoke();
        Context.Events[CreatureController.EventType.UsePhoneFinished] = null;
    }

    private void OnTriggerEnter(Collider collider)
    {
        _coroutine = Context.StartCoroutine(Co_ProgressInteract(2f));
    }

    private void OnTriggerStay(Collider collider) 
    {
        PlayerController playerController = (Managers.Scene.CurrentScene as GameScene)?.GamePlayer;

        if(playerController.State == Define.State.Idle)
        {
            playerController.State = Define.State.Interact;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.tag == "Player")
        {
            if (_coroutine != null)
            {
                Context.StopCoroutine(_coroutine);
            }
        }
    }

    private IEnumerator Co_ProgressInteract(float time)
    {
        float accTime = 0f;
        float timeInv = 1f / time;
        _progress = 0f;

        while (true)
        {
            accTime += Time.deltaTime;
            _progress = Mathf.Min(accTime * timeInv, 1f);

            if (_progress >= 1f)
            {
                PlayerController playerController = (Managers.Scene.CurrentScene as GameScene)?.GamePlayer;
                playerController.State = Define.State.Idle;
                Context.State = Define.State.Idle;
                yield break;
            }

            yield return null;
        }
    }
}
