using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

class GarbageCanController : ProbController
{   
    [SerializeField]
    private Transform _targetTransform = null;

    private InteractCollider _interactCollider = null;

    private int _interactCnt = 0;
    private int interactCnt
    {
        get { return _interactCnt; }
        set
        {
            if (value <= 0)
            {
                if (value < 0)
                {
                    value = 0;
                }
                else
                {
                    Anim.CrossFadeInFixedTime("CLOSE", 0.2f);
                }
            }

            if (value == 1 && _interactCnt == 0)
            {
                Anim.CrossFadeInFixedTime("OPEN", 0.2f);
            }

            _interactCnt = value;
        }
    }

    private Dictionary<Stacker, Coroutine> _interactStackerCoroutines = new Dictionary<Stacker, Coroutine>();

    public Animator Anim { get; private set; } = null;

    #region Scetion Work Property 
    [field: SerializeField] Work NextWork_Trash { get; set; } = null;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        ProbType = Define.ProbType.GarbageCan;
    }

    public override void Init()
    {
        base.Init();

        Anim = transform.GetComponentInChildren<Animator>();
        _interactCollider = GetComponentInChildren<InteractCollider>();

        _interactCollider.TriggerEnterEvents -= OnTriggerEnter;
        _interactCollider.TriggerEnterEvents += OnTriggerEnter;

        _interactCollider.TriggerExitEvents -= OnTriggerExit;
        _interactCollider.TriggerExitEvents += OnTriggerExit;


        if (_targetTransform == null)
        {
            Debug.Log("TargetTransform is Null!");
        }

        #region Scetion Work Init
        NextWork_Trash.Context = this;
        Managers.Work.ActionAddNextWork.Invoke(Define.WorkType.TrashCan, NextWork_Trash);
        #endregion
    }

    public void OnTriggerEnter(Collider other)
    // 현 코드는 플레이어에 대해서만 동작
    // Employee에 대해서도 동작하도록 수정할 필요 또는 Employee가 동작하도록 코드 추가할 필요 있음
    {
        if (other.gameObject.tag == "Player")
        {
            Stacker stacker = ((GameScene)Managers.Scene.CurrentScene).GamePlayer?.Stacker;
            if (stacker == null)
            {
                return;
            }

            InteractEnter(stacker);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Stacker stacker = ((GameScene)Managers.Scene.CurrentScene).GamePlayer?.Stacker;
            if (stacker == null)
            {
                return;
            }

            InteractExit(stacker);
        }
    }

    public void InteractEnter(Stacker stacker)
    {
        ++interactCnt;

        Coroutine handle = StartCoroutine(Co_DeleteItem(stacker));
        _interactStackerCoroutines.Add(stacker, handle);
    }

    public void InteractExit(Stacker stacker)
    {
        --interactCnt;

        if (_interactStackerCoroutines.TryGetValue(stacker, out Coroutine handle) == true)
        {
            if (handle != null)
            {
                StopCoroutine(handle);
            }

            _interactStackerCoroutines.Remove(stacker);
        }
    }

    private IEnumerator Co_DeleteItem(Stacker stacker)
    {
        const float betTime = 0.05f;
        const float lerpTime = 0.2f;

        float accTime = 0f;

        while (!stacker.IsEmpty)
        {
            accTime += Time.deltaTime;

            if(accTime >= betTime)
            {
                accTime -= betTime;
                GameObject gameObject = stacker.Pop();

                if (gameObject != null)
                {
                    StartCoroutine(Util.Co_MoveParabolic(gameObject, _targetTransform, lerpTime));
                    Managers.Item.Destoy(gameObject, lerpTime);
                }
            }

            yield return null;
        }

        yield break;
    }
}

