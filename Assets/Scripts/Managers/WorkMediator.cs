using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorkMediator : BaseManager
{
    public override void OnUpdate()
    {
        Work work = Managers.Work.TryPeekToWorks;
        EmployeeController employee = Managers.Employee.TryPeekEmployees;

        if (work != null && employee != null)
        {
            work = Managers.Work.DeQueueToWorks;

            while (work.gameObject.activeInHierarchy == false)
            {
                work = Managers.Work.TryPeekToWorks;
                if(work != null)
                {
                    work = Managers.Work.DeQueueToWorks;
                }
                else
                {
                    break;
                }
            }

            if(work != null)
            {
                employee = Managers.Employee.DeQueueEmployees;

                // 알바를 Work로 이동시키는 코루틴 실행
                CoroutineHelper.MyStartCoroutine(work, work.Co_PrepareWorkRoutine(employee), false);
            }

        }
    }
}