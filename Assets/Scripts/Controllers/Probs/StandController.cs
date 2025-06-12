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

    [SerializeField]
    private Define.ItemType _needsType = Define.ItemType.Apple;

    public bool IsWaitingLineEmpty
    { get { return WaitingLine == null || WaitingLine.IsEmpty; } }

    public bool IsStackerEmpty
    { get { return Stacker == null || Stacker.IsEmpty; } }

    #region Scetion Work Property
    [field: SerializeField] Work NextWork_BugerServing_Stand { get; set; } = null;
    [field: SerializeField] Work Work_Counter { get; set; } = null;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        Holder = GetComponentInChildren<ObjectHolder>();
        Stacker = GetComponentInChildren<Stacker>();
        WaitingLine = GetComponentInChildren<WaitingLine>();
        TipBox = GetComponentInChildren<TipBox>();
        NeedsIndicator needs = gameObject.GetOrAddComponent<NeedsIndicator>();

        needs.NeedsType = Define.ItemType.Apple;

        ProbType = Define.ProbType.Stand;

        StateMachine.RegisterState<StateIdleStand>(Define.State.Idle, this);
    }

    public override void Init()
    {
        base.Init();

        State = Define.State.Idle;

        WaitingLine.topReachedEvents += OnWaitingLineTopReached;

        //  Todo : Refactoring
        WaitingLine.Offset = WaitingLine.transform.forward * -1f * 2f;

        #region Section Work Init
        // BugerSeving Stand
        NextWork_BugerServing_Stand.Context = this;
        Managers.Work.ActionAddNextWork.Invoke(Define.WorkType.BugerServing_Stand, NextWork_BugerServing_Stand);
        // Counter
        Work_Counter.ConditionCheck = WorkConditionCheck;
        Work_Counter.Context = this;
        #endregion
    }

    bool WorkConditionCheck()
    {
        bool value = Holder.IsEmpty &&
            !Stacker.IsEmpty &&
            !WaitingLine.IsEmpty &&
            WaitingLine.Peek().State == Define.State.Idle;
        return value;
    }

    private void OnWaitingLineTopReached()
    {

    }

    public void AddMoney(int money)
    {
        TipBox.AddMoney(money);
    }
}
