using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stand_DTConterollder : ProbController // Todo : ITipBox
{
    public Stacker Stacker { get; private set; } = null;
    public ObjectHolder Holder { get; private set; } = null;
    public WaitingLing_Stand_DT WaitingLine { get; private set; } = null;
    //public TipBox TipBox { get; private set; } = null;

    #region Section Work Property
    #endregion

    public override void Init()
    {
        base.Init();

        Holder = GetComponentInChildren<ObjectHolder>();
        Stacker = GetComponentInChildren<Stacker>();
        WaitingLine = GetComponentInChildren<WaitingLing_Stand_DT>();
        //TipBox = GetComponentInChildren<TipBox>();

        StateMachine.RegisterState<StateIdleStand_DT>(Define.State.Idle, this);

        ProbType = Define.ProbType.Stand;
        State = Define.State.Idle;

        #region Section Work Init
        #endregion
    }

    bool WorkConditionCheck()
    {
        bool value = Holder.IsEmpty &&
            !Stacker.IsEmpty &&
            !WaitingLine.IsEmpty &&
            WaitingLine.Peek.State == Define.State.Idle;
        return value;
    }

    protected override void Update()
    {
        base.Update();

        if(Input.GetKeyDown(KeyCode.K))
            WaitingLine.DequeueLine();
    }
}
