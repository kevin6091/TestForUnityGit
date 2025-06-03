using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public abstract class ProbController : MonoBehaviour
{
    enum EventType
    {
        END,
    }

    protected StateMachine _stateMachine = null;
    public StateMachine StateMachine { get { return _stateMachine; } private set { _stateMachine = value; } }
    public NavMeshObstacle Obstacle { get; private set; } = null;

    Dictionary<EventType, Action> Events = new Dictionary<EventType, Action>();

    [field: SerializeField] private int _upgradeLevel { get; set; } = 0;

    public Define.ProbType ProbType { get; protected set; } = Define.ProbType.END;

    public Define.State State
    {
        get { return _stateMachine.CurStateType(); }
        set { _stateMachine.ChangeState(value); }
    }

    private void Awake()
    {
        SyncWorldUpgrade();
    }

    protected virtual void Start()
    {
        Init();
        LateInit();
    }

    protected virtual void Update()
    {
        StateMachine.Execute();
    }

    public virtual void Init()
    {
        StateMachine = new StateMachine();
        Obstacle = gameObject.GetOrAddComponent<NavMeshObstacle>();

        MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
        Bounds combinedBounds = new Bounds(transform.position, Vector3.zero);

        foreach (MeshRenderer meshRenderer in meshRenderers)
        {
            if (meshRenderer.gameObject.tag != "Obstacle")
            {
                continue;
            }

            Bounds bounds = meshRenderer.bounds;
            combinedBounds.Encapsulate(bounds);
        }

        combinedBounds.min = transform.InverseTransformPoint(combinedBounds.min);
        combinedBounds.max = transform.InverseTransformPoint(combinedBounds.max);

        Obstacle.size = combinedBounds.size;
        Obstacle.center = combinedBounds.center;

        Obstacle.carving  = true;

        for (int i = 0; i < (int)EventType.END; ++i)
        {
            Events.Add((EventType)i, null);
        }
    }

    public virtual void LateInit()
    {
        if (ProbType == Define.ProbType.END)
        {
            Debug.Log($"PleaseSetupProbtype : {gameObject.name}");
            return;
        }

        Transform root = GameObject.Find("@Probs").transform;
        Transform parent = root.Find($"Prob_{ProbType.ToString()}s");

        Managers.Prob.Register(this, ProbType);

        transform.SetParent(parent);
    }

    private void SyncWorldUpgrade()
    {

        int upgradeLevel = Managers.PlayData.InfraData.upgradeLevel;
        if (_upgradeLevel <= upgradeLevel)
        {
            return;
        }
        
        if (_upgradeLevel == upgradeLevel + 1)
        {
            CreateUpgradeTask();
        }

        else
        {
            Managers.Event.Unsubscribe(Define.Events.UpgradeInfra, OnUpgradeInfra);
            Managers.Event.Subscribe(Define.Events.UpgradeInfra, OnUpgradeInfra);
        }

        gameObject.SetActive(false);
    }

    private void OnUpgradeInfra()
    {
        int upgradeLevel = Managers.PlayData.InfraData.upgradeLevel;
        if (_upgradeLevel == upgradeLevel + 1)
        {
            Managers.Event.Unsubscribe(Define.Events.UpgradeInfra, OnUpgradeInfra);
            CreateUpgradeTask();
        }

        return;
    }

    private void CreateUpgradeTask()
    {
        GameObject upgradeTaskObj = Managers.Resource.Instantiate("UpgradeTask");

        UpgradeTask upgradeTask = upgradeTaskObj.GetComponent<UpgradeTask>();
        upgradeTask.Progress.MaxProgress = 2000f;
        upgradeTask.Progress.ProgressCompleteEvents += OnProgressComplete;
        upgradeTask.Progress.ProgressDecorator += ProgressDeco;

        upgradeTask.transform.position = transform.position + new Vector3(2f, 0f, 0f);
    }

    private void OnProgressComplete(Progress progress)
    {
        gameObject.SetActive(true);

        progress.ProgressCompleteEvents -= OnProgressComplete;
        progress.ProgressDecorator -= ProgressDeco;

        ++Managers.PlayData.InfraData.upgradeLevel;
        Managers.Event.TriggerEvent(Define.Events.UpgradeInfra);
    }

    bool ProgressDeco(Progress progress)
    {
        int curMoney = Managers.PlayData.ResourceData.Money;
        int curProgress = (int)Mathf.Ceil(progress.ProgressPerSec * Time.deltaTime * progress.MaxProgress);

        if (curMoney < curProgress)
        {
            return false;
        }

        GameScene scene = Managers.Scene.CurrentScene as GameScene;

        Item money = Managers.Item.Create(Define.ItemType.Money);
        money.transform.position = scene.GamePlayer.transform.position;

        progress.StartCoroutine(Util.Co_MoveParabolic(money.gameObject, progress.transform, 0.1f));
        Managers.Item.Destoy(money.gameObject, 0.1f);

        Managers.PlayData.ResourceData.Money -= curProgress;
        Managers.Event.TriggerEvent(Define.Events.MoneyChanged);

        return true;
    }


    void OnDrawGizmos()
    {
        if (Obstacle != null)
        {
            //Gizmos.color = Color.red;
            //Gizmos.DrawWireCube(Obstacle.transform.position + Obstacle.center, Obstacle.size);

            MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();
            Bounds combinedBounds = new Bounds(meshRenderers[0].transform.position, Vector3.zero);
        }
    }

}
