using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class Stand_DT_PackageControllder : ProbController
{
    public Stacker Stacker { get; private set; } = null;
    public Stacker Stacker_Package { get; private set; } = null;
    public GameObject PackageMaker { get; private set; } = null;
    public ObjectHolder Holder { get; private set; } = null;

    Queue<PackageController> Baskets { get; set; } = new Queue<PackageController>();

    bool IsMaking { get; set; }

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

        InstantiateBasket();

        #region Section Work Init
        #endregion
    }

    protected override void Update()
    {
        base.Update();

        if(/*true == Holder.IsEmpty ||*/ true == Stacker.IsEmpty)
        {
            return;
        }

        if(true == IsMaking)
        {
            return;
        }

        IsMaking = true;
        StartCoroutine(Co_PackageRoutine());
    }

    bool WorkConditionCheck()
    {
        bool value = Holder.IsEmpty &&
            !Stacker.IsEmpty;
        return value;
    }

    void InstantiateBasket()
    {
        PackageController packageController = Managers.Item.Create(Define.ItemType.Package).gameObject.GetComponent<PackageController>();

        packageController.gameObject.SetActive(false);
        packageController.transform.SetParent(PackageMaker.transform);

        packageController.transform.localPosition = Vector3.zero;
        packageController.transform.localRotation = Quaternion.identity;

        Baskets.Enqueue(packageController);
    }

    IEnumerator Co_PackageRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        // basket 생성
        if (Baskets.Count == 0)
        {
            InstantiateBasket();
            yield return null;
        }
        PackageController basket = Baskets.Dequeue();
        basket.gameObject.SetActive(true);

        yield return null;

        List<GameObject> popObjects = new List<GameObject>();

        foreach (GameObject target in basket.Targets)
        {
            // 피자 옮기기
            while(Stacker.IsEmpty == true)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            GameObject popObject = Stacker.Pop();
            StartCoroutine(Util.Co_MoveParabolic(popObject, target.transform, 0.2f));
            popObjects.Add(popObject);

            yield return new WaitForSeconds(0.6f);
        }

        basket.StartAnimation();
        yield return new WaitForSeconds(0.6f);

        foreach (GameObject popObject in popObjects)
        {
            popObject.transform.SetParent(basket.transform);
        }

        // basket 옮기기
        Stacker_Package.Push(basket.gameObject);
        
        IsMaking = false;
    }
}
