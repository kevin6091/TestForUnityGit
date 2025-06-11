using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public abstract class StateAppleTree : State
{
    AppleTreeController _context;

    protected AppleTreeController Context { get => _context; }


    public StateAppleTree(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine)
    {
        _context = (AppleTreeController)context;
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

