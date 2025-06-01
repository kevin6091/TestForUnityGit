using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateStand_DT : State
{
    Stand_DTConterollder _context;
    protected Stand_DTConterollder Context { get { return _context; } }

    public StateStand_DT(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine)
    {
        _context = (Stand_DTConterollder)context;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Execute()
    {
        base.Execute();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
