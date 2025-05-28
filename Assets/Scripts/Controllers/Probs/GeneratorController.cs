using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneratorController : ProbController
{
    public Stacker Stacker { get; private set; } = null;
    public float GenerateSpeed { get; set; } = 2f;
    private Coroutine _coroutine = null;

    [field: SerializeField] Work BugerGenerator { get; set; } = null;

    public override void Init()
    {
        base.Init();

        Stacker = GetComponentInChildren<Stacker>();
        StateMachine.RegisterState<StateIdleGenerator>(Define.State.Idle, this);
        StateMachine.RegisterState<StateWaitGenerator>(Define.State.Wait, this);
        State = Define.State.Idle;

        Stacker.MaxSize = 10;

        List<Vector3> offsets = new List<Vector3>();
        offsets.Add(new Vector3(0f, 0f, 0.2f));
        offsets.Add(new Vector3(0f, 0f, -0.2f));
        Stacker.SetOffsets(offsets);

        // Work Init
        BugerGenerator.Stacker = Stacker;
        BugerGenerator.ConditionCheck = IsStackerEmpty;
    }

    public bool IsStackerEmpty()
    {
        return !Stacker.IsEmpty;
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

            if (Stacker.IsEmpty)    // Stacker is empty
            {
                continue;
            }

            if (!p.Stacker.IsEmpty && (Stacker.ItemType != p.Stacker.ItemType || p.Stat.MaxStackSize <= p.Stacker.Count))
            // Cannot push Item to Player
            {
                continue;
            }

            GameObject gameObject = Stacker.Pop();
            if (gameObject != null)
            {
                p.Stacker.Push(gameObject);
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
