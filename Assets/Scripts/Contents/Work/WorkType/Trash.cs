using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : Work
{
    void Start()
    {
        Managers.Work.AddWork(this);
        Managers.Work.ActionAddNextWork -= OnAddNextWork;
        Managers.Work.ActionAddNextWork += OnAddNextWork;
    }
}
