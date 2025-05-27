using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;

public class StateIdleStand : StateStand
{
    public StateIdleStand(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    CustomerController _topCustomer = null;
    CustomerController TopCustomer
    {
        get { return _topCustomer; }
        set
        {
            if (_topCustomer != null)
            {
                _topCustomer.Events[CustomerController.EventType.TargetReached] -= OnTopCustomerReached;
            }

            _topCustomer = value;

            if (_topCustomer != null)
            {
                _topCustomer.Events[CustomerController.EventType.TargetReached] -= OnTopCustomerReached;
                _topCustomer.Events[CustomerController.EventType.TargetReached] += OnTopCustomerReached;
            }
        }
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Execute()
    {
        base.Execute();

        if (TopCustomer == null &&
            Context.IsStackerEmpty == false &&
            Context.IsWaitingLineEmpty == false)
        {
            TopCustomer = Context.WaitingLine.Peek() as CustomerController;
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    private void OnTopCustomerReached()
    {
        Context.StartCoroutine(Co_TransferToCustomer());
    }

    private IEnumerator Co_TransferToCustomer()
    {
        float accTime = 0f;
        const float coolTime = 0.5f;

        while (true)
        {
            accTime += Time.deltaTime;

            if (accTime >= coolTime)
            {
                accTime -= coolTime;

                GameObject gameObject = Context.Stacker.Pop();

                if (gameObject == null)
                {
                    continue;
                }

                TopCustomer.Stacker.Push(gameObject);

                if (TopCustomer.Needs.IsEnough)
                {
                    Context.WaitingLine.Dequeue();
                    TopCustomer = Context.WaitingLine.Peek() as CustomerController;
                    yield break;
                }
            }

            yield return null;
        }
    }
}
