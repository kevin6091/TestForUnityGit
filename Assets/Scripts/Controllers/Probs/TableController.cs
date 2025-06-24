using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TableController : ProbController, ITipBox
{
    public Stacker Stacker { get; private set; } = null;
    public TipBox TipBox { get; private set; } = null;

    private List<ObjectHolder> _holders = new List<ObjectHolder>();

    public List<ObjectHolder> Holders { get { return _holders; } }

    #region Scetion Work Property
    [field: SerializeField] Work Work_Trash { get; set; } = null;
    public List<Item> Trashes { get; set; } = new List<Item>();

    private Transform _trashRoot = null;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        ObjectHolder[] holders = transform.GetComponentsInChildren<ObjectHolder>();
        foreach (ObjectHolder holder in holders)
        {
            holder.LeaveEvents += OnLeaveCustomer;
            _holders.Add(holder);
        }

        Stacker = GetComponentInChildren<Stacker>();
        TipBox = GetComponentInChildren<TipBox>();
        StateMachine.RegisterState<StateIdleTable>(Define.State.Idle, this);
        StateMachine.RegisterState<StateCorruptTable>(Define.State.Corrupt, this);

        GameObject trashRootObject = new GameObject { name = "Trashes" };
        _trashRoot = trashRootObject.transform;
        _trashRoot.SetParent(transform);
        _trashRoot.localPosition = Vector3.zero;

        ProbType = Define.ProbType.Table_2;
    }

    public override void Init()
    {
        base.Init();
        State = Define.State.Idle;

        #region Scetion Work Init
        Work_Trash.Context = this;
        Work_Trash.ConditionCheck = IsTableCorrupt;
        #endregion
    }

    public bool IsTableCorrupt()
    {
        return State == Define.State.Corrupt;
    }

    public void OnLeaveCustomer()
    {
        for(int i = 0; i < UnityEngine.Random.Range(3, 7); i++)
        {
            Item trash = Managers.Item.Create(Define.ItemType.Trash);
            trash.gameObject.SetActive(false);
            trash.transform.position = Stacker.transform.position;
            trash.transform.SetParent(_trashRoot);

            Trashes.Add(trash);
        }

        foreach (ObjectHolder holder in _holders)
        {
            if (!holder.IsEmpty)
            {
                return;
            }
        }

        State = Define.State.Corrupt;
    }

    public static bool HasEmptySeat(ProbController prob)
    {
        if (prob == null)
        {
            return false;
        }

        TableController table = prob as TableController;
        if (table == null)
        {
            return false;
        }

        if(prob.State != Define.State.Idle)
        {
            return false;
        }

        foreach (ObjectHolder holder in table._holders)
        {
            if (!holder.IsUsed &&
                holder.IsEmpty)
            {
                return true;
            }
        }

        return false;
    }

    public ObjectHolder GetEmptySeat()
    {
        foreach (ObjectHolder holder in _holders)
        {
            if (holder.IsEmpty)
            {
                return holder;
            }
        }

        return null;
    }

    public void AddMoney(int money)
    {
        TipBox.AddMoney(money);
    }

    public void ClearHolders()
    {
        foreach (ObjectHolder holder in _holders)
        {
            holder.Clear();
        }
    }
}