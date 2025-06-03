using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmployeeController : CreatureController
{
    IKController _IKController = null;

    public Stacker Stacker { get; private set; } = null;

    public override void Init()
    {
        base.Init(); 

        _IKController = gameObject.GetOrAddComponent<IKController>();
        Stacker = GetComponentInChildren<Stacker>();
        gameObject.GetOrAddComponent<StackerMax>();

        StateMachine.RegisterState<StateIdleEmployee>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMoveEmployee>(Define.State.Move, this);
        StateMachine.RegisterState<StateInteractEmployee>(Define.State.Interact, this);

        State = Define.State.Idle;
        Agent.radius = 0.1f;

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
    }

    public void LeanStacker(Quaternion targetRotation, float time, float waitTime = 0f)
    {
        Stacker.Lean(targetRotation, time, waitTime);
    }

    public void UpdateArm()
    {
        if (0 == Stacker.Count)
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
