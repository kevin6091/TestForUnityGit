using JetBrains.Annotations;
using System;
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
        FindTopCustomer();
    }

    public override void Execute()
    {
        base.Execute();
        FindTopCustomer();
    }

    public override void Exit()
    {
        base.Exit();
    }

    private void FindTopCustomer()
    {
        if (TopCustomer != null)
            return;

        if (Context.IsWaitingLineEmpty == false)
        {
            TopCustomer = Context.WaitingLine.Peek() as CustomerController;
        }
    }

    void OnTopCustomerReached()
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

                if(Context.Stacker.IsEmpty)
                {
                    continue;
                }

                GameObject gameObject = Context.Stacker.Pop();

                TopCustomer.Stacker.Push(gameObject);

                if (TopCustomer.Needs.IsEnough)
                {
                    Context.WaitingLine.Dequeue();
                    TopCustomer = null;
                    yield break;
                }
            }

            yield return null;
        }
    }
}
