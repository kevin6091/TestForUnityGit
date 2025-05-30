using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Counter : Work
{
    [SerializeField] float WorkTime = 3.0f;

    private void Start()
    {
        Managers.Work.AddWork(this);
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        // Employee 상태 변경
        employee.State = Define.State.Interact;

        // Stand-EmployeeHolder On
        StandController standController = Context as StandController;
        standController.Holder.HoldObject = employee.gameObject;

        float accTime = 0.0f;

        while (true)
        {
            accTime += Time.deltaTime;
            if (accTime >= WorkTime)
                break;

            if (standController.Stacker.IsEmpty ||
                standController.WaitingLine.IsEmpty || 
                standController.Holder.HoldObject.tag == "Player" ||
                standController.WaitingLine.Peek().State != Define.State.Idle)
                break;

            yield return null;
        }

        AddWork();
        standController.Holder.HoldObject = null;
        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);
        Managers.Resource.Instantiate("Test/WorkDoneParticle", transform);

        yield break;
    }

}
