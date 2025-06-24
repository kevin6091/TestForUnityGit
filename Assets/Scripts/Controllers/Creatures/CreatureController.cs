using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.HID;

//  3D 오브젝트
//  리깅할 오브젝트 => 캐릭터

public abstract class CreatureController : MonoBehaviour
{
    public enum EventType
    {
        TargetReached,
        Leave,
        UsePhoneFinished,
        NeedsEnough,
        END,
    }
    public Dictionary<EventType, Action<CreatureController>> Events = new Dictionary<EventType, Action<CreatureController>>();

    NavMeshAgent _nma = null;
    Animator _anim = null;
    public NavMeshAgent Agent { get { return _nma; } private set { _nma = value; } }
    public Animator Anim { get { return _anim; } private set { _anim = value; } }

    [SerializeField]
    public TargetHolder Target { get; private set; }
    public Stat Stat { get; protected set; }

    protected StateMachine _stateMachine = null;
    public StateMachine StateMachine { get { return _stateMachine; } private set { _stateMachine = value; } }

    public Define.State State
    {
        get { return _stateMachine.CurStateType(); }
        set { _stateMachine.ChangeState(value); }
    }
    protected virtual void Awake()
    {
        for (int i = 0; i < (int)EventType.END; ++i)
        {
            Events.Add((EventType)i, null);
        }

        StateMachine = new StateMachine();
        Anim = GetComponent<Animator>();
        Agent = gameObject.GetOrAddComponent<NavMeshAgent>();
        Target = gameObject.GetOrAddComponent<TargetHolder>();
        Stat = gameObject.GetOrAddComponent<Stat>();
    }

    private void Start()
    {
        Init();
        LateInit();
    }

    protected virtual void Update()
    {
        StateMachine.Execute();
    }

    public virtual void Init()
    {
        Managers.Event.Unsubscribe(Define.Events.NavMeshChanged, OnNavMeshChanged);
        Managers.Event.Subscribe(Define.Events.NavMeshChanged, OnNavMeshChanged);

        Agent.acceleration = 100f;
        Agent.radius = 0.01f;
    }

    public virtual void LateInit()
    {
        Stat.SyncNavMeshAgent(Agent);
    }

    public void PlayAnim(string name)
    {
        _anim.Play(name);
    }

    public void CrossFadeInFixedTimeAnim(string name, float time)
    {
        //  _anim.CrossFade(name, time);
        _anim.CrossFadeInFixedTime(name, time);
    }

    public void MoveToTarget()
    {
        if (false == Target.DirectionXZ(out Vector3 dir))
        {
            return;
        }

        float dist = Mathf.Min(Stat.MoveSpeed * Time.deltaTime, dir.magnitude);
        dir = dir.normalized;
        transform.position += dir * dist;
    }

    public IEnumerator Co_MoveToTarget()
    {
        float dist = Mathf.Infinity;

        while (true)
        {
            if (Target.DirectionXZ(out Vector3 dir) == false ||
                IsReachedTarget())
            {
                yield break;
            }

            dist = Mathf.Min(Stat.MoveSpeed * Time.deltaTime, dir.magnitude);
            dir = dir.normalized;

            transform.position += dir * dist;

            yield return null;
        }
    }

    //  TODO: UnreadyMthod Make it (IEnumerator Co_MovePath(NavMeshPath path))
    //public IEnumerator Co_MovePath(NavMeshPath path)
    //{
    //    int cornerIdx = 0;
    //    while (true)
    //    {
    //        if(cornerIdx >= path.corners.Length)
    //        {
    //            CoroutineHelper.RemoveCoroutineDict(this, Co_MoveToTarget());
    //            yield break;
    //        }

    //        float curMoveDist = Mathf.

    //        dist = Mathf.Min(Stat.MoveSpeed * Time.deltaTime, dir.magnitude);
    //        dir = dir.normalized;

    //        transform.position += dir * dist;

    //        yield return null;
    //    }
    //}

    private void OnNavMeshChanged()
    {
        if (State == Define.State.Move)
        {
            SetDestinationToTarget();
        }
    }

    public bool SetDestinationToTarget()
    {
        if (Agent == null ||
            Target.Position(out Vector3 targetPos) == false)
        {
            return false;
        }

        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, Mathf.Max(Target.Range, 3f), NavMesh.AllAreas) == false)
        {
            return false;
        }

        if (Agent.SetDestination(hit.position) == false)
        {
            return false;
        }

        Target.OffsetAddNonTrigger += (hit.position - targetPos);
        return true;
    }

    public void ResetPath()
    {
        if (Agent == null)
        {
            return;
        }

        Agent.isStopped = true;
        Agent.ResetPath();
    }

    public IEnumerator Co_RotateToTarget_XZ(GameObject targetObject, float lerpTime)
    {
        Quaternion startRotation = transform.rotation;

        float accTime = 0f;
        float timeInv = 1f / lerpTime;

        while(true)
        {
            accTime += Time.deltaTime;

            float ratio = Mathf.Clamp(accTime * timeInv, 0f, 1f);

            Vector3 dir = (targetObject.transform.position - transform.position);
            dir.y = 0f;
            dir.Normalize();

            Quaternion targetRotation = Quaternion.LookRotation(dir);

            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, ratio);

            if(ratio >= 1f - Mathf.Epsilon)
            {
                yield break;
            }

            yield return null;
        }
    }

    public IEnumerator Co_LerpToObject_Wrap(GameObject gameObject, float time)
    {
        Vector3 startPosition = transform.position;

        float accTime = 0f;
        float inverseTime = 1f / time;

        Agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;

        while (true)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime * inverseTime, 1f);

            Vector3 targetPosition = gameObject.transform.position;
            Vector3 curPos = Vector3.Lerp(startPosition, targetPosition, ratio);
            Agent.Warp(curPos);

            if (ratio >= 1f)
            {
                yield break;
            }

            yield return null;
        }
    }

    public IEnumerator Co_SlerpRotationToObject(GameObject gameObject, float time)
    {
        Quaternion startRotation = transform.rotation;

        float accTime = 0f;
        float inverseTime = 1f / time;

        while (true)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime * inverseTime, 1f);

            Quaternion targetRotation = gameObject.transform.rotation;
            Quaternion curRotation = Quaternion.Slerp(startRotation, targetRotation, ratio);
            transform.rotation = curRotation;

            if (ratio >= 1f)
            {
                yield break;
            }

            yield return null;
        }
    }

    public bool IsReachedTarget()
    {
        if (Target.DirectionXZ(out Vector3 dir))
        {
            return dir.magnitude < Target.Range + Mathf.Epsilon;
        }

        return true;
    }

    public bool IsSameTargetObject(GameObject target)
    {
        return Target.TargetObj == target;
    }

    public void CrossFadeInFixedTimeSeparateAnim(string upperBodyAnim, string lowerBodyAnim, float lerpTime)
    {
        int upperBodyLayer = Anim.GetLayerIndex("UpperBody Layer");
        int lowerBodyLayer = Anim.GetLayerIndex("LowerBody Layer");
        int baseLayer = Anim.GetLayerIndex("Base Layer");

        if (upperBodyLayer == -1 ||
            lowerBodyLayer == -1 ||
            baseLayer == -1)
        {
            Debug.Log("Separate Layer name Undefined");
            return;
        }

        StartCoroutine(Co_SeparateFade(lerpTime, 0f, 1f));
        Anim.CrossFadeInFixedTime(upperBodyAnim, lerpTime, upperBodyLayer);
        Anim.CrossFadeInFixedTime(lowerBodyAnim, lerpTime, lowerBodyLayer);
    }

    public void EndSeparateAnim(float lerpTime)
    {
        int upperBodyLayer = Anim.GetLayerIndex("UpperBody Layer");
        int lowerBodyLayer = Anim.GetLayerIndex("LowerBody Layer");
        int baseLayer = Anim.GetLayerIndex("Base Layer");

        if (upperBodyLayer == -1 ||
            lowerBodyLayer == -1 ||
            baseLayer == -1)
        {
            Debug.Log("Separate Layer name Undefined");
            return;
        }

        StartCoroutine(Co_SeparateFade(lerpTime, 1f, 0f));
    }

    private IEnumerator Co_SeparateFade(float lerpTime, float baseLayerWeight, float separateLayerWeight)
    {
        int upperBodyLayer = Anim.GetLayerIndex("UpperBody Layer");
        int lowerBodyLayer = Anim.GetLayerIndex("LowerBody Layer");
        int baseLayer = Anim.GetLayerIndex("Base Layer");

        if (upperBodyLayer == -1 ||
            lowerBodyLayer == -1 ||
            baseLayer == -1)
        {
            Debug.Log("Separate Layer name Undefined");
            yield break;
        }

        float accTime = 0f;
        float baseStartWeight = Anim.GetLayerWeight(baseLayer);
        float separateStartWeight = Anim.GetLayerWeight(upperBodyLayer);

        while (true)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime / lerpTime, 1f);

            float separteWeight = Mathf.Lerp(separateStartWeight, separateLayerWeight, ratio);
            float baseWeight = Mathf.Lerp(baseLayer, baseLayerWeight, ratio);

            Anim.SetLayerWeight(upperBodyLayer, separteWeight);
            Anim.SetLayerWeight(lowerBodyLayer, separteWeight);
            Anim.SetLayerWeight(baseLayer, baseWeight);

            if (separteWeight <= Mathf.Epsilon)
            {
                Anim.SetFloat("SeparateWeight", 0f);
            }
            else
            {
                Anim.SetFloat("SeparateWeight", 1f);
            }

            if (1f <= ratio)
            {
                yield break;
            }

            yield return null;
        }
    }
}
