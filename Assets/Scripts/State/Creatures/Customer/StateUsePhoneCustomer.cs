using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateUsePhoneCustomer : StateCustomer
{
    Coroutine _coroutine = null;
    Progress _progress = null;
    UI_InteractGauge _interactGauge = null;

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

        _progress = Managers.Resource.Instantiate("Progress", Context.transform).GetComponent<Progress>();
        _interactGauge = Managers.Resource.Instantiate("UI/WorldSpace/UI_InteractGauge", Context.transform).GetComponent<UI_InteractGauge>();

        _progress.transform.SetParent(Context.transform);
        _interactGauge.transform.SetParent(Context.transform);

        _progress.ProgressChangedEvents -= OnProgressChanged;
        _progress.ProgressChangedEvents += OnProgressChanged;
        _progress.ProgressCompleteEvents -= OnProgressComplete;
        _progress.ProgressCompleteEvents += OnProgressComplete;
        _progress.ProgressDecorator -= ProgressDeco;
        _progress.ProgressDecorator += ProgressDeco;

        Managers.Event.TriggerEvent(Define.Events.CustomerUsePhoneEnter);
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

        _progress.ProgressChangedEvents -= OnProgressChanged;
        _progress.ProgressCompleteEvents -= OnProgressComplete;
        _progress.ProgressDecorator -= ProgressDeco;

        Managers.Resource.Destroy(_progress.gameObject, 0f);
        _progress = null;

        _interactGauge.Destroy();
        _interactGauge = null;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.tag == "Player")
        {
            _progress.MyReset();
            _interactGauge.Ratio = 0f;
        }
    }

    private void OnTriggerStay(Collider collider)
    {
        if (collider.tag == "Player")
        {
            PlayerController playerController = (Managers.Scene.CurrentScene as GameScene)?.GamePlayer;
            if(playerController.State == Define.State.Idle)
            {
                playerController.State = Define.State.Interact;
            }

            _progress.Process();
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.tag == "Player")
        {
            _progress.MyReset();
            _interactGauge.Ratio = 0f;
        }
    }

    private bool ProgressDeco(Progress progress)
    {
        return true;
    }
    private void OnProgressComplete(Progress progress)
    {
        PlayerController playerController = (Managers.Scene.CurrentScene as GameScene)?.GamePlayer;
        playerController.State = Define.State.Idle;
        Context.State = Define.State.Idle;
    }

    private void OnProgressChanged(Progress progress)
    {
        _interactGauge.Ratio = progress.ProgressRatio;
    }
}
