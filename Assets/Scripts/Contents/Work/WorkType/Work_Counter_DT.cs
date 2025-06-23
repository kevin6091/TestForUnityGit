using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
                stand_DTController.Holder.HoldObject.tag == "Player" ||
                stand_DTController.Stacker.IsEmpty ||
                stand_DTController.WaitingLine.IsEmpty)
            {
                break;
            }

            VehicleController vehicle = stand_DTController.WaitingLine.Peek;
            const float coolTime = 1.0f;
            const float lerpTime = 0.2f;

            if (stand_DTController.WaitingLine.Peek.IsTopReached == true && (accTime % coolTime <= Time.deltaTime - 0.001f || accTime % coolTime >= coolTime - Time.deltaTime + 0.001f))
            {
                GameObject gameObject = stand_DTController.Stacker.Pop();

                if (gameObject != null)
                {
                    StartCoroutine(Util.Co_MoveParabolic(gameObject, stand_DTController.PackageMoveParabolicTarget.transform, lerpTime));

                    yield return new WaitForSeconds(lerpTime + 0.4f);

                    StartCoroutine(Util.Co_MoveParabolic(gameObject, vehicle.TargetTransform, lerpTime, 5.0f));
                    Managers.Item.Destoy(gameObject, lerpTime);
                    vehicle.NumItem++;
                }

                if (stand_DTController.Stacker.IsEmpty)
                {
                    break;
                }

                if (vehicle.NumItem >= vehicle.Needs.NumNeeds)
                {
                    vehicle.DequeueAction.Invoke();
                    break;
                }
            }

            yield return null;
        }

        AddWork();

        stand_DTController.Holder.HoldObject = null;

        if (employeeWorkDoneRoutine != null)
            StartCoroutine(employeeWorkDoneRoutine);

        yield break;
    }
}
