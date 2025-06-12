using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct MissionSequenceInfo
{
    public List<GameObject> nonActiveObjects;
    public int price;
    public string eventText;
}

public class MissionHandler : MonoBehaviour
{
    [SerializeField]
    List<Mission> _missions;

    [SerializeField]
    float _delayEnter = 0f;

    private void Start()
    {
        GameObject missionsObj = GameObject.Find("@Missions");
        if(missionsObj == null)
        {
            Debug.Log($"need create {"@Missions"}, : MissionHnalder");
            return;
        }

        Mission[] missions = missionsObj.transform.GetComponentsInChildren<Mission>();
        _missions = new List<Mission>(missions);

        Mission firstMission = _missions.Find((mission) => mission.IsRequireMissionsComplete);
        StartCoroutine(Co_DelayedEnter(firstMission, _delayEnter));
    }

    private IEnumerator Co_DelayedEnter(Mission mission, float time)
    {
        yield return new WaitForSeconds(time);

        mission.OnCompleteHandler -= OnComplete;
        mission.OnCompleteHandler += OnComplete;
        mission.Enter();
    }

    private void OnComplete(Mission completeMission)
    {
        List<Mission> nextMissions = completeMission.NextMissions;
        List<Mission> newActiveMissions = new List<Mission>();

        foreach(Mission mission in nextMissions)
        {
            if (mission.IsRequireMissionsComplete == true)
            {
                StartCoroutine(Co_DelayedEnter(mission, _delayEnter));
            }
        }

        completeMission.OnCompleteHandler -= OnComplete;
    }

    private void FocusTargets(List<Mission> missions)
    {
        //CameraController camera = Camera.main.GetComponent<CameraController>();

        //List<Transform> targets = new List<Transform>();
        //foreach (GameObject go in _curObjects)
        //{
        //    targets.Add(go.transform);
        //}

        //camera.SetFocus(6f, targets, 0.5f, 2f, 0.5f);
    }

    private void OnUpgrade()
    {
        //int curUpgradeLevel = Managers.PlayData.InfraData.upgradeLevel;

        //if (curUpgradeLevel <= _upgradeInfos.Count)
        //{
        //    int curPrice = _upgradeInfos[curUpgradeLevel].price;
        //    string eventText = _upgradeInfos[curUpgradeLevel].eventText;
        //    List<GameObject> nonActiveObjects = _upgradeInfos[curUpgradeLevel].nonActiveObjects;

        //    int curMoney = Managers.PlayData.ResourceData.Money;
        //    if (curMoney < curPrice)
        //    {
        //        return;
        //    }

        //    foreach (GameObject obj in nonActiveObjects)
        //    {
        //        obj.SetActive(true);
        //    }
        //}
    }
}
