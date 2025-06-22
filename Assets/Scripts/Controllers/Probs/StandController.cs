using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class StandController : ProbController, ITipBox
{
    public Stacker Stacker { get; private set; } = null;
    public ObjectHolder Holder { get; private set; } = null;
    public WaitingLine WaitingLine { get; private set; } = null;
    public TipBox TipBox { get; private set; } = null;

    [SerializeField]
    private Define.ItemType _needsType = Define.ItemType.Apple;

    [SerializeField]
    private Transform _interactLookTarget = null;
    public Transform InteractLookTarget {  get { return _interactLookTarget; } }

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

        GameObject bluePrint = Managers.Item.CreateBluePrint(Define.ItemType.Apple).gameObject;
        bluePrint.transform.SetParent(transform, false);
        bluePrint.transform.position = Stacker.transform.position;

        ProbType = Define.ProbType.Stand;

        StateMachine.RegisterState<StateIdleStand>(Define.State.Idle, this);
    }

    public override void Init()
    {
        base.Init();

        State = Define.State.Idle;

        Stacker.MaxSize = 30;
        Stacker.OverflowProc = Stacker.OverflowProcType.Discard;

        //  Todo : Refactoring
        WaitingLine.Offset = WaitingLine.transform.forward * -1f * 2.5f;

        #region Section Work Init
        // BugerSeving Stand
        NextWork_BugerServing_Stand.Context = this;
        Managers.Work.ActionAddNextWork.Invoke(Define.WorkType.Serving_Stand, NextWork_BugerServing_Stand);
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

    public void AddMoney(int money)
    {
        TipBox.AddMoney(money);
    }
}
