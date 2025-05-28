using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class StateIdleGenerator : StateGenerator
{
    private Coroutine _generateCoroutine = null;
    private Coroutine _animCoroutine = null;
    private GameObject _animedItemObject = null;
    public StateIdleGenerator(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    {}
    public override void Enter()
    {
        base.Enter();

        _animedItemObject = null;

        _generateCoroutine = Context.StartCoroutine(Co_GenerateFood());
    }

    public override void Execute()
    {
        base.Execute();
    }

    public override void Exit()
    {
        base.Exit();

        if(_generateCoroutine != null)
        {
            Context.StopCoroutine(_generateCoroutine);
            _generateCoroutine = null;
        }

        if(_animCoroutine != null)
        {
            Context.StopCoroutine(_animCoroutine);
            _animCoroutine = null;
        }

        if (_animedItemObject != null)
        {
            Managers.Item.DestoyItem(_animedItemObject);
            _animedItemObject = null;
        }
    }

    private IEnumerator Co_GenerateFood()
    {
        while(true)
        {
            _animedItemObject = Managers.Item.CreateItem(Define.ItemType.Pizza).gameObject;
            _animedItemObject.transform.parent = Context.transform;
            _animedItemObject.transform.localPosition = Vector3.up * 1f; ;

            _animCoroutine = Context.StartCoroutine(Co_AnimateItem(_animedItemObject));

            yield return new WaitForSeconds(Context.GenerateSpeed);

            Context.StopCoroutine(_animCoroutine);

            Context.Stacker.Push(_animedItemObject);
            _animedItemObject = null;

            if (Context.Stacker.Count >= Context.Stacker.MaxSize)
            {
                Context.State = Define.State.Wait;
            }
        }
    }

    private IEnumerator Co_AnimateItem(GameObject item)
    {
        Transform itemTransform = item.transform;
        float accTime = 0f;
        float totalTimeInv = 1f/ Context.GenerateSpeed;

        Vector3 startPosition = itemTransform.position;
        Quaternion startRotation = itemTransform.rotation;

        Vector3 rotateAxis = itemTransform.right;
        Vector3 jumpDir = Vector3.up;

        while(true)
        {
            accTime += Time.deltaTime;

            if(accTime >= Context.GenerateSpeed)
            {
                accTime = Context.GenerateSpeed;
            }

            float ratio = accTime * totalTimeInv;

            float sinValue = Mathf.Abs(Mathf.Sin(Mathf.Deg2Rad * 360f * ratio));

            Vector3 curPos = startPosition + jumpDir * sinValue;

            float sinValu2 = Mathf.Sin(Mathf.Deg2Rad * 180f * ratio);
            Quaternion curRotation = Quaternion.AngleAxis(360f * sinValu2, rotateAxis) * startRotation;

            itemTransform.position = curPos;
            itemTransform.rotation = curRotation;

            yield return null;
        }
    }
}
