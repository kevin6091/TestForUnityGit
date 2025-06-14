using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateStand_DT : State
{
    Stand_DTController _context;
    protected Stand_DTController Context { get { return _context; } }

    public StateStand_DT(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine)
    {
        _context = (Stand_DTController)context;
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
