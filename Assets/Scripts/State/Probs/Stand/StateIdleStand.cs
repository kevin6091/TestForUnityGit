using System.Collections;
using UnityEngine;

public class StateIdleStand : StateStand
{
    public StateIdleStand(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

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
    }

    public override void Execute()
    {
        base.Execute();
        FindTopCustomer();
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

        if (Context.IsWaitingLineEmpty == false &&
            Context.WaitingLine.Peek().State != Define.State.UsePhone)
        {
            TopCustomer = Context.WaitingLine.Peek() as CustomerController;
        }
    }

    void OnTopCustomerReached()
    {
        TopCustomer.SetActiveUINeeds(true);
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

                if (TopCustomer.State == Define.State.Move)
                {
                    Context.WaitingLine.Dequeue();
                    TopCustomer.SetActiveUINeeds(false);
                    TopCustomer = null;
                    yield break;
                }

                if (Context.Stacker.IsEmpty || Context.Holder.HoldObject == null)
                {
                    continue; 
                }

                if(!TopCustomer.Needs.IsEnough)
                {
                    GameObject gameObject = Context.Stacker.Pop();
                    TopCustomer.Stacker.Push(gameObject);
                    Context.AddMoney(120);
                }
            }

            yield return null;
        }
    }
}
