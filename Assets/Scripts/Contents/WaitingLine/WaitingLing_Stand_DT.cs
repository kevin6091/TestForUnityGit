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
        for(int i = 0; i < 8; i++)
        {
            WayPoints.Add(Util.FindChild(gameObject, $"WayPoint_{i}", true));

            GameObject vehicleObject = Managers.Resource.Instantiate("Vehicles/Vehicles_PizzaCar");
            vehicleObject.SetActive(false);
            Prepares.Enqueue(vehicleObject.GetComponent<VehicleController>());
        }
        WayPointStart = Util.FindChild(gameObject, "WayPoint_Start", false);
        WayPointEnd = Util.FindChild(gameObject, "WayPoint_End", false);

        // AddWorldEvent
        (Managers.Scene.CurrentScene as GameScene).WorldEvents -= EnqueueLine;
        (Managers.Scene.CurrentScene as GameScene).WorldEvents += EnqueueLine;
    }
    
    public void EnqueueLine()
    {
        VehicleController vehicle = Prepares.Dequeue(); // 실제 Line에 넣어야하기 때문에 대기 큐에서 뺀다
        vehicle.gameObject.SetActive(true); // 대기 큐에서 뺐으니 Active켜준다.
        Line.Enqueue(vehicle); // 실제 Line에 넣는다.
        vehicle.WaitingLineIndex = Line.Count - 1; // Index를 설정해준다.

        // vehicle의 Needs를 설정한다. - 랜덤
        vehicle.Needs = new Needs(Define.ItemType.Pizza, UnityEngine.Random.Range(1, 5));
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

        yield return new WaitForSeconds(2.0f);

        vehicle.transform.position = WayPointStart.transform.position;
        vehicle.transform.rotation = WayPointStart.transform.rotation;

        vehicle.gameObject.SetActive(false);
        Prepares.Enqueue(vehicle);
        StartCoroutine(DequeueMoveRoutine());
    }

    private IEnumerator EnqueueMoveRoutine(VehicleController curVehicle)
    {
        yield return null;

        int curIndex = 7;

        while(true)
        {
            GameObject wayPoint = WayPoints[curIndex];

            curVehicle.transform.position = Vector3.Lerp(curVehicle.transform.position, wayPoint.transform.position, 0.01f);
            curVehicle.transform.rotation = Quaternion.Slerp(curVehicle.transform.rotation, wayPoint.transform.rotation, 0.1f);

            if ((curVehicle.transform.position - wayPoint.transform.position).magnitude <= 1.0f)
            {
                if (curIndex == curVehicle.WaitingLineIndex)
                {
                    yield break;
                }
                else
                {
                    curIndex--;
                }
            }

            yield return null;
        }
    }

    private IEnumerator DequeueMoveRoutine()
    {
        yield return null;

        float ratio = 0.0f; // position, rotation을 보간할 비율
        while (true)
        {
            ratio += Time.deltaTime * 0.5f;
            foreach (VehicleController vehicle in Line)
            {
                GameObject wayPoint = WayPoints[--vehicle.WaitingLineIndex];
                Vector3.Lerp(vehicle.transform.position, wayPoint.transform.position, ratio);
                Quaternion.Slerp(vehicle.transform.rotation, wayPoint.transform.rotation, ratio * 0.7f);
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