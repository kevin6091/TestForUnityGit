using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public abstract class Work : MonoBehaviour
{
    [field: SerializeField] public float WorkRange { get; protected set; }
    public Stacker Stacker { get; set; }
    public Func<bool> ConditionCheck { get; set; } = null;
    protected List<Work> NextWorks = new List<Work>();

    protected void AddWork()
    {
        Managers.Work.AddWork(this);
    }

    protected virtual void OnAddNextWork(Define.WorkType workType, Work nextWork)
    {
    }

    #region Section Coroutine
    public virtual IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        // Todo : 각자 Work에서 해야할 Routine을 자식 클래스가 override해야함.
        yield break;
    }

    public IEnumerator Co_PrepareWorkRoutine(EmployeeController employee)
    {
        if(ConditionCheck() == false)
        {
            StartCoroutine(employee.Co_WorkEscapeRoutine()); // Employee가 일을 뺏겼기 때문에 탈출루틴을 수행한다
            AddWork(); // 현재 Employee가 일을 못하는 상황이니 다시 Work큐에 추가한다.
            yield break;
        }

        void OnEmployeeTargetReached() // Employee가 Work에 도착했다는 콜백함수
        {
            StartCoroutine(Co_WorkRoutine(employee.Co_WorkDoenRoutine(), employee));
            employee.Events[EmployeeController.EventType.TargetReached] -= OnEmployeeTargetReached;
            CoroutineHelper.MyStopCoroutine(this, Co_PrepareWorkRoutine(null));
            return;
        }

        employee.Target.TargetObj = gameObject;
        employee.State = Define.State.Move;
        employee.Target.Range = WorkRange = 0.5f;
        employee.Events[EmployeeController.EventType.TargetReached] += OnEmployeeTargetReached;

        while (true)
        {
            if (ConditionCheck() == false)
            {
                StartCoroutine(employee.Co_WorkEscapeRoutine()); // Employee가 일을 뺏겼기 때문에 탈출루틴을 수행한다
                AddWork(); // 현재 Employee가 일을 못하는 상황이니 다시 Work큐에 추가한다.
                employee.Events[EmployeeController.EventType.TargetReached] -= OnEmployeeTargetReached; // 콜백함수를 해제한다.
                yield break;
            }

            yield return null;
        }
    }
    #endregion
}
