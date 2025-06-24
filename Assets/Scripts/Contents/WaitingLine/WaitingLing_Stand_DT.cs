using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class WaitingLing_Stand_DT : MonoBehaviour
{
    private List<GameObject> WayPoints { get; set; } = new List<GameObject>();
    private GameObject WayPointStart { get; set; } // 아직 Active안 된 차들이 대기하는 곳
    private GameObject WayPointEnd { get; set; } // 맨 앞의 차가 Dequeue될 때의 목표
    private Queue<VehicleController> Line { get; set; } = new Queue<VehicleController>(); // 실제 차들이 줄 서는 큐
    private Queue<VehicleController> Prepares { get; set; } = new Queue<VehicleController>(); // 차들이 줄 서기 전에 대기 큐
    public VehicleController Peek { get { return Line.Count > 0 ? Line.Peek() : null; } }
    public bool IsEmpty { get { return Line.Count <= 0; } }

    void Awake()
    {
        WayPointStart = Util.FindChild(gameObject, "WayPoint_Start", false);
        WayPointEnd = Util.FindChild(gameObject, "WayPoint_End", false);

        for (int i = 0; i < 8; i++)
        {
            WayPoints.Add(Util.FindChild(gameObject, $"WayPoint_{i}", true));

            GameObject vehicleObject = Managers.Resource.Instantiate("Vehicles/Vehicles_PizzaCar");
            vehicleObject.transform.position = WayPointStart.transform.position;
            vehicleObject.SetActive(false);
            Prepares.Enqueue(vehicleObject.GetComponent<VehicleController>());
        }

        // AddWorldEvent
        (Managers.Scene.CurrentScene as GameScene).WorldEventsAction -= EnqueueLine;
        (Managers.Scene.CurrentScene as GameScene).WorldEventsAction += EnqueueLine;
    }
    
    public void EnqueueLine(Define.WorldEvents worldEvents)
    {
        if (worldEvents != Define.WorldEvents.DT)
            return;

        VehicleController vehicle = Prepares.Dequeue(); // 실제 Line에 넣어야하기 때문에 대기 큐에서 뺀다
        vehicle.gameObject.SetActive(true); // 대기 큐에서 뺐으니 Active켜준다.
        Line.Enqueue(vehicle); // 실제 Line에 넣는다.
        vehicle.WaitingLineIndex = Line.Count - 1; // Index를 설정해준다.
        vehicle.IsSatisfiedNees = false;
        vehicle.NumItem = 0;
        vehicle.IsStoped = false;

        vehicle.DequeueAction -= DequeueLine;
        vehicle.DequeueAction += DequeueLine;

        // vehicle의 Needs를 설정한다. - 랜덤
        vehicle.Needs = new Needs(Define.ItemType.Apple, UnityEngine.Random.Range(1, 5));
        StartCoroutine(EnqueueMoveRoutine(vehicle));
    }

    public void DequeueLine()
    {
        StartCoroutine(DequeueRoutine());
    }

    private IEnumerator DequeueRoutine()
    {
        yield return null;

        VehicleController vehicle = Line.Dequeue();
        vehicle.Target.TargetObj = WayPointEnd;
        vehicle.State = Define.State.Move;

        StartCoroutine(DequeueMoveRoutine());

        yield return new WaitForSeconds(2.0f);

        vehicle.transform.position = WayPointStart.transform.position;
        vehicle.transform.rotation = WayPointStart.transform.rotation;

        vehicle.gameObject.SetActive(false);
        Prepares.Enqueue(vehicle);
    }

    private IEnumerator EnqueueMoveRoutine(VehicleController curVehicle)
    {
        yield return null;

        float accTime = 0.0f;

        int curIndex = 7;
        int targetIndex = 6;

        while(true)
        {
            accTime += Time.deltaTime;

            if (accTime >= 1.0f)
            {
                accTime = 0.0f;
                if (targetIndex == curVehicle.WaitingLineIndex)
                {
                    curVehicle.IsStoped = true;
                    yield break;
                }
                else
                {
                    curIndex--;
                    targetIndex--;
                }
            }

            GameObject wayPoint = WayPoints[curIndex];
            GameObject targetWayPoint = WayPoints[targetIndex];

            curVehicle.transform.position = Vector3.Lerp(wayPoint.transform.position, targetWayPoint.transform.position, accTime);
            curVehicle.transform.rotation = Quaternion.Slerp(wayPoint.transform.rotation, targetWayPoint.transform.rotation, accTime);

            yield return null;
        }
    }

    private IEnumerator DequeueMoveRoutine()
    {
        yield return null;

        float ratio = 0.0f;

        while (true)
        {
            ratio += Time.deltaTime;

            foreach (VehicleController vehicle in Line)
            {
                vehicle.IsStoped = false;
                GameObject curWayPoint = WayPoints[vehicle.WaitingLineIndex];
                GameObject targetWayPoint = WayPoints[vehicle.WaitingLineIndex - 1];
                vehicle.transform.position = Vector3.Lerp(curWayPoint.transform.position, targetWayPoint.transform.position, ratio);
                vehicle.transform.rotation =Quaternion.Slerp(curWayPoint.transform.rotation, targetWayPoint.transform.rotation, ratio);

                if (ratio >= 1.0f)
                {
                    vehicle.WaitingLineIndex--;
                    vehicle.IsStoped = true;
                }
            }

            if(ratio >= 1.0f)
            {
                yield break;
            }
            else
            {
                yield return null;
            }
        }
    }
}