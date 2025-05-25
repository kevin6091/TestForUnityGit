using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public abstract class Work : MonoBehaviour
{
    public float WorkRange { get; protected set; }
    public Coroutine MoveToWorkCoroutine { get; set; } = null;
    public Stacker Stacker { get; set; }
    public Func<bool> ConditionCheck { get; set; } = null;

    protected void AddWork()
    {
        Managers.Work.AddWork(this);
    }

    public virtual IEnumerator Co_WorkRoutine(IEnumerator employeeEscapeRoutine, EmployeeController employee)
    {
        // Todo : 각자 Work에서 해야할 Routine을 자식 클래스가 override해야함.
        yield break;
    }

    public IEnumerator Co_MoveToWorkRoutine(EmployeeController employee, IEnumerator employeeEscapeRoutine)
    {
        yield return null;

        employee.Target.TargetObj = gameObject;
        employee.State = Define.State.Move;
        employee.Target.Range = WorkRange = 0.25f;

        while (true)
        {
            if(ConditionCheck() == false)
            {
                StartCoroutine(employeeEscapeRoutine);
                StopCoroutine(MoveToWorkCoroutine);
                AddWork();
                yield break;
            }

            if ((transform.position - employee.transform.position).magnitude <= WorkRange)
            {
                StartCoroutine(this.Co_WorkRoutine(employeeEscapeRoutine, employee));

                yield break;
            }

            yield return null;
        }
    }
}
