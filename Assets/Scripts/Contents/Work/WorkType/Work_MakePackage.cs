using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Work_MakePackage : Work
{
    [SerializeField] float WorkTime = 3.0f;

    private void OnEnable()
    {
        AddWork();
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        employee.State = Define.State.Interact;

        Stand_DT_PackageControllder stand_DT_PackageController = Context as Stand_DT_PackageControllder;
        stand_DT_PackageController.Holder.HoldObject = employee.gameObject;

        float accTime = 0.0f;

        while (true)
        {
            accTime += Time.deltaTime;

            if (accTime >= WorkTime ||
                stand_DT_PackageController.Stacker.IsEmpty ||
                stand_DT_PackageController.Holder.HoldObject.tag == "Player")
                break;

            yield return null;
        }

        AddWork();

        stand_DT_PackageController.Holder.HoldObject = null;

        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);

        yield break;
    }
}
