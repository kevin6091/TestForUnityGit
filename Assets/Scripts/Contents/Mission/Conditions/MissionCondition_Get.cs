using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionCondition_Get : MissionCondition
{
    [SerializeField] PlayerController _player = null;
    [SerializeField] int _numGet = 0;
    [SerializeField] Define.ItemType _type = Define.ItemType.END;

    private Needs _needs = null;

    private void Awake()
    {
        _needs = new Needs(_type, _numGet);
    }

    private void Start()
    {
        if(_player != null)
        {
            _player = (Managers.Scene.CurrentScene as GameScene).GamePlayer;
        }

        _player.Stacker.pushEvent += OnPushedPlayerStacker;
    }

    private void OnPushedPlayerStacker()
    {
        if(_player.Stacker.ItemType != _needs.NeedType)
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
