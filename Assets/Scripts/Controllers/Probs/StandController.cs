using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StandController : ProbController, ITipBox
{
    public Stacker Stacker { get; private set; } = null;
    public ObjectHolder Holder { get; private set; } = null;
    public WaitingLine WaitingLine { get; private set; } = null;
    public TipBox TipBox { get; private set; } = null; 

    public bool IsWaitingLineEmpty
    { get { return WaitingLine == null || WaitingLine.IsEmpty; } }

    public bool IsStackerEmpty
    { get { return Stacker == null || Stacker.IsEmpty; } }

    [field: SerializeField] Work NextWork_BugerServing_Stand { get; set; } = null;
    [field: SerializeField] Work Work_Counter { get; set; } = null;


    public override void Init()
    {
        base.Init();

        Holder = GetComponentInChildren<ObjectHolder>();
        Stacker = GetComponentInChildren<Stacker>();
        WaitingLine = GetComponentInChildren<WaitingLine>();
        TipBox = GetComponentInChildren<TipBox>();

        StateMachine.RegisterState<StateIdleStand>(Define.State.Idle, this);

        ProbType = Define.ProbType.Stand;
        State = Define.State.Idle;

        WaitingLine.topReachedEvents += OnWaitingLineTopReached;

        //  Todo : Refactoring
        WaitingLine.Offset = WaitingLine.transform.forward * -1f * 2f;

        // Work Init
        NextWork_BugerServing_Stand.Stacker = Stacker;
        Managers.Work.ActionAddNextWork.Invoke(Define.WorkType.BugerServing_Stand, NextWork_BugerServing_Stand);
        //Work.ConditionCheck = IsEmptyEmployee;
    }

    bool IsEmptyEmployee()
    {
        return Holder.IsEmpty;
    }

    private void OnWaitingLineTopReached()
    {

    }

    public void AddMoney(int money)
    {
        TipBox.AddMoney(money);
    }
}
