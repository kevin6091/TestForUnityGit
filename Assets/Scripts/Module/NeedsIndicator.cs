using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeedsIndicator : MonoBehaviour
{
    public Define.ItemType NeedsType { get; set; } = Define.ItemType.END;
    private Stacker _stacker = null;
    private UI_NeedsIndicator _needsIndicator = null;

    private void Start()
    {
        _stacker = GetComponentInChildren<Stacker>();

        GameObject needsIndicatorObject = Managers.Resource.Instantiate("UI/WorldSpace/UI_NeedsIndicator", _stacker.transform);
        _needsIndicator = needsIndicatorObject.GetComponent<UI_NeedsIndicator>();

        _stacker.emptyEvent -= OnEmptyStacker;
        _stacker.emptyEvent += OnEmptyStacker;

        if(_stacker.IsEmpty)
        {
            _stacker.pushEvent -= OnPushStackerWhenEmpty;
            _stacker.pushEvent += OnPushStackerWhenEmpty;
        }
    }

    private void OnEmptyStacker()
    {
        _needsIndicator.gameObject.SetActive(true);

        _stacker.pushEvent -= OnPushStackerWhenEmpty;
        _stacker.pushEvent += OnPushStackerWhenEmpty;
    }

    private void OnPushStackerWhenEmpty()
    {
        _needsIndicator.gameObject.SetActive(false);

        _stacker.pushEvent -= OnPushStackerWhenEmpty;
    }
}
