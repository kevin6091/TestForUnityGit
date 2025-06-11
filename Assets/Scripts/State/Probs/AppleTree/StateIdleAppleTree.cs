using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Diagnostics;

public class StateIdleAppleTree : StateAppleTree
{
    private List<Coroutine> _generateCoroutines = new List<Coroutine>();
    private List<Coroutine> _animCoroutines = new List<Coroutine>();

    private int numSample { get { return Context.SampleApples.Count; } }
    public StateIdleAppleTree(StateMachine stateMachine, MonoBehaviour context) : base(stateMachine, context)
    {}
    public override void Enter()
    {
        base.Enter();

        for (int i = 0; i < numSample; ++i)
        {
            Coroutine generateCoroutine = Context.StartCoroutine(Co_GenerateFood(Context.SampleApples[i]));
            _generateCoroutines.Add(generateCoroutine);

            Context.SampleApples[i].SetActive(true);
        }
    }

    public override void Execute()
    {
        base.Execute();
    }

    public override void Exit()
    {
        base.Exit();

        ClearCoroutines();

        for(int i = 0; i < numSample; ++i)
        {
            Context.SampleApples[i].SetActive(false);
        }
    }
    
    private void ClearCoroutines()
    {
        if (_generateCoroutines.Count > 0)
        {
            foreach (Coroutine coroutine in _generateCoroutines)
            {
                Context.StopCoroutine(coroutine);
            }
            _generateCoroutines.Clear();
        }

        if (_animCoroutines.Count > 0)
        {
            foreach (Coroutine coroutine in _animCoroutines)
            {
                Context.StopCoroutine(coroutine);
            }
            _animCoroutines.Clear();
        }
    }

    private IEnumerator Co_GenerateFood(GameObject sampleObject)
    {
        while(true)
        {
            Coroutine animCoroutine = Context.StartCoroutine(
                Util.Co_LerpLocalScaleSin(
                    sampleObject, Vector3.zero, 
                    Vector3.one * 1.2f,
                    Vector3.one, 
                    Context.GenerateSpeed));

            _animCoroutines.Add(animCoroutine);

            yield return new WaitForSeconds(Context.GenerateSpeed);

            Context.StopCoroutine(animCoroutine);
            _animCoroutines.Remove(animCoroutine);

            if (Context.Stacker.Count >= Context.Stacker.MaxSize)
            {
                Context.State = Define.State.Wait;
                yield break;
            }

            GameObject appleObject = Managers.Item.Create(Define.ItemType.Apple).gameObject;
            appleObject.transform.position = sampleObject.transform.position;
            appleObject.transform.rotation = sampleObject.transform.rotation;
            Context.Stacker.Push(appleObject);
        }
    }
}
