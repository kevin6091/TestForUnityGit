using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Stand_DTController : ProbController // Todo : ITipBox
{
    public Stacker Stacker { get; private set; } = null;
    public ObjectHolder Holder { get; private set; } = null;
    public WaitingLing_Stand_DT WaitingLine { get; private set; } = null;
    public GameObject PackageMoveParabolicTarget { get; private set; } = null;
    //public TipBox TipBox { get; private set; } = null;

    #region Section Work Property
    [field: SerializeField] Work NextWork_Serving_DT { get; set; } = null;
    [field: SerializeField] Work Work_Counter_DT { get; set; } = null;
    #endregion

    public override void Init()
    {
        base.Init();

        Holder = GetComponentInChildren<ObjectHolder>();
        Stacker = GetComponentInChildren<Stacker>();
        WaitingLine = GetComponentInChildren<WaitingLing_Stand_DT>();
        PackageMoveParabolicTarget = transform.Find("PackageMoveParabolicTarget").gameObject;
        //TipBox = GetComponentInChildren<TipBox>();

        StateMachine.RegisterState<StateIdleStand_DT>(Define.State.Idle, this);

        ProbType = Define.ProbType.Stand;
        State = Define.State.Idle;

        #region Section Work Init
        NextWork_Serving_DT.Context = this;
        Managers.Work.ActionAddNextWork.Invoke(Define.WorkType.Servine_DT, NextWork_Serving_DT);

        Work_Counter_DT.Context = this;
        Work_Counter_DT.ConditionCheck = Work_Counter_DT_ConditionCheck;
        #endregion
    }

    bool Work_Counter_DT_ConditionCheck()
    {
        bool value = Holder.IsEmpty &&
            !Stacker.IsEmpty &&
            !WaitingLine.IsEmpty &&
            WaitingLine.Peek.IsTopReached;
        return value;
    }

    protected override void Update()
    {
        base.Update();

        if(Input.GetKeyDown(KeyCode.K))
            WaitingLine.DequeueLine();
    }
}
