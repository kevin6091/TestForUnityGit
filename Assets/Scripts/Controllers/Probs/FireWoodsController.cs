using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FireWoodsController : ProbController
{
    InteractCollider _interacCollider = null;
    Coroutine _coroutineHandle = null;

    private int _remainWoods = 3;

    protected override void Awake()
    {
        base.Awake();

        ProbType = Define.ProbType.FireWoods;
        _interacCollider = GetComponentInChildren<InteractCollider>();
    }

    public bool IsEmpty()
    {
        return _remainWoods == 0;
    }

    public override void Init()
    {
        base.Init();


        _interacCollider.TriggerEnterEvents -= OnTriggerEnter;
        _interacCollider.TriggerExitEvents -= OnTriggerExit;

        _interacCollider.TriggerEnterEvents += OnTriggerEnter;
        _interacCollider.TriggerExitEvents += OnTriggerExit;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            GameScene scene = Managers.Scene.CurrentScene as GameScene;
            PlayerController player = scene.GamePlayer;

            if (_coroutineHandle != null)
            {
                StopCoroutine(_coroutineHandle);
                _coroutineHandle = null;
            }

            _coroutineHandle = StartCoroutine(CoTransferWood(player.Stacker));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            if (_coroutineHandle != null)
            {
                StopCoroutine(_coroutineHandle);
                _coroutineHandle = null;
            }
        }
    }

    private IEnumerator CoTransferWood(Stacker dstStacker)
    {
        if (dstStacker == null)
        {
            yield break;
        }

        if (dstStacker.IsEmpty == false &&
            dstStacker.ItemType != Define.ItemType.Wood)
        {
            yield break;
        }

        while (_remainWoods > 0)
        {
            if (dstStacker.IsFull)
            {
                yield break;
            }

            --_remainWoods;
            Item wood = Managers.Item.Create(Define.ItemType.Wood);
            wood.transform.position = transform.position;
            dstStacker.Push(wood.gameObject);

            yield return new WaitForSeconds(0.1f);
        }
    }
}
