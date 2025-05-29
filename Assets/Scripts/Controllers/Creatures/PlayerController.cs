using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : CreatureController
{
    private IKController _IKController = null;
    public Stacker Stacker { get; private set; } = null;

    public int MaxCount { get; set; } = 6;  // 추후에 수정 요망

    public override void Init()
    {
        base.Init();

        _IKController = gameObject.GetOrAddComponent<IKController>();
        Stacker = GetComponentInChildren<Stacker>();

        StateMachine.RegisterState<StateIdlePlayer>(Define.State.Idle, this);
        StateMachine.RegisterState<StateMovePlayer>(Define.State.Move, this);
        StateMachine.RegisterState<StateInteractPlayer>(Define.State.Interact, this);

        State = Define.State.Idle;

        Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Drag)] -= JoyStickMove;
        Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Drag)] += JoyStickMove;
        Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Up)] -= StopJoyStickMove;
        Managers.Input.Actions[(Define.InputEvent.MouseEvent, Define.InputType.Up)] += StopJoyStickMove;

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

        Managers.UI.ShowSceneUI<UI_Joystick>("UI_Joystick");

        for(int i = 0; i < 10; ++i)
        {
            Item trash = Managers.Item.CreateItem(Define.ItemType.Money);
            Stacker.Push(trash.gameObject);
        }

        //Test
        Stat.MaxStackSize = 1000;
        Stat.MoveSpeed = 10.0f;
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
        StartCoroutine(Stacker.Co_Lean(targetRotation, time, waitTime));
    }

    public void UpdateArm()
    {
        if (0 == Stacker.Count)
        {
            float curWeight = _IKController.Weight;
            curWeight = Mathf.Max(curWeight - Time.deltaTime * 5f, 0f);
            _IKController.Weight = curWeight;
        }
        else
        {
            float curWeight = _IKController.Weight;
            curWeight = Mathf.Min(curWeight + Time.deltaTime * 5f, 1f);
            _IKController.Weight = curWeight;
        }
    }

    public IEnumerator Co_Test()
    {
        Debug.Log("Execute Coroutine");
        yield return new WaitForSeconds(3f);
        yield break;
    }
}
