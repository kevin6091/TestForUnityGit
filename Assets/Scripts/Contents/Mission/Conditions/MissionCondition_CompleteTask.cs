using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionCondition_CompleteTask : MissionCondition
{
    [SerializeField] UpgradeTask _upgradeTask = null;

    private void Start()
    {
        if(_upgradeTask == null)
        {
            Debug.Log("NonSetup UpgradeTask : MissionCondition_CompleteTask");
            Complete(this);
        }

        else
        {
            _upgradeTask.Progress.OnCompleteHandler -= OnCompleteProgress;
            _upgradeTask.Progress.OnCompleteHandler += OnCompleteProgress;
        }
    }

    private void OnCompleteProgress(Progress progress)
    {
        _upgradeTask.Progress.OnCompleteHandler -= OnCompleteProgress;

        Complete(this);
    }
}
