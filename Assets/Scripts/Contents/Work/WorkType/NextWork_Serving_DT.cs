using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextWork_Serving_DT : Work
{
    void Start()
    {

    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        // Employee Stacker -> Stand Stacker
        employee.Target.TargetObj = this.gameObject;
        employee.Target.Range = WorkRange;
        employee.State = Define.State.Move;

        Stand_DTController stand_DTController = Context as Stand_DTController;

        while (employee.Stacker.IsEmpty == false)
        {
            if (employee.State == Define.State.Idle)
                stand_DTController.Stacker.Push(employee.Stacker.Pop());
            yield return new WaitForSeconds(0.1f);
        }

        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);

        yield break;
    }
}
