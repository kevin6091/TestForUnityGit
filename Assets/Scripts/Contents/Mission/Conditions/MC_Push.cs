using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MC_Push : MissionCondition
{
    [SerializeField] Stacker _stacker = null;
    [SerializeField] int _numPush = 0;
    [SerializeField] Define.ItemType _type = Define.ItemType.END;

    private Needs _needs = null;

    private void Awake()
    {
        _needs = new Needs(_type, _numPush);
    }

    private void Start()
    {
        _stacker.pushEvent += OnPushed;
    }

    private void OnPushed()
    {
        if(_stacker.ItemType != _needs.NeedType)
        {
            return;
        }

        _needs.AquireNeed();

        if(_needs.IsEnough)
        {
            Complete(this);
        }
    }
}
