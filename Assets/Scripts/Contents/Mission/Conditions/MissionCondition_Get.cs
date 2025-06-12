using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionCondition_Get : MissionCondition
{
    [SerializeField] Stacker _stacker = null;
    [SerializeField] int _numGet = 0;
    [SerializeField] Define.ItemType _type = Define.ItemType.END;

    private Needs _needs = null;

    private void Awake()
    {
        _needs = new Needs(_type, _numGet);
    }

    private void Start()
    {
        _stacker.pushEvent += OnPushedPlayerStacker;
    }

    private void OnPushedPlayerStacker()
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
