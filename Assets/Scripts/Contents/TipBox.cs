using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Diagnostics;

public class TipBox : MonoBehaviour
{
    InteractCollider interCollider { get; set; } = null;

    int _money = 2000;

    List<Item> _moneyContainer = new List<Item>();

    Vector3 startOffset = new Vector3(0.135f * -3.5f, 0.2f * 0.5f, 0.325f * -0.5f);
    Vector3 Offset = new Vector3(0.135f, 0.2f, 0.325f);
    int _numX = 8;
    int _numY = 10;
    int _numZ = 3;
    int _maxCount;

    private void Awake()
    {
        GameObject InteractColliderObject = transform.Find("InteractCollider").gameObject;
        interCollider = InteractColliderObject.GetComponent<InteractCollider>();

        interCollider.TriggerEnterEvents += OnTriggerEnter;

        GameObject moneyContainerObject = new GameObject { name = "MoneyRoot" };
        moneyContainerObject.transform.SetParent(transform);
        moneyContainerObject.transform.position = transform.position;   

        int maxIdx = _numX * _numY * _numZ;
        _maxCount = maxIdx;
        Vector3 startPos = transform.position + startOffset;

        for (int i = 0; i < maxIdx; ++i)
        {
            Item money = Managers.Item.CreateItem(Define.ItemType.Money);
            _moneyContainer.Add(money);

            int idxX = i % _numX;
            int idxY = i / (_numX * _numZ);
            int idxZ = (i / _numX) % _numZ;

            Vector3 curOffset = new Vector3(Offset.x * idxX, Offset.y * idxY, Offset.z * idxZ) + startOffset;
            money.transform.SetParent(moneyContainerObject.transform);
            money.transform.localPosition = curOffset;
        }
    }

    //private void Update()
    //{
    //    int maxIdx = _numX * _numY * _numZ;
    //    Vector3 startPos = transform.position + startOffset;

    //    for (int i = 0; i < maxIdx; ++i)
    //    {
    //        Item money = Managers.Item.CreateItem(Define.ItemType.Money);
    //        _moneyContainer.Add(money);

    //        int idxX = i % _numX;
    //        int idxY = i / (_numX * _numZ);
    //        int idxZ = (i / _numX) % _numZ;

    //        Vector3 curOffset = new Vector3(Offset.x * idxX, Offset.y * idxY, Offset.z * idxZ) + startOffset;
    //        money.transform.SetParent(transform);
    //        money.transform.localPosition = curOffset;
    //    }
    //}

    private bool MoneyGain(int money)
    {
        if(_money < money)
        {
            return false;
        }

        _money -= money;

        if(_money < 2000)
        {
            float ratio = (float)_money / 2000;
            float activeCnt = _maxCount * ratio;

            for(int i = (int)activeCnt; i < _moneyContainer.Count; ++i)
            {
                _moneyContainer[i].gameObject.SetActive(false);
            }
        }

        Managers.PlayData.ResourceData.Money += money;
        Managers.Event.TriggerEvent(Define.Events.MoneyGain);

        return true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            StartCoroutine(Co_MoneyGain());
        }
    }

    private IEnumerator Co_MoneyGain()
    {
        const float coolTime = 0.1f;
        const int slicedMoney = 300;

        while(_money > 0)
        {
            TransferMoneyToPlayer();
            MoneyGain(Mathf.Min(slicedMoney, _money));

            yield return new WaitForSeconds(coolTime);
        }

        Managers.PlayData.SaveAll(); 
    }

    private void TransferMoneyToPlayer()
    {
        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        if (scene == null)
        {
            return;
        }

        PlayerController player = scene.GamePlayer;
        if (player == null)
        {
            return;
        }

        Item money = Managers.Item.CreateItem(Define.ItemType.Money);
        if (money == null)
        {
            return;
        }

        money.transform.position = transform.position;

        StartCoroutine(Util.Co_MoveParabolic(money.gameObject, player.transform, 0.2f));
        Managers.Item.DestoyItem(money.gameObject, 0.2f);
    }
}
