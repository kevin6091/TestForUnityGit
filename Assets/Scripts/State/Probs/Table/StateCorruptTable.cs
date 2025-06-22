using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateCorruptTable : StateTable
{
    public StateCorruptTable(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    { }

    List<GameObject> _renderTrashes = new List<GameObject>();

    public override void Enter()
    {
        base.Enter();

        //for(int i = 0; i < Context.Holders.Count; ++i)
        //{
        //    GameObject trashObject = Managers.Item.Create(Define.ItemType.Trash).gameObject;
        //    trashObject.transform.position = Context.Holders[i].transform.position;

        //    _renderTrashes.Add(trashObject);
        //}

        GameObject trashObject = Managers.Item.Create(Define.ItemType.Trash).gameObject;
        trashObject.transform.position = Context.Stacker.transform.position;
        _renderTrashes.Add(trashObject);

        //  TODO: RenderTrash, Chair Anim
    }

    public override void Execute()
    {
        base.Execute();

        if(Context.Trashes.Count == 0)
        {
            Context.State = Define.State.Idle;
        }
    }

    public override void Exit()
    {
        base.Exit();

        Context.ClearHolders();

        foreach(GameObject go in _renderTrashes)
        {
            Managers.Item.Destoy(go);
        }

        _renderTrashes.Clear();
    }
}