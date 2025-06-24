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
    [SerializeField]
    List<GameObject> _destroyObjects;
    [SerializeField]
    List<GameObject> _activeObjects;

    private List<MissionCondition> _conditions = new List<MissionCondition>();

    public bool IsComplete
    {
        get
        {
            foreach (MissionCondition condition in _conditions)
            {
                if (condition.State != MissionCondition.MissionState.Complete)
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

        foreach (GameObject activeObject in _activeObjects)
        {
            activeObject.SetActive(false);
        }
    }

    private void Start()
    {
        foreach (MissionCondition condition in _conditions)
        {
            condition.OnCompleteHandler -= OnCompleteMissionCondition;
            condition.OnCompleteHandler += OnCompleteMissionCondition;
        }

        foreach (Mission mission in RequireMissions)
        {
            mission.NextMissions.Add(this);
        }
    }

    public void Enter()
    {
        StartCoroutine(Co_EnterSequence());
    }

    public IEnumerator Co_EnterSequence()
    {
        //  Focus
        CameraController camera = Camera.main.GetComponent<CameraController>();

        yield return new WaitUntil(() => camera.Mode == Define.CameraMode.QuarterView_Idle);
        List<Transform> targets = new List<Transform>();
        foreach (GameObject go in _targetObjects)
        {
            targets.Add(go.transform);
        }

        foreach (GameObject activeObject in _activeObjects)
        {
            activeObject.SetActive(true);
        }

        const float targetSize = 9.6f, lerpTime = 0.5f, restTime = 2f, returnTime = 0.5f;
        camera.SetFocus(targetSize, targets, lerpTime, restTime, returnTime);

        //  Script
        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        UI_GameScene sceneUI = scene.SceneUI;
        sceneUI.MissionText = _text;
    }

    public void OnCompleteMissionCondition(MissionCondition condition)
    {
        if (_conditions.Contains(condition) == true)
        {
            condition.OnCompleteHandler -= OnCompleteMissionCondition;
        }

        if (IsComplete)
        {
            OnComplete();
        }
    }

    public void OnForcedCompleteMissionCondition(MissionCondition condition)
    {
        if (_conditions.Contains(condition) == true)
        {
            condition.OnCompleteHandler -= OnCompleteMissionCondition;
        }
    }

    public void ForcedComplete()
    {
        foreach (MissionCondition condition in _conditions)
        {
            condition.Complete(condition);
        }
    }

    private void OnComplete()
    {
        foreach (GameObject destroyObject in _destroyObjects)
        {
            GameObject.Destroy(destroyObject);
        }

        if (Managers.PlayData.IsClearedMission(name))
        {
            return;
        }

        OnCompleteHandler?.Invoke(this);

        Managers.PlayData.AddClearMission(this.name);
        Managers.PlayData.SaveAll();
        Managers.Event.TriggerEvent(Define.Events.MissionComplete);
    }
}
