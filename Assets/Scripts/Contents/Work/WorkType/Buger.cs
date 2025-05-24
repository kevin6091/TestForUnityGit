using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Buger : Work
{
    void Start()
    {
        Managers.Work.AddWork(this);
    }

    void Update()
    {

    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        #region Buger Generator 
        // BugerGenerator Stacker -> Employee Stacker

        while (ConditionCheck() == true && employee.Stat.MaxStackSize > employee.Stacker.Count)
        {
            if (Stacker.IsEmpty == false)
                employee.Stacker.Push(Stacker.Pop());

            yield return new WaitForSeconds(0.1f);
        }
        #endregion

        AddWork();

        // Todo : Work ³ª´©ÀÚ..
        #region BugerStacker
        // Employee Stacker -> Stand Stacker
        StandController standController = Managers.Prob.GetNearestProb(Define.ProbType.Stand, employee.transform.position) as StandController;
        employee.Target.TargetObj = standController.Holder.gameObject;
        employee.Target.Range = 0.5f;
        employee.State = Define.State.Move;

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
