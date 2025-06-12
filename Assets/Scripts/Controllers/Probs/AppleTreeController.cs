using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AppleTreeController : ProbController
{
    public Stacker Stacker { get; private set; } = null;

    [field : SerializeField]
    public float GenerateSpeed { get; set; } = 2f;

    [field: SerializeField] Work NextWork_WorkAppleTree { get; set; } = null;

    private List<ObjectHolder> _holders = new List<ObjectHolder>();
    public List<GameObject> SampleApples { get; private set; } = new List<GameObject>();

    protected override void Awake()
    {
        base.Awake();

        ProbType = Define.ProbType.AppleTree;

        Stacker = GetComponentInChildren<Stacker>();
        StateMachine.RegisterState<StateIdleAppleTree>(Define.State.Idle, this);
        StateMachine.RegisterState<StateWaitAppleTree>(Define.State.Wait, this);

        ObjectHolder[] holders = GetComponentsInChildren<ObjectHolder>();
        _holders = new List<ObjectHolder>(holders);
    }

    public override void Init()
    {
        base.Init();

        foreach (ObjectHolder holder in _holders)
        {
            GameObject appleObject = Managers.Item.Create(Define.ItemType.Apple).gameObject;
            appleObject.transform.SetParent(holder.transform);
            appleObject.transform.localRotation = Quaternion.identity;
            appleObject.transform.localPosition = Vector3.zero;
            appleObject.transform.localScale = Vector3.one;

            SampleApples.Add(appleObject);
        }

        State = Define.State.Idle;

        Stacker.MaxSize = 10;

        List<Vector3> offsets = new List<Vector3>();
        offsets.Add(new Vector3(0f, 0f, 0.2f));
        offsets.Add(new Vector3(0f, 0f, -0.2f));
        Stacker.SetLineOffsets(offsets);

        // Work Init
        NextWork_WorkAppleTree.Context = this;
        NextWork_WorkAppleTree.ConditionCheck = IsStackerEmpty;
    }

    public bool IsStackerEmpty()
    {
        return !Stacker.IsEmpty;
    }
}
