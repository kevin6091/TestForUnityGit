using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StackerCollider_Pop : MonoBehaviour
{
    PlayerController _playerController = null;
    PlayerController PlayerController
    {
        get
        {
            if (_playerController == null)
            {
                _playerController = ((GameScene)Managers.Scene.CurrentScene).GamePlayer;
            }

            return _playerController;
        }
    }

    Stacker _stacker = null;
    Stacker Stacker
    {
        get
        {
            if (_stacker == null)
            {
                _stacker = transform.parent.GetComponentInChildren<Stacker>();
            }

            return _stacker;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
            CoroutineHelper.MyStartCoroutine(this, Co_StackerPop(), false);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
            CoroutineHelper.MyStopCoroutine(this, Co_StackerPop());
    }

    private IEnumerator Co_StackerPop()
    {
        // StackerCollider -> Player
        while (true)
        {
            if (PlayerController.Stacker.IsEmpty == false &&
               (PlayerController.Stacker.ItemType != Stacker.ItemType))
            {
                yield break;
            }

            if (!Stacker.IsEmpty &&
                (!PlayerController.Stacker.IsFull ||
                PlayerController.Stacker.ItemType == Define.ItemType.Trash))
            {
                PlayerController.Stacker.Push(Stacker.Pop());
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
}
