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

    private void SubscribeTopCreature()
    {
        if(IsEmpty)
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
        if(IsEmpty)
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

        foreach(CustomerController customerController in lineObjects)
        {
            customerController.Target.Offset -= Offset;
            customerController.State = Define.State.Move;
        }
        creature.Events[CreatureController.EventType.TargetReached] -= OnTopCreatureReached;

        if(_lineObjects.Count > 0)
        {
            SubscribeTopCreature();
        }

        return creature;
    }
}
