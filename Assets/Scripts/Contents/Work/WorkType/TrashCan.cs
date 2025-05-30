using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCan : Work
{
    void Start()
    {
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        // Employee Stacker -> TrashCan

        employee.Target.TargetObj = this.gameObject;
        employee.Target.Range = WorkRange;
        employee.State = Define.State.Move;

        GarbageCanController garbageCanController = Context as GarbageCanController;

        while(true)
        {
            if (employee.State == Define.State.Idle)
            {
                garbageCanController.InteractEnter(employee.Stacker);
                break;
            }
            yield return null;
        }

        while(true)
        {
            if(employee.Stacker.IsEmpty == true)
            {
                garbageCanController.InteractExit(employee.Stacker);
                break;
            }
            yield return null;
        }

        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);

        yield break;
    }
}