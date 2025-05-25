using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[Serializable]
public abstract class BasePlayData
{
    public abstract bool Save();
    public abstract bool Load();
}
