using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stand_DT_PackageControllder : ProbController
{
    public Stacker Stacker { get; private set; } = null;
    public Stacker Stacker_Package { get; private set; } = null;
    public GameObject PackageMaker { get; private set; } = null;
    public ObjectHolder Holder { get; private set; } = null;

    #region Section Work Property
    #endregion

    public override void Init()
    {
        base.Init();

        Holder = GetComponentInChildren<ObjectHolder>();
        Stacker = transform.Find("Stacker").GetComponent<Stacker>();
        Stacker_Package = transform.Find("Stacker_Package").GetComponent<Stacker>();
        PackageMaker = transform.Find("PackageMaker").gameObject;

        ProbType = Define.ProbType.Stand;

        Stacker.pushEvent -= OnStackerPush;
        Stacker.pushEvent += OnStackerPush;

        #region Section Work Init
        #endregion
    }

    bool WorkConditionCheck()
    {
        bool value = Holder.IsEmpty &&
            !Stacker.IsEmpty;
        return value;
    }

    void OnStackerPush()
    {
        
    }
}
