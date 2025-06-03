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
    }
}
