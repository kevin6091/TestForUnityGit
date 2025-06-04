using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StackerCollider_Push : MonoBehaviour
{
    PlayerController _playerController = null;
    PlayerController PlayerController 
    {
        get 
        { 
            if(_playerController == null)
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
            if(_stacker == null)
            {
                _stacker = transform.parent.GetComponentInChildren<Stacker>();
            }

            return _stacker;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
            CoroutineHelper.MyStartCoroutine(this, Co_StackerPush(), false);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
            CoroutineHelper.MyStopCoroutine(this, Co_StackerPush());
    }

    private IEnumerator Co_StackerPush()
    {
        // Player -> StackerCollider
        while (true)
        {
            if (Stacker.IsEmpty == false &&
               (PlayerController.Stacker.ItemType != Stacker.ItemType))
            {
                yield break;
            }
            
            if (!PlayerController.Stacker.IsEmpty&&
                (!Stacker.IsFull ||
                Stacker.ItemType == Define.ItemType.Trash))
            {
                Stacker.Push(PlayerController.Stacker.Pop());
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
}
