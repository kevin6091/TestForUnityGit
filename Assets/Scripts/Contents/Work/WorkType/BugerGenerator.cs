using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BugerGenerator : Work
{
    void Start()
    {
        Managers.Work.AddWork(this);
        Managers.Work.ActionAddNextWork -= OnAddNextWork;
        Managers.Work.ActionAddNextWork += OnAddNextWork;
    }

    public override IEnumerator Co_WorkRoutine(IEnumerator employeeWorkDoneRoutine, EmployeeController employee)
    {
        #region Buger Generator 
        // BugerGenerator Stacker -> Employee Stacker

        GeneratorController generatorController = Context as GeneratorController;

        while (ConditionCheck() == true && employee.Stat.MaxStackSize > employee.Stacker.Count)
        {
            if (generatorController.Stacker.IsEmpty == false)
                employee.Stacker.Push(generatorController.Stacker.Pop());

            yield return new WaitForSeconds(0.1f);
        }
        #endregion

        AddWork();

        int randomIndex = Random.Range(0, NextWorks.Count);
        StartCoroutine(NextWorks[randomIndex].Co_WorkRoutine(employeeWorkDoneRoutine, employee));

        yield break;
    }

    protected override void OnAddNextWork(Define.WorkType workType, Work nextWork)
    {
        if((Define.WorkType.BugerServing_Stand == workType || 
            Define.WorkType.BugerServing_DT == workType ||
            Define.WorkType.BugerServing_Kiosk == workType) && nextWork != null) 
        {
            NextWorks.Add(nextWork);
        }
    }
}
