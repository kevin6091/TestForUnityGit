using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionCondition_TransferItem : MissionCondition
{
    [SerializeField] Stacker _stacker = null;
    [SerializeField] int _numTranfer = 0;
    [SerializeField] Define.ItemType _type = Define.ItemType.END;

    private Needs _needs = null;

    private void Awake()
    {
        _needs = new Needs(_type, _numTranfer);
    }

    private void Start()
    {
        _stacker.popEvent += OnPushedPlayerStacker;
    }

    private void OnPushedPlayerStacker()
    {
        if (_stacker.ItemType != _needs.NeedType)
        {
            return;
        }

        _needs.AquireNeed();

        if (_needs.IsEnough)
        {
            Complete(this);
        }
    }
}
