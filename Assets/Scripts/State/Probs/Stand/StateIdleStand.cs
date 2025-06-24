using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateIdleStand : StateStand
{
    public StateIdleStand(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    const int price = 120;
    int _numNeeds = 0;


    CustomerController _topCustomer = null;
    CustomerController TopCustomer
    {
        get { return _topCustomer; }
        set { _topCustomer = value; }
    }

    public override void Enter()
    {
        base.Enter();
        FindTopCustomer();

        Context.WaitingLine.topReachedEvents -= OnTopCustomerReached;
        Context.WaitingLine.topReachedEvents += OnTopCustomerReached;

        Managers.Event.TriggerEvent(Define.Events.OpeningBusiness);
    }

    public override void Execute()
    {
        base.Execute();
        FindTopCustomer();

        RotateHoldObject();
    }

    public override void Exit()
    {
        base.Exit();

        TopCustomer = null;
        Context.WaitingLine.topReachedEvents -= OnTopCustomerReached;
    }

    private void FindTopCustomer()
    {
        if (TopCustomer != null)
            return;

        if (Context.WaitingLine.IsEmpty == false)
        {
            TopCustomer = Context.WaitingLine.Peek() as CustomerController;
            _numNeeds = TopCustomer.Needs.NumNeeds;
        }
    }

    void OnTopCustomerReached()
    {
        TopCustomer.Events[CreatureController.EventType.NeedsEnough] -= OnTopCustomerNeedsEnough;
        TopCustomer.Events[CreatureController.EventType.NeedsEnough] += OnTopCustomerNeedsEnough;

        Context.StartCoroutine(Co_TransferToCustomer());
    }

    void OnTopCustomerNeedsEnough(CreatureController creature)
    {
        Context.AddMoney(price * _numNeeds);
        Managers.Sound.Play("SFX_Money_Get");

        TopCustomer.Events[CreatureController.EventType.NeedsEnough] -= OnTopCustomerNeedsEnough;
    }

    private void RotateHoldObject()
    {
        if (!TopCustomer || Context.WaitingLine.IsEmpty || !Context.Holder.HoldObject)
        {
            return;
        }

        Transform src = Context.Holder.HoldObject.transform;
        Transform dst = Context.InteractLookTarget;

        if (!src || !dst)
        {
            return;
        }

        Vector3 dir = dst.position - src.position;
        Vector3 dirXZ = dir;
        dirXZ.y = 0f;
        dirXZ = dirXZ.normalized;

        Quaternion lookRotation = Quaternion.LookRotation(dirXZ);
        src.transform.rotation = Quaternion.Slerp(src.transform.rotation, lookRotation, 3f * Time.deltaTime);
    }

    private IEnumerator Co_TransferToCustomer()
    {
        yield return Context.StartCoroutine(TopCustomer.Co_FindEmptyTable());

        Context.StartCoroutine(TopCustomer.Co_WaitNeedsEnough());

        float accTime = 0f;
        const float coolTime = 0.5f;

        while (true)
        {
            accTime += Time.deltaTime;

            if (accTime >= coolTime)
            {
                accTime -= coolTime;

                if (TopCustomer.State == Define.State.Move)
                {
                    Context.WaitingLine.Dequeue();
                    TopCustomer = null;

                    yield break;
                }

                if (Context.Stacker.IsEmpty ||
                    Context.Holder.HoldObject == null)
                {
                    continue;
                }

                if (!TopCustomer.Needs.IsEnough)
                {
                    GameObject gameObject = Context.Stacker.Pop();
                    TopCustomer.Stacker.Push(gameObject);
                }
            }

            yield return null;
        }
    }
}
