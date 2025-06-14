using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Mission : MonoBehaviour
{

    [SerializeField]
    string _text;
    [SerializeField]
    int _exp;
    [SerializeField]
    List<GameObject> _targetObjects;

    private List<MissionCondition> _conditions = new List<MissionCondition>();

    public bool IsComplete 
    { 
        get
        {
            foreach(MissionCondition condition in _conditions)
            {
                if(condition.State != MissionCondition.MissionState.Complete)
                {
                    return false;
                }
            }

            return true;
        }
    }
    public bool IsRequireMissionsComplete
    {
        get
        {
            foreach (Mission mission in RequireMissions)
            {
                if (mission.IsComplete == false)
                {
                    return false;
                }
            }

            return true;
        }
    }

    [field: SerializeField]
    public List<Mission> RequireMissions { get; private set; } = new List<Mission>();
    public List<Mission> NextMissions { get; private set; } = new List<Mission>();

    public Action<Mission> OnCompleteHandler = null;

    private void Awake()
    {
        MissionCondition[] missionConditions = GetComponentsInChildren<MissionCondition>();
        _conditions = new List<MissionCondition>(missionConditions);

        foreach(MissionCondition condition in missionConditions)
        {
            condition.OnCompleteHandler -= OnCompleteMissionCondition;
            condition.OnCompleteHandler += OnCompleteMissionCondition;
        }

        foreach (Mission mission in RequireMissions)
        {
            mission.NextMissions.Add(this);
        }
    }

    private void Start()
    {
    }

    public void Enter()
    {
        StartCoroutine(Co_EnterSequence());
    }

    public IEnumerator Co_EnterSequence()
    {
        //  Focus
        CameraController camera = Camera.main.GetComponent<CameraController>();

        yield return new WaitUntil(() => camera.Mode == Define.CameraMode.QuarterView);
        List<Transform> targets = new List<Transform>();
        foreach (GameObject go in _targetObjects)
        {
            targets.Add(go.transform);
        }

        camera.SetFocus(6f, targets, 0.5f, 2f, 0.5f);

        //  Script
        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        UI_GameScene sceneUI = scene.SceneUI;
        sceneUI.MissionText = _text;
    }

    public void OnCompleteMissionCondition(MissionCondition condition)
    {
        if(_conditions.Contains(condition) == true)
        {
            condition.OnCompleteHandler -= OnCompleteMissionCondition;
        }

        if(IsComplete)
        {
            Complete();
        }
    }

    public void Complete()
    {
        OnCompleteHandler?.Invoke(this);
        Managers.Event.TriggerEvent(Define.Events.MissionComplete);
    }
}
