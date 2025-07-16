using Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;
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

    protected virtual void Awake()
    {
        StateMachine = new StateMachine();

        for (int i = 0; i < (int)EventType.END; ++i)
        {
            Events.Add((EventType)i, null);
        }

        SyncWorldUpgrade();
        CreateObstacle();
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
        Managers.Prob.Register(this, ProbType);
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

        transform.SetParent(parent);
    }

    private void CreateObstacle()
    {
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

        //List<NavMeshAgent> employeeAgents = Managers.Employee.GetAgents();
        //GameScene scene = Managers.Scene.CurrentScene as GameScene;
        //PlayerController player = scene.GamePlayer;
        //NavMeshAgent playerAgent = player.GetComponent<NavMeshAgent>();

        //List<NavMeshAgent> allAgents = new List<NavMeshAgent>();
        //allAgents.AddRange(employeeAgents);
        //allAgents.Add(playerAgent);

        Obstacle.carving  = true;
    }

    private void SyncWorldUpgrade()
    {

        int upgradeLevel = Managers.PlayData.InfraData.upgradeLevel;
        if (_upgradeLevel <= upgradeLevel)
        {
            DestroyUpgardeTask();
            return;
        }

        if (_upgradeLevel == upgradeLevel + 1)
        {
            CreateUpgradeTask();
            gameObject.SetActive(false);
        }

        else
        {
            Managers.Event.Unsubscribe(Define.Events.UpgradeInfra, OnUpgradeInfra);
            Managers.Event.Subscribe(Define.Events.UpgradeInfra, OnUpgradeInfra);
            gameObject.SetActive(false);
        }
    }

    private void OnUpgradeInfra()
    {
        int upgradeLevel = Managers.PlayData.InfraData.upgradeLevel;
        if (_upgradeLevel == upgradeLevel + 1)
        {
            Managers.Event.Unsubscribe(Define.Events.UpgradeInfra, OnUpgradeInfra);

            CreateUpgradeTask();
        }
    }

    private void CreateUpgradeTask()
    {
        UpgradeTask upgradeTask = GetComponentInChildren<UpgradeTask>();

        if (upgradeTask == null)
        {
            GameObject upgradeTaskObj = Managers.Resource.Instantiate("UpgradeTask");
            upgradeTask = upgradeTaskObj.GetComponent<UpgradeTask>();
            upgradeTask.transform.position = transform.position + new Vector3(2f, 0f, 0f);
        }

        //  부모객체가 비활성화되면 함께 비활성화 되므로 대신 활성화되어야할 부모, 컨테이너 역할
        GameObject root = GameObject.Find("@UpgradeTask");
        if (root == null)
        {
            root = new GameObject { name = "@UpgradeTask" };
        }

        upgradeTask.transform.SetParent(root.transform);
        upgradeTask.gameObject.SetActive(true);

        InitUpgradeTask(upgradeTask);
    }

    private void DestroyUpgardeTask()
    {
        UpgradeTask upgradeTask = GetComponentInChildren<UpgradeTask>();
        if (upgradeTask != null)
        {
            Managers.Resource.Destroy(upgradeTask.gameObject, 0f);
        }
    }

    protected virtual void InitUpgradeTask(UpgradeTask upgradeTask)
    {
        upgradeTask.Progress.OnCompleteHandler += OnProgressComplete;
        upgradeTask.Progress.ProgressDecorator += ProgressDeco;
    }

    protected virtual void OnProgressComplete(Progress progress)
    {
        gameObject.SetActive(true);

        const float lerpToTargetTime = 0.3f;
        const float restTargetTime = 1f;
        const float returnTime = 0.3f;

        StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, Vector3.zero, transform.localScale * 1.3f, transform.localScale, 0.5f));
        Camera.main.GetComponent<CameraController>().SetFocus(6f, new List<Transform> { transform }, lerpToTargetTime, restTargetTime, returnTime);
        Managers.Sound.Play("SFX_UpgradeButton");

        StartCoroutine(Co_DelayedBuild(lerpToTargetTime + restTargetTime + returnTime));

        progress.OnCompleteHandler -= OnProgressComplete;
        progress.ProgressDecorator -= ProgressDeco;

        ++Managers.PlayData.InfraData.upgradeLevel;
        Managers.Event.TriggerEvent(Define.Events.UpgradeInfra);
    }

    private IEnumerator Co_DelayedBuild(float time)
    {
        Obstacle.carving = false;
        yield return new WaitForSeconds(time);

        Obstacle.carving = true;
        Managers.Prob.Register(this, ProbType);
    }

    protected virtual bool ProgressDeco(Progress progress)
    {
        int curMoney = Managers.PlayData.ResourceData.Money;
        float totalProgressTime = 1f;
        float progressPerSec = progress.MaxProgress / totalProgressTime;
        int curProgress = Mathf.CeilToInt(progressPerSec * Time.deltaTime);

        if (curMoney < curProgress)
        {
            curProgress = curMoney;
        }

        if (curProgress == 0)
        {
            return false;
        }

        progress.AddProgress(curProgress);

        GameScene scene = Managers.Scene.CurrentScene as GameScene;

        Item money = Managers.Item.Create(Define.ItemType.Money);
        money.transform.position = scene.GamePlayer.transform.position;

        progress.StartCoroutine(Util.Co_MoveParabolic(money.gameObject, progress.transform, 0.2f));
        Managers.Item.Destoy(money.gameObject, 0.2f);

        Managers.PlayData.ResourceData.Money -= curProgress;
        Managers.Event.TriggerEvent(Define.Events.MoneyChanged);

        return true;
    }
}
