using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mission_CompleteTask : MissionCondition
{
    [SerializeField] UpgradeTask _upgradeTask = null;

    private void Start()
    {
        if(_upgradeTask == null)
        {
            Debug.Log("NonSetup UpgradeTask : Mission_CompleteTask");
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
