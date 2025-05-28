using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BugerServing_Stand : Work
{
    void Start()
    {
        
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        #region BugerStacker
        // Employee Stacker -> Stand Stacker
        employee.Target.TargetObj = this.gameObject;
        employee.Target.Range = WorkRange;
        employee.State = Define.State.Move;

        StandController standController = Context as StandController;

        while (employee.Stacker.IsEmpty == false)
        {
            if (employee.State == Define.State.Idle)
                standController.Stacker.Push(employee.Stacker.Pop());
            yield return new WaitForSeconds(0.1f);
        }
        #endregion

        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);
        Managers.Resource.Instantiate("Test/WorkDoneParticle", transform);

        yield break;
    }
}