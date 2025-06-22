using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StackerMax : MonoBehaviour
{
    Stacker _stacker = null;
    GameObject textUIObject = null;
    Vector3 _offset = new Vector3(0f, 2.5f, 0f);
	void Start()
    {
        _stacker = transform.GetComponentInChildren<Stacker>();

        _stacker.fullEvent -= OnFullStacker;
        _stacker.fullEvent += OnFullStacker;
    }

    void OnFullStacker()
    {
        textUIObject = Managers.Resource.Instantiate("UI/WorldSpace/UI_WorldText", transform);
        UI_WorldText text = textUIObject.GetComponent<UI_WorldText>();
        text.Text = "MAX";
        text.FontSize = 0.5f;
        text.Offset = _offset;
        textUIObject.name = "MaxTextUI";

        _stacker.popEvent -= OnStackerReleaseFull;
        _stacker.popEvent += OnStackerReleaseFull;
    }

    void OnStackerReleaseFull()
    {
        Managers.Resource.Destroy(textUIObject, 0f);

        _stacker.popEvent -= OnStackerReleaseFull;
    }

}
