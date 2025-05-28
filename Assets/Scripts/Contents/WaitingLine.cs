using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class WaitingLine : MonoBehaviour
{
    private LinkedList<CreatureController> _lineObjects = new LinkedList<CreatureController>();
    private Vector3 _offset = Vector3.zero;

    public Vector3 Offset { get { return _offset; } set { _offset = value; } }
    public int Count { get { return _lineObjects.Count; } }
    public bool IsEmpty { get { return Count == 0; } }

    public Action topReachedEvents;

    private List<CustomerController> _blockedCustomers = new List<CustomerController>();

    void OnUsePhoneFinished()
    {
        CreatureController[] lineObjects = _lineObjects.ToArray();
        for (int i = 0; i < Count; ++i)
        {
            CreatureController customer = lineObjects[i];
            customer.Target.Offset = Offset * i;
            customer.State = Define.State.Move;
        }

        _blockedCustomers.Clear();
    }

    private void Start()
    {
        Managers.Event.Subscribe(Define.Events.CustomerUsePhone, OnUsePhoneEvent);
    }

    void OnUsePhoneEvent()
    {
        if (Count < 2)
        {
            return;
        }

        CreatureController[] lineObjects = _lineObjects.ToArray();
        for (int i = 0; i < Count; ++i)
        {
            CreatureController customer = lineObjects[i];
            if (customer.State == Define.State.UsePhone)
            {
                return;
            }
        }

        LinkedListNode<CreatureController> node = _lineObjects.First;

        int randCount = UnityEngine.Random.Range(1, Count - 1);
        CreatureController creature = null;

        for (int i = 1; i <= randCount; ++i)
        {
            node = node.Next;
            creature = node.Value;
        }

        if (creature.State == Define.State.Idle)
        {
            creature.State = Define.State.UsePhone;
        }

        else if (creature.State == Define.State.Move)
        {
            StartCoroutine(Co_ChangeStateAngryWhenReached(creature));
        }
    }

    private void SubscribeTopCreature()
    {
        if (IsEmpty)
        {
            return;
        }

        _lineObjects.First.Value.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;
        _lineObjects.First.Value.Events[CreatureController.EventType.TargetReached] += OnTopCreatureReached;
    }

    private void OnTopCreatureReached()
    {
        topReachedEvents?.Invoke();
    }

    public CreatureController Peek()
    {
        if (IsEmpty)
        {
            return null;
        }

        return _lineObjects.First();
    }

    public void Enqueue(CreatureController creature)
    {
        creature.Target.TargetObj = gameObject;
        creature.Target.Offset = Offset * Count;
        creature.State = Define.State.Move;

        bool isUsePhone = false;
        foreach (CreatureController creatureController in _lineObjects)
        {
            if (creatureController.State == Define.State.UsePhone)
            {
                isUsePhone = true;
                break;
            }
        }

        if (isUsePhone)
        {
            StartCoroutine(Co_ChangeStateAngryWhenReached(creature));
        }

        _lineObjects.AddLast(creature);

        if (_lineObjects.Count == 1)
        {
            SubscribeTopCreature();
        }
    }

    public CreatureController Dequeue()
    {
        CreatureController creature = null;
        if (_lineObjects.Count <= 0)
            return creature;

        creature = _lineObjects.First.Value;
        _lineObjects.RemoveFirst();

        CreatureController[] lineObjects = _lineObjects.ToArray();

        bool isBlocked = false;
        for (int i = 0; i < Count; ++i)
        {
            CreatureController customer = lineObjects[i] as CustomerController;

            if (customer.State == Define.State.UsePhone)
            {
                isBlocked = true;

                customer.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
                customer.Events[CreatureController.EventType.UsePhoneFinished] += OnUsePhoneFinished;

                continue;
            }

            customer.State = Define.State.Move;
            customer.Target.Offset = Offset * i;

            if (isBlocked)
            {
                if (customer.State != Define.State.Angry)
                {
                    StartCoroutine(Co_ChangeStateAngryWhenReached(customer));
                }
            }
        }

        creature.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;

        if (_lineObjects.Count > 0)
        {
            SubscribeTopCreature();
        }

        return creature;
    }

    IEnumerator Co_ChangeStateAngryWhenReached(CreatureController creature)
    {
        while (true)
        {
            if (creature.IsReachedTarget())
            {
                creature.State = Define.State.Angry;
                yield break;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }
}
