using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class CustomerController : CreatureController
{
    IKController _IKController = null;
    public Stacker Stacker { get; private set; } = null;

    private Needs _needs = null;
    public Needs Needs
    {
        get { return _needs; }
        set
        {
            _needs = value;
            if (_UI_Needs != null)
            {
                _UI_Needs.SetUpNeeds(Needs);
            }
        }
    }

    private UI_Needs _UI_Needs = null;
    public UI_Needs UI_Needs
    {
        get { return _UI_Needs; }
        set
        {
            _UI_Needs = value;
            if (_UI_Needs != null)
            {
                _UI_Needs.SetUpNeeds(Needs);
            }
        }
    }

    [SerializeField]
    AudioClip _biteSound = null;
    [SerializeField]
    ParticleSystem _biteEffect = null;
    [SerializeField]
    GameObject _biteEffectPivot = null;

    private InteractCollider _interactCollider = null;
    public InteractCollider InteractCollider { get { return _interactCollider; } private set { _interactCollider = value; } }

    protected override void Awake()
    {
        base.Awake();

        _IKController = gameObject.GetOrAddComponent<IKController>();
        Stacker = GetComponentInChildren<Stacker>();

        Needs = new Needs(Define.ItemType.Apple, UnityEngine.Random.Range(3, 5));

        StateMachine.RegisterState<StateIdleCustomer>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMoveCustomer>(Define.State.Move, this);
        StateMachine.RegisterState<StateEatCustomer>(Define.State.Eat, this);
        StateMachine.RegisterState<StateUsePhoneCustomer>(Define.State.UsePhone, this);
        StateMachine.RegisterState<StateAngryCustomer>(Define.State.Angry, this);
    }

    public override void Init()
    {
        base.Init();

        Stacker.pushEvent -= OnStackerPush;
        Stacker.pushEvent += OnStackerPush;

        State = Define.State.Idle;

        UI_Needs = Managers.UI.MakeWorldSpaceUI<UI_Needs>(transform);

        Stat.MaxStackSize = 10;
        Stat.MoveSpeed = 3f;
        Stat.RotateSpeed = 1000f;

        InteractCollider = transform.GetComponentInChildren<InteractCollider>();
        _IKController.LinkStackerSocket(Stacker);
    }

    public override void LateInit()
    {
        base.LateInit();

        Stacker.MaxSize = Stat.MaxStackSize;
    }

    private void OnBite()
    {
        if (_biteSound)
        {
            Managers.Sound.SetVolume(Define.Sound.Effect, 0.2f);
            Managers.Sound.Play(_biteSound);
        }

        if (_biteEffect &&
            _biteEffectPivot)
        {
            _biteEffect.transform.position = _biteEffectPivot.transform.position;
            _biteEffect.Play();
        }
    }

    private void OnStackerPush()
    {
        Needs.AquireNeed();

        if (Needs.IsEnough)
        {
            SetActiveUINeeds(false);
        }
    }

    public void LeanStacker(Quaternion targetRotation, float time, float waitTime = 0f)
    {
        Stacker.Lean(targetRotation, time, waitTime);
    }

    public void UpdateArm()
    {
        if (Stacker.IsEmpty)
        {
            float curWeight = _IKController.Weight;
            curWeight = Mathf.Max(curWeight - Time.deltaTime * 5f, 0f);
            _IKController.Weight = curWeight;
        }

        else
        {
            float curWeight = _IKController.Weight;
            curWeight = Mathf.Min(curWeight + Time.deltaTime * 5f, 1f);
            _IKController.Weight = curWeight;
        }
    }

    public void SetActiveUINeeds(bool isActive)
    {
        UI_Needs.gameObject.SetActive(isActive);
    }

    public IEnumerator Co_FindEmptyTable()
    {
        GameObject dialogueBoxObject = Managers.Resource.Instantiate("UI/WorldSpace/UI_DialogueBox", transform);
        dialogueBoxObject.transform.localPosition = Vector3.zero;

        while (true)
        {
            List<Define.ProbType> types = new List<Define.ProbType> { Define.ProbType.Table_2, Define.ProbType.Table_3 };
            ProbController nearestProb = Managers.Prob.GetNearestProb(types, transform.position, TableController.HasEmptySeat);
            if (nearestProb != null)
            {
                TableController table = nearestProb as TableController;
                ObjectHolder emptySeat = table.GetEmptySeat();
                if (emptySeat != null)
                {
                    Managers.Resource.Destroy(dialogueBoxObject, 0f);

                    Target.TargetObj = table.gameObject;
                    Target.Range = 1f;

                    yield break;
                }
            }

            yield return new WaitForSeconds(1f);
        }
    }

    public IEnumerator Co_WaitNeedsEnough()
    {
        SetActiveUINeeds(true);

        while (true)
        {
            if (Needs.IsEnough)
            {
                break;
            }

            yield return null;
        }

        StartCoroutine(Co_EatSequence());
    }

    public IEnumerator Co_EatSequence()
    {
        TableController table = Target.TargetObj.GetComponent<TableController>();
        ObjectHolder emptySeat = table.GetEmptySeat();
        State = Define.State.Move;

        emptySeat.HoldObject = gameObject;

        while (true)
        {
            if (State != Define.State.Move)
            {
                break;
            }

            yield return null;
        }

        Target.Range = 0.5f;
        Target.TargetObj = emptySeat.gameObject;
        Stacker.TransferOtherStacker(table.Stacker, 0f);

        State = Define.State.Eat;
        float lastTime = Time.time;

        while (true)
        {
            if (lastTime + 3f <= Time.time)
            {
                lastTime += 3f;
                GameObject eatObject = table.Stacker.Pop();
                if (eatObject != null)
                {
                    Managers.Item.Destoy(eatObject);
                    table.AddMoney(30);
                }

                if (table.Stacker.IsEmpty)
                {
                    ProbController nearestStand = Managers.Prob.GetNearestProb(Define.ProbType.Stand, transform.position);
                    (nearestStand as StandController).WaitingLine.Enqueue(this);
                    Needs = new Needs(Define.ItemType.Apple, UnityEngine.Random.Range(3, 5));

                    emptySeat.HoldObject = null;

                    yield break;
                }
            }

            yield return new WaitForSeconds(0.5f);
        }
    }
}
