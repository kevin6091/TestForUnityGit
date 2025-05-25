using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneratorController : ProbController
{
    public Stacker _stacker { get; private set; } = null;
    public float _generateSpeed { get; set; } = 5f;
    public int _maxCount { get; set; } = 6;

    private Coroutine _coroutine = null;
    public override void Init()
    {
        base.Init();

        _stacker = GetComponentInChildren<Stacker>();
        StateMachine.RegisterState<StateIdleGenerator>(Define.State.Idle, this);
        StateMachine.RegisterState<StateWaitGenerator>(Define.State.Wait, this);
        State = Define.State.Idle;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerController _PlayerController = other.gameObject.GetComponentInChildren<PlayerController>();
            _coroutine = StartCoroutine(Co_SendItemToPlayer(_PlayerController));
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator Co_SendItemToPlayer(PlayerController p)
    {
        while (true)
        {
            yield return null;

            if (_stacker.IsEmpty)    // Stacker is empty
            {
                continue;
            }

            if (!p._stacker.IsEmpty && (_stacker.ItemType != p._stacker.ItemType || p._maxCount <= p._stacker.Count))
            // Cannot push Item to Player
            {
                continue;
            }

            GameObject gameObject = _stacker.Pop();
            if (gameObject != null)
            {
                p._stacker.Push(gameObject);
                yield return new WaitForSeconds(0.1f);
            }

        }
    }


    #region For Future. Upgrade
    private void Upgrade()
    {

    }
    private void ChangeModel()
    {
    }
    #endregion
}
