using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FireWoodsController : ProbController
{
    InteractCollider _interacCollider = null;
    Coroutine _coroutineHandle = null;

    private int _remainWoods;
    private int _originPlayerStackSize;
    List<GameObject> _dummyWoods = new List<GameObject>();

    protected override void Awake()
    {
        base.Awake();

        ProbType = Define.ProbType.FireWoods;
        _interacCollider = GetComponentInChildren<InteractCollider>();

        Transform child = transform.Find("Models");
        foreach(Transform woodTransform in child)
        {
            _dummyWoods.Add(woodTransform.gameObject);
        }

        _remainWoods = _dummyWoods.Count;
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

        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        PlayerController player = scene.GamePlayer;
        _originPlayerStackSize = player.Stacker.MaxSize;
        player.Stacker.MaxSize = _remainWoods;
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

            GameObject lastDummy = _dummyWoods[_dummyWoods.Count - 1];
            MeshRenderer meshRenderer = lastDummy.GetComponent<MeshRenderer>();

            Bounds bounds = meshRenderer.bounds;
            wood.transform.position = bounds.center;
            wood.transform.rotation = lastDummy.transform.rotation;

            lastDummy.SetActive(false);
            _dummyWoods.RemoveAt(_dummyWoods.Count - 1);

            dstStacker.Push(wood.gameObject);

            yield return new WaitForSeconds(0.1f);
        }

        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        PlayerController player = scene.GamePlayer;

        player.Stacker.MaxSize = _originPlayerStackSize;
    }
}
