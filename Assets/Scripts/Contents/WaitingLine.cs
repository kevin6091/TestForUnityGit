using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

//  TODO: Need Refactoring WaitingLine System

public class WaitingLine : MonoBehaviour
{
    private Queue<CreatureController> _readyQueue = new Queue<CreatureController>();
    private LinkedList<CreatureController> _lineCreatures = new LinkedList<CreatureController>();
    private Vector3 _offset = Vector3.zero;

    public Vector3 Offset { get { return _offset; } set { _offset = value; } }
    public int Count { get { return _lineCreatures.Count; } }
    public bool IsEmpty { get { return Count == 0; } }

    public Action topReachedEvents;

    void OnUsePhoneFinished(CreatureController creature)
    {
        CreatureController[] lineObjects = _lineCreatures.ToArray();

        LinkedListNode<CreatureController> node = _lineCreatures.Find(creature);

        while (node != null)
        {
            Vector3 newOffset = Vector3.zero;
            LinkedListNode<CreatureController> preNode = node.Previous;
            CreatureController curCreature = node.Value;

            if (preNode != null)
            {
                CreatureController frontCreature = preNode.Value;
                newOffset = frontCreature.Target.Offset + Offset;
            }

            curCreature.Target.Offset = newOffset;
            curCreature.State = Define.State.Move;
            node = node.Next;
        }
    }

    private void Start()
    {
        Managers.Event.Subscribe(Define.Events.CustomerUsePhone, OnUsePhoneEvent);
    }

    bool IsBlocked(CreatureController creature)
    {
        LinkedListNode<CreatureController> node = _lineCreatures.First;
        bool isBlocked = false;

        while (true)
        {
            CreatureController curCreature = node.Value;
            if (curCreature == null ||
                curCreature == creature)
            {
                break;
            }

            if (curCreature.State == Define.State.UsePhone)
            {
                isBlocked = true;
                break;
            }

            node = node.Next;
        }

        return isBlocked;
    }

    void OnUsePhoneEvent()
    {
        if (Count < 2)
        {
            return;
        }

        CreatureController[] lineObjects = _lineCreatures.ToArray();
        for (int i = 0; i < Count; ++i)
        {
            CreatureController customer = lineObjects[i];
            if (customer.State == Define.State.UsePhone)
            {
                return;
            }
        }

        LinkedListNode<CreatureController> node = _lineCreatures.First;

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
            creature.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
            creature.Events[CreatureController.EventType.UsePhoneFinished] += OnUsePhoneFinished;
        }

        else if (creature.State == Define.State.Move)
        {
            creature.Events[CreatureController.EventType.TargetReached] -= OnTargetReached_ReserveUsePhone;
            creature.Events[CreatureController.EventType.TargetReached] += OnTargetReached_ReserveUsePhone;
        }

        while (true)
        {
            node = node.Next;
            if (node == null)
            {
                break;
            }

            creature = node.Value;
            if (creature.State == Define.State.Idle)
            {
                creature.State = Define.State.Angry;
            }
            else if (creature.State == Define.State.Move)
            {
                creature.Events[CreatureController.EventType.TargetReached] -= OnTargetReached_ChangeState;
                creature.Events[CreatureController.EventType.TargetReached] += OnTargetReached_ChangeState;
            }
        }
    }

    private void SubscribeTopCreature()
    {
        if (IsEmpty)
        {
            return;
        }

        _lineCreatures.First.Value.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;
        _lineCreatures.First.Value.Events[CreatureController.EventType.TargetReached] += OnTopCreatureReached;
    }

    private void OnTopCreatureReached(CreatureController creature)
    {
        if (_lineCreatures.First.Value == creature)
        {
            _lineCreatures.First.Value.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;

            topReachedEvents?.Invoke();
        }
    }

    public CreatureController Peek()
    {
        if (IsEmpty)
        {
            return null;
        }

        return _lineCreatures.First();
    }

    public void Enqueue(CreatureController creature)
    {
        creature.Target.TargetObj = gameObject;
        if (IsEmpty)
        {
            creature.Target.Offset = Vector3.zero;
        }
        else
        {
            creature.Target.Offset = _lineCreatures.Last.Value.Target.Offset + Offset;
        }

        creature.State = Define.State.Move;

        creature.Events[CreatureController.EventType.TargetReached] -= OnTargetReached_ChangeState;
        creature.Events[CreatureController.EventType.TargetReached] += OnTargetReached_ChangeState;

        _lineCreatures.AddLast(creature);

        if (_lineCreatures.Count == 1)
        {
            SubscribeTopCreature();
        }
    }

    public CreatureController Dequeue()
    {
        CreatureController creature = null;
        if (_lineCreatures.Count <= 0)
            return creature;

        creature = _lineCreatures.First.Value;
        _lineCreatures.RemoveFirst();

        CreatureController[] lineObjects = _lineCreatures.ToArray();

        for (int i = 0; i < Count; ++i)
        {
            CreatureController curCreature = lineObjects[i];

            if (curCreature.State == Define.State.UsePhone)
            {
                continue;
            }

            Vector3 preOffset = curCreature.Target.Offset;
            Vector3 newOffset = Vector3.zero;

            if (i != 0)
            {
                CreatureController frontCreature = lineObjects[i - 1];
                newOffset = frontCreature.Target.Offset + Offset;
            }

            if ((newOffset - preOffset).magnitude > Mathf.Epsilon)
            {
                curCreature.Target.Offset = newOffset;
                curCreature.State = Define.State.Move;
            }
        }

        creature.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;

        if (_lineCreatures.Count > 0)
        {
            SubscribeTopCreature();
        }

        return creature;
    }

    private void OnTargetReached_ChangeState(CreatureController creature)
    {
        if (IsBlocked(creature))
        {
            creature.State = Define.State.Angry;
        }

        creature.Events[CreatureController.EventType.TargetReached] -= OnTargetReached_ChangeState;
    }

    private void OnTargetReached_ReserveUsePhone(CreatureController creature)
    {
        creature.State = Define.State.UsePhone;
        creature.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
        creature.Events[CreatureController.EventType.UsePhoneFinished] += OnUsePhoneFinished;


        LinkedListNode<CreatureController> node = _lineCreatures.Find(creature);
        node = node.Next;

        while (node != null)
        {
            CreatureController curCreature = node.Value;
            if (curCreature.State == Define.State.Idle)
            {
                curCreature.State = Define.State.Angry;
            }

            node = node.Next;
        }
    }
}
