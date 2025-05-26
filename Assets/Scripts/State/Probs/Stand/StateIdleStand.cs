using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateIdleStand : StateStand
{
    public StateIdleStand(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    float _accTime = 0f;
    float _coolTime = 0.5f;
    CustomerController _lastCustomer = null;

    public override void Enter()
    {
        base.Enter();
        _accTime = 0f;
    }

    public override void Execute()
    {
        base.Execute();


        if( _lastCustomer == null)
        {
            if (!Context.IsStackerEmpty &&
                !Context.IsWaitingLineEmpty &&
                Context.WaitingLine.IsTopReached())
            {
                CreatureController creature = Context.WaitingLine.Peek();
                CustomerController customer = creature as CustomerController;
                _lastCustomer = customer;
            }
        }

        _accTime += Time.deltaTime;
        if (_accTime >= _coolTime)
        {
            _accTime -= _coolTime;

            if (_lastCustomer != null &&
                !_lastCustomer.Needs.IsEnough)
            {
                GameObject gameObject = Context.Stacker.Pop();
                _lastCustomer.Stacker.Push(gameObject);

                if (_lastCustomer.Needs.IsEnough)
                {
                    Context.WaitingLine.Dequeue();
                    _lastCustomer = null;
                }
            }            
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}
