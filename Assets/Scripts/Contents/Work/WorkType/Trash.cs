using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Trash : Work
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
        // Table Trash -> Employee Stacker
        TableController tableController = Context as TableController;

        while (ConditionCheck() == true && tableController.Trashes.Count != 0)
        {
            Item trash = tableController.Trashes.Last<Item>();
            tableController.Trashes.RemoveAt(tableController.Trashes.Count - 1);
            trash.gameObject.SetActive(true);

            employee.Stacker.Push(trash.gameObject);

            yield return new WaitForSeconds(0.1f);
        }

        tableController.State = Define.State.Idle;
        AddWork();

        if(employee.Stacker.IsEmpty == false)
        {
            int randomIndex = UnityEngine.Random.Range(0, NextWorks.Count);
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
        if ((Define.WorkType.TrashCan == workType) && nextWork != null)
        {
            NextWorks.Add(nextWork);
        }
    }
}
