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

        Holder = Util.FindChild<ObjectHolder>(gameObject, "ObjectHolder", false);
        Stacker = Util.FindChild<Stacker>(gameObject, "Stacker", false);
        WaitingLine = Util.FindChild<WaitingLing_Stand_DT>(gameObject, "WaitingLing_Stand_DT", false);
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
}
