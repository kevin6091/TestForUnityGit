using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Work_Counter_DT : Work
{
    [SerializeField] float WorkTime = 3.0f;

    private void OnEnable()
    {
        AddWork();
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        employee.State = Define.State.Interact;

        Stand_DTController stand_DTController = Context as Stand_DTController;
        stand_DTController.Holder.HoldObject = employee.gameObject;

        float accTime = 0.0f;

        while (true)
        {
            accTime += Time.deltaTime;

            if (accTime >= WorkTime ||
                stand_DTController.Stacker.IsEmpty ||
                stand_DTController.WaitingLine.IsEmpty ||
                stand_DTController.Holder.HoldObject.tag == "Player")
                break;

            yield return null;
        }

        AddWork();

        stand_DTController.Holder.HoldObject = null;

        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);

        yield break;
    }
}
