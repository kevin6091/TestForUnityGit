using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TreeEditor.TreeEditorHelper;

public class Needs
{
    public Needs(Define.ItemType type, int numNeeds)
    {
        NeedType = type;
        NumNeeds = numNeeds;
    }

    public Define.ItemType NeedType { get; private set; }
    public int NumNeeds { get; private set; } = 0;
    public bool IsEnough { get { return NumNeeds == 0; } }

    public Action enoughEvent;

    public void AquireNeed()
    {
        NumNeeds = Mathf.Max(NumNeeds - 1, 0);

        if(IsEnough)
        {
            enoughEvent?.Invoke();
        }
    }
}
