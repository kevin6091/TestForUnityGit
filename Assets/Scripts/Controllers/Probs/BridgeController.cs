using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeController : ProbController
{
    const Define.ItemType _needsType = Define.ItemType.Wood;
    const int _numNeeds = 9;

    Needs UpgradeTaskNeeds { get; set; } = null;

    protected override void Awake()
    {
        base.Awake();

        ProbType = Define.ProbType.Bridge;
    }

    public override void Init()
    {
        base.Init();

        Managers.Event.TriggerEvent(Define.Events.BuildBridge);
    }

    protected override void InitUpgradeTask(UpgradeTask upgradeTask)
    {
        upgradeTask.Progress.MaxProgress = (float)_numNeeds - Mathf.Epsilon;
        upgradeTask.Progress.OnCompleteHandler += OnProgressComplete;
        upgradeTask.Progress.ProgressDecorator += ProgressDeco;

        upgradeTask.Needs = new Needs(_needsType, _numNeeds);
        UpgradeTaskNeeds = upgradeTask.Needs;
    }

    protected override bool ProgressDeco(Progress progress)
    {
        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        if(scene == null)
        {
            return false;
        }

        PlayerController player = scene.GamePlayer;
        if(player == null)
        {
            return false;
        }

        if (player.Stacker.IsEmpty ||
            player.Stacker.ItemType != _needsType)
        {
            return false;
        }

        int aquired = _numNeeds - UpgradeTaskNeeds.NumNeeds;

        if(aquired <= (int)Mathf.Floor(progress.CurProgress))
        {
            UpgradeTaskNeeds.AquireNeed();
            progress.AddProgress(1);

            GameObject woodObject = player.Stacker.Pop();
            progress.StartCoroutine(Util.Co_MoveParabolic(woodObject, progress.transform, 0.1f));
            Managers.Item.Destoy(woodObject, 0.1f);

            if(UpgradeTaskNeeds.IsEnough)
            {
                progress.ForcedComplete();
            }
        }

        return true;
    }
}
