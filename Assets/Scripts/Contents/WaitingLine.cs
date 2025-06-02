using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

//  TODO: Need Refactoring WaitingLine System

public class WaitingLine : MonoBehaviour
{
    private LinkedList<CreatureController> _lineCreatures = new LinkedList<CreatureController>();
    private Vector3 _offset = Vector3.zero;

    public Vector3 Offset { get { return _offset; } set { _offset = value; } }
    public int Count { get { return _lineCreatures.Count; } }
    public bool IsEmpty { get { return Count == 0; } }

    public Action topReachedEvents;

    private List<CustomerController> _blockedCustomers = new List<CustomerController>();

    void OnUsePhoneFinished()
    {
        CreatureController[] lineObjects = _lineCreatures.ToArray();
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
        }
        else if (creature.State == Define.State.Move)
        {
            StartCoroutine(Co_ChangeStateWhenReached(creature, Define.State.UsePhone));
        }

        while (true)
        {
            node = node.Next;
            if(node == null)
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
                StartCoroutine(Co_ChangeStateWhenReached(creature, Define.State.Angry));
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

    private void OnTopCreatureReached()
    {
        if(_lineCreatures.First.Value.State != Define.State.UsePhone)
        {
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
        if(IsEmpty)
        {
            creature.Target.Offset = Vector3.zero;
        }
        else
        {
            creature.Target.Offset = _lineCreatures.Last.Value.Target.Offset + Offset;
        }
        creature.State = Define.State.Move;

        bool isUsePhone = false;

        CreatureController[] lineCreatures = _lineCreatures.ToArray();
        for (int i = 0; i < Count; ++i)
        {
            CreatureController curCreature = lineCreatures[i];
            if (curCreature.State == Define.State.UsePhone)
            {
                isUsePhone = true;
            }
        }

        if (isUsePhone)
        {
            StartCoroutine(Co_ChangeStateWhenReached(creature, Define.State.Angry));
        }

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

        bool isBlocked = false;
        for (int i = 0; i < Count; ++i)
        {
            CreatureController curCreature = lineObjects[i];

            if (curCreature.State == Define.State.UsePhone)
            {
                isBlocked = true;

                curCreature.Events[CreatureController.EventType.UsePhoneFinished] -= OnUsePhoneFinished;
                curCreature.Events[CreatureController.EventType.UsePhoneFinished] += OnUsePhoneFinished;

                continue;
            }

            if (i == 0)
            {
                curCreature.Target.Offset = Vector3.zero;
            }
            else
            {
                CreatureController frontCreature = lineObjects[i - 1];
                curCreature.Target.Offset = frontCreature.Target.Offset + Offset;
            }

            curCreature.State = Define.State.Move;

            if (isBlocked)
            {
                if (curCreature.State != Define.State.Angry)
                {
                    StartCoroutine(Co_ChangeStateWhenReached(curCreature, Define.State.Angry));
                }
            }
        }

        creature.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;

        if (_lineCreatures.Count > 0)
        {
            SubscribeTopCreature();
        }

        return creature;
    }

    IEnumerator Co_ChangeStateWhenReached(CreatureController creature, Define.State state)
    {
        while (true)
        {
            if (creature.IsReachedTarget())
            {
                foreach(CreatureController curCreature in _lineCreatures)
                {
                    if(curCreature.State == Define.State.UsePhone)
                    {
                        creature.State = state;
                    }

                    if (curCreature == creature)
                    {
                        break;
                    }
                }

                yield break;
            }

            yield return new WaitForSeconds(0.2f);
        }
    }
}
