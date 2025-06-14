using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class EmployeeController : CreatureController
{
    IKController _IKController = null;

    public Stacker Stacker { get; private set; } = null;

    public Emote Emote { get; private set; } = null;

    protected override void Awake()
    {
        base.Awake();

        _IKController = gameObject.GetOrAddComponent<IKController>();
        Emote = gameObject.GetOrAddComponent<Emote>();
        Stacker = GetComponentInChildren<Stacker>();
        gameObject.GetOrAddComponent<StackerMax>();

        StateMachine.RegisterState<StateIdleEmployee>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMoveEmployee>(Define.State.Move, this);
        StateMachine.RegisterState<StateInteractEmployee>(Define.State.Interact, this);
        StateMachine.RegisterState<StateEmoteEmployee>(Define.State.Emote, this);
    }

    public override void Init()
    {
        base.Init();

        State = Define.State.Idle;

        //  Sync Hand Socket Stacker
        for (int i = 0; i < transform.childCount; ++i)
        {
            if (transform.GetChild(i).name == "Stacker")
            {
                _IKController.LeftHandTarget = transform.GetChild(i).gameObject.GetComponent<Stacker>().LeftHandSocket;
                _IKController.RightHandTarget = transform.GetChild(i).gameObject.GetComponent<Stacker>().RightHandSocket;
                break;
            }
        }

        int SpeedLevel = Managers.PlayData.UpgradeData.EmployeeSpeedLevel;
        int StackingLevel = Managers.PlayData.UpgradeData.EmployeeStackingLevel;

        Stat.MoveSpeed = Managers.Data.StatDict[SpeedLevel].moveSpeed;
        Stat.MaxStackSize = Managers.Data.StatDict[StackingLevel].maxStackSize;

        Stacker.MaxSize = Stat.MaxStackSize;
        Agent.speed = Stat.MoveSpeed;

        Managers.Upgrade.OnUpgradeHandler -= OnUpgrade;
        Managers.Upgrade.OnUpgradeHandler += OnUpgrade;
    }

    public void OnUpgrade(Define.UpgradeType type, int level)
    {
        switch (type)
        {
            case Define.UpgradeType.EmployeeStackingUpgrade:
                Stat.MaxStackSize = Managers.Data.StatDict[level].maxStackSize;
                Stacker.MaxSize = Stat.MaxStackSize;
                break;

            case Define.UpgradeType.EmployeeSpeedUpgrade:
                Stat.MoveSpeed = Managers.Data.StatDict[level].moveSpeed;
                Agent.speed = Stat.MoveSpeed;
                break;
        }
    }

    public void LeanStacker(Quaternion targetRotation, float time, float waitTime = 0f)
    {
        Stacker.Lean(targetRotation, time, waitTime);
    }

    public void UpdateArm()
    {
        if (0 == Stacker.Count)
        {
            UpdateArmToZero();
        }
        else
        {
            float curWeight = _IKController.Weight;
            curWeight = Mathf.Min(curWeight + Time.deltaTime * 5f, 1f);
            _IKController.Weight = curWeight;
        }
    }

    public void UpdateArmToZero()
    {
        float curWeight = _IKController.Weight;
        curWeight = Mathf.Max(curWeight - Time.deltaTime * 5f, 0f);
        _IKController.Weight = curWeight;
    }

    public void OnFootSound()
    {
        Managers.Sound.Play("SFX_Footstep");
    }

    public IEnumerator Co_WorkEscapeRoutine()
    {
        // Todo :  알바가 현재 Work의 소유권을 뺏겼다.. (플레이어가 먼저 소유 등등)
        // State를 잠자는걸로 바꾸는 등 탈출 구문을 추가해야함.
        yield return null;

        State = Define.State.Idle;
        Managers.Employee.AddEmployee(this);

        yield break;
    }

    public IEnumerator Co_WorkDoenRoutine()
    {
        // 알바가 일을 끝냈다.
        State = Define.State.Idle;
        Managers.Employee.AddEmployee(this);
        yield break;
    }
}
