using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateAngryCustomer : StateCustomer
{
    public StateAngryCustomer(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    public override void Enter()
    {
        base.Enter();

        int randValue = UnityEngine.Random.Range(0, 1);

        switch(randValue)
        {
            case 0:
                Context.CrossFadeInFixedTimeAnim("ANGRY1", 0.2f);
                break;

            case 1:
                Context.CrossFadeInFixedTimeAnim("ANGRY2", 0.2f);
                break;
        }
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
