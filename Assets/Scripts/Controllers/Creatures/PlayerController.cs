using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class PlayerController : CreatureController
{
    private IKController _IKController = null;
    public Stacker Stacker { get; private set; } = null;
    public Emote Emote { get; private set; } = null;

    public Vector3 MoveDirection { get; set; } = Vector3.zero;

    public int MaxCount { get; set; } = 6;  // 추후에 수정 요망

    protected override void Awake()
    {
        base.Awake();

        _IKController = gameObject.GetOrAddComponent<IKController>();
        Emote = gameObject.GetOrAddComponent<Emote>();
        Stacker = GetComponentInChildren<Stacker>();
        gameObject.GetOrAddComponent<StackerMax>();

        StateMachine.RegisterState<StateIdlePlayer>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMovePlayer>(Define.State.Move, this);
        StateMachine.RegisterState<StateInteractPlayer>(Define.State.Interact, this);
        StateMachine.RegisterState<StateEmotePlayer>(Define.State.Emote, this);
    }

    public override void Init()
    {
        base.Init();

        State = Define.State.Idle;

        //  Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Drag)] -= JoyStickMove;
        //  Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Drag)] += JoyStickMove;
        //  Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Up)] -= StopJoyStickMove;
        //  Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Up)] += StopJoyStickMove;

        Managers.Input.MyJoyStickHandler -= OnMyJoyStickMove;
        Managers.Input.MyJoyStickHandler += OnMyJoyStickMove;

        Managers.Event.Unsubscribe(Define.Events.MissionComplete, OnMissionComplete);
        Managers.Event.Subscribe(Define.Events.MissionComplete, OnMissionComplete);


        //  Sync Hand Socket Stacker
        for (int i = 0; i < transform.childCount; ++i)
        {
            if (transform.GetChild(i).name == "Stacker")
            {
                _IKController.LeftHandTarget = transform.GetChild(i).gameObject.GetComponent<Stacker>().LeftHandSocket;
                _IKController.RightHandTarget = transform.GetChild(i).gameObject.GetComponent<Stacker>().RightHandSocket;
                break;
            }
        }

        int SpeedLevel = Managers.PlayData.UpgradeData.PlayerSpeedLevel;
        int StackingLevel = Managers.PlayData.UpgradeData.PlayerStackingLevel;

        Stat.MoveSpeed = Managers.Data.StatDict[SpeedLevel].moveSpeed;
        Stat.MaxStackSize = Managers.Data.StatDict[StackingLevel].maxStackSize;

        Stacker.MaxSize = Stat.MaxStackSize;
        Agent.speed = Stat.MoveSpeed;

        Managers.Upgrade.OnUpgradeHandler -= OnUpgrade;
        Managers.Upgrade.OnUpgradeHandler += OnUpgrade;

        Stacker.pushEvent -= OnStackPushedSound;
        Stacker.pushEvent += OnStackPushedSound;

        // Test
        Stat.MoveSpeed = 10;
    }

    public void OnFootSound()
    {
        Managers.Sound.Play("SFX_Footstep");
    }

    public void OnStackPushedSound()
    {
        Managers.Sound.Play("SFX_Stack");        
    }

    public void OnStackPopSound()
    {
        Managers.Sound.Play("SFX_Stack");
    }

    private void OnMissionComplete()
    {
        Emote.Type = Emote.EmoteType.Nice;
        State = Define.State.Emote;
    }

    public void OnUpgrade(Define.UpgradeType type, int level)
    {
        switch (type)
        {
            case Define.UpgradeType.PlayerStackingUpgrade:
                Stat.MaxStackSize = Managers.Data.StatDict[level].maxStackSize;
                Stacker.MaxSize = Stat.MaxStackSize;
                break;

            case Define.UpgradeType.PlayerSpeedUpgrade:
                Stat.MoveSpeed = Managers.Data.StatDict[level].moveSpeed;
                Agent.speed = Stat.MoveSpeed;
                break;
        }
    }

    void OnMyJoyStickMove(Vector3 dir)
    {
        if(dir.magnitude < Mathf.Epsilon)
        {
            State = Define.State.Idle;
            return;
        }

        Transform camTransform = Camera.main.transform;
        Vector3 camForward = camTransform.forward;
        Vector3 camRight = camTransform.right;

        dir = new Vector3(dir.x, 0.0f, dir.y);

        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        MoveDirection = dir.x * camRight + dir.z * camForward;

        State = Define.State.Move;
    }

    void JoyStickMove(object[] objects)
    {
        Vector3 dir = ((Vector3)objects[0]).normalized;

        Transform camTransform = Camera.main.transform;
        Vector3 camForward = camTransform.forward;
        Vector3 camRight = camTransform.right;

        dir = new Vector3(dir.x, 0.0f, dir.y);

        camForward.y = 0; 
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = dir.x * camRight + dir.z * camForward;

        NavMeshAgent nma = GetComponent<NavMeshAgent>();
        nma.Move(moveDirection * Time.deltaTime * Stat.MoveSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDirection), 0.2f);

        State = Define.State.Move;
    }

    void StopJoyStickMove(object[] objects)
    {
        State = Define.State.Idle;
    }

    public void OnKeyboard()
    {
        State curState = StateMachine.CurState;
        if (curState is IKeyHandler == true)
        {
            IKeyHandler keyHandler = (IKeyHandler)curState;
            keyHandler.OnKeyboard();
        }
    }

    public void LeanStacker(Quaternion targetRotation, float time, float waitTime = 0f)
    {
        Stacker.Lean(targetRotation, time, waitTime);
    }

    public void UpdateArm()
    {
        if (0 == Stacker.Count)
        {
            UpdateArmToZero();
        }
        else
        {
            float curWeight = _IKController.Weight;
            curWeight = Mathf.Min(curWeight + Time.deltaTime * 5f, 1f);
            _IKController.Weight = curWeight;
        }
    }

    public void UpdateArmToZero()
    {
        float curWeight = _IKController.Weight;
        curWeight = Mathf.Max(curWeight - Time.deltaTime * 5f, 0f);
        _IKController.Weight = curWeight;
    }

    public IEnumerator Co_Test()
    {
        Debug.Log("Execute Coroutine");
        yield return new WaitForSeconds(3f);
        yield break;
    }
}
