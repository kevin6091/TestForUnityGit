using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneratorController : ProbController
{
    public Stacker Stacker { get; private set; } = null;
    public float GenerateSpeed { get; set; } = 2f;
    private Coroutine _coroutine = null;

    [field: SerializeField] Work NextWork_BugerGenerator { get; set; } = null;

    public override void Init()
    {
        base.Init();

        Stacker = GetComponentInChildren<Stacker>();
        StateMachine.RegisterState<StateIdleGenerator>(Define.State.Idle, this);
        StateMachine.RegisterState<StateWaitGenerator>(Define.State.Wait, this);
        State = Define.State.Idle;

        Stacker.MaxSize = 10;

        List<Vector3> offsets = new List<Vector3>();
        offsets.Add(new Vector3(0f, 0f, 0.2f));
        offsets.Add(new Vector3(0f, 0f, -0.2f));
        Stacker.SetOffsets(offsets);

        // Work Init
        NextWork_BugerGenerator.Stacker = Stacker;
        NextWork_BugerGenerator.ConditionCheck = IsStackerEmpty;
    }

    public bool IsStackerEmpty()
    {
        return !Stacker.IsEmpty;
    }
}
