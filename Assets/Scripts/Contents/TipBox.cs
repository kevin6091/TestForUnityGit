using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Diagnostics;

interface ITipBox
{
    public void AddMoney(int money);
}

public class TipBox : MonoBehaviour
{
    InteractCollider interCollider { get; set; } = null;

    private int _money = 0;

    private List<Item> _moneyContainer = new List<Item>();

    private int _maxCount;

    const int _numX = 6;
    const int _numY = 10;
    const int _numZ = 3;
    const int _maxRenderMoney = 2000;
    const int _moneySlice = 5;

    private void Awake()
    {
        GameObject InteractColliderObject = transform.Find("InteractCollider").gameObject;
        interCollider = InteractColliderObject.GetComponent<InteractCollider>();

        interCollider.TriggerEnterEvents += OnTriggerEnter;

        GameObject moneyContainerObject = new GameObject { name = "MoneyRoot" };
        moneyContainerObject.transform.SetParent(transform);
        moneyContainerObject.transform.position = transform.position;

        Item moneyTemp = Managers.Item.Create(Define.ItemType.Money);
        Bounds bounds = Managers.Item.GetWorldBounds(moneyTemp.gameObject);

        Vector3 startOffset = Vector3.zero;
        startOffset.x += (bounds.size.x * _numX * -0.5f) + bounds.size.x * 0.5f;
        startOffset.y += bounds.size.y * 0.5f;
        startOffset.z += (bounds.size.z * _numZ * -0.5f) + bounds.size.z * 0.5f;

        Vector3 unitOffset = bounds.size;

        int maxIdx = _numX * _numY * _numZ;
        _maxCount = maxIdx;
        Vector3 startPos = transform.position + startOffset;

        for (int i = 0; i < maxIdx; ++i)
        {
            Item money = Managers.Item.Create(Define.ItemType.Money);
            _moneyContainer.Add(money);

            int idxX = i % _numX;
            int idxY = i / (_numX * _numZ);
            int idxZ = (i / _numX) % _numZ;

            Vector3 curOffset = new Vector3(unitOffset.x * idxX, unitOffset.y * idxY, unitOffset.z * idxZ) + startOffset;
            money.transform.SetParent(moneyContainerObject.transform);
            money.transform.localPosition = curOffset;

            money.gameObject.SetActive(false);
        }

        Managers.Item.Destoy(moneyTemp.gameObject);
    }

    public void AddMoney(int money)
    {
        MoneyInclussive(money);
    }

    private bool MoneyInclussive(int money)
    {
        if(money < 0)
        {
            return false;
        }

        _money += money;
        UpdateMoneyActive();

        return true;
    }

    private bool MoneyExclussive(int money)
    {
        if(_money < money ||
            money < 0)
        {
            return false;
        }

        _money -= money;

        UpdateMoneyActive();

        Managers.PlayData.ResourceData.Money += money;
        Managers.Event.TriggerEvent(Define.Events.MoneyChanged);

        return true;
    }

    void UpdateMoneyActive()
    {
        if (_money < _maxRenderMoney)
        {
            float ratio = Mathf.Min((float)_money / _maxRenderMoney, 1f);
            float activeCnt = _maxCount * ratio;

            for (int i = 0; i < _moneyContainer.Count; ++i)
            {
                if(i < activeCnt)
                {
                    _moneyContainer[i].gameObject.SetActive(true);
                }
                else
                {
                    _moneyContainer[i].gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            StartCoroutine(Co_MoneyExclussive());
        }
    }

    private IEnumerator Co_MoneyExclussive()
    {
        const float duration = 0.1f;
        int slicedMoney = _money / 3;

        while(_money > 0)
        {
            TransferMoneyToPlayer();
            MoneyExclussive(Mathf.Min(slicedMoney, _money));

            yield return new WaitForSeconds(duration);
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

        Item money = Managers.Item.Create(Define.ItemType.Money);
        if (money == null)
        {
            return;
        }

        money.transform.position = transform.position;

        StartCoroutine(Util.Co_MoveParabolic(money.gameObject, player.transform, 0.2f));
        Managers.Item.Destoy(money.gameObject, 0.2f);
    }
}
