using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;

class GarbageCanController : ProbController
{
    private Coroutine _coroutineHandle = null;
    [SerializeField]
    private Transform _targetTransform = null;

    public Animator Anim { get; private set; } = null;

    [field: SerializeField] Work NextWork_Trash { get; set; } = null;

    public override void Init()
    {
        base.Init();

        Anim = transform.GetComponentInChildren<Animator>();

        if(_targetTransform == null)
        {
            Debug.Log("TargetTransform is Null!");
        }

        // Work Init
        NextWork_Trash.Context = this;
        Managers.Work.ActionAddNextWork.Invoke(Define.WorkType.TrashCan, NextWork_Trash);
    }

    protected override void Update()
    {
    }

    public void OnTriggerEnter(Collider other) 
        // 현 코드는 플레이어에 대해서만 동작
        // Employee에 대해서도 동작하도록 수정할 필요 또는 Employee가 동작하도록 코드 추가할 필요 있음
    {
        if (other.gameObject.tag == "Player")
        {
            Stacker stacker = ((GameScene)Managers.Scene.CurrentScene).GamePlayer.Stacker;
            if (stacker == null)
                return;

            _coroutineHandle = StartCoroutine(Co_DeleteItem(stacker));

            Anim.CrossFade("OPEN", 0.2f);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if(_coroutineHandle != null)
            {
                StopCoroutine(_coroutineHandle);
                _coroutineHandle = null;
            }

            Anim.CrossFade("CLOSE", 0.2f);
        }
    }

    public IEnumerator Co_DeleteItem(Stacker stacker)
    {
        const float coolTime = 0.1f;
        const float lerpTime = 0.2f;

        while(!stacker.IsEmpty)
        {
            GameObject gameObject = stacker.Pop();

            if(gameObject != null)
            {
                StartCoroutine(Co_MoveToPoint(gameObject, _targetTransform, lerpTime));
                Managers.Item.DestoyItem(gameObject, lerpTime);
            }
            
            yield return new WaitForSeconds(coolTime);
        }

        yield break;
    }

    public IEnumerator Co_MoveToPoint(GameObject gameObject, Transform targetTransform, float lerpTime) 
        // 이후 범용 함수가 있다면 그것으로 교체
    {
        float accTime = 0f;
        float maxTime = lerpTime;

        Vector3 startPos = gameObject.transform.position;
        Vector3 additionalForce = new Vector3(0f, 2f, 0);

        while (gameObject != null)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime / maxTime, 1f);

            Vector3 curAdditonalForce = additionalForce * Mathf.Sin(ratio * Mathf.Deg2Rad * 180f);
            Vector3 targetPos = targetTransform.position + curAdditonalForce;
            gameObject.transform.position = Vector3.Lerp(startPos, targetPos, ratio);

            if (ratio >= 1f - Mathf.Epsilon)
            {
                yield break;
            }

            yield return null;
        }
    }
}

