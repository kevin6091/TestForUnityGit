using UnityEngine;

public class MC_Pop : MissionCondition
{
    [SerializeField] Stacker _stacker = null;
    [SerializeField] int _numPop = 0;
    [SerializeField] Define.ItemType _type = Define.ItemType.END;

    private Needs _needs = null;

    private void Awake()
    {
        _needs = new Needs(_type, _numPop);
    }

    private void Start()
    {
        _stacker.popEvent += OnPopped;
    }

    private void OnPopped()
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
