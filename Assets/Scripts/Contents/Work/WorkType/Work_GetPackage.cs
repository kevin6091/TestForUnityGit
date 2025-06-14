using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Work_GetPackage : Work
{
    void Awake()
    {
        Managers.Work.ActionAddNextWork -= OnAddNextWork;
        Managers.Work.ActionAddNextWork += OnAddNextWork;
    }

    private void OnEnable()
    {
        AddWork();
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        // Package Stacker -> Employee Stacker
        Stand_DT_PackageControllder stand_DT_PackageController = Context as Stand_DT_PackageControllder;

        while (ConditionCheck() == true && employee.Stat.MaxStackSize > employee.Stacker.Count)
        {
            if (stand_DT_PackageController.Stacker_Package.IsEmpty == false)
                employee.Stacker.Push(stand_DT_PackageController.Stacker_Package.Pop());

            yield return new WaitForSeconds(0.1f);
        }
  
        AddWork();

        if (employee.Stacker.IsEmpty == false)
        {
            //  0 ÀÏ¶§ 0³ª¿È
            if (NextWorks.Count == 0)
            {
                yield break;
            }
            Random.Range(1, 1);
            int randomIndex = Random.Range(0, NextWorks.Count);
            StartCoroutine(NextWorks[randomIndex].Co_WorkRoutine(employeeWorkDoneRoutine, employee));
        }
        else
        {
            if (employeeWorkDoneRoutine != null)
                StartCoroutine(employeeWorkDoneRoutine);
        }

        yield break;
    }

    protected override void OnAddNextWork(Define.WorkType workType, Work nextWork)
    {
        if (workType == Define.WorkType.Servine_DT && nextWork != null)
        {
            NextWorks.Add(nextWork);
        }
    }
}
