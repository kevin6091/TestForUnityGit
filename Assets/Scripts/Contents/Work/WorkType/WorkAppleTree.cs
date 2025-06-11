using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorkAppleTree : Work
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
        #region AppleTree 
        // BugerGenerator Stacker -> Employee Stacker

        AppleTreeController generatorController = Context as AppleTreeController;

        while (ConditionCheck() == true && employee.Stat.MaxStackSize > employee.Stacker.Count)
        {
            if (generatorController.Stacker.IsEmpty == false)
                employee.Stacker.Push(generatorController.Stacker.Pop());

            yield return new WaitForSeconds(0.1f);
        }
        #endregion

        AddWork();

        if (employee.Stacker.IsEmpty == false)
        {
            //  0 ÀÏ¶§ 0³ª¿È
            if(NextWorks.Count == 0)
            {
                yield break;
            }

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
        if ((Define.WorkType.BugerServing_Stand == workType ||
            Define.WorkType.BugerServing_DT == workType ||
            Define.WorkType.BugerServing_Kiosk == workType) && nextWork != null)
        {
            NextWorks.Add(nextWork);
        }
    }
}
