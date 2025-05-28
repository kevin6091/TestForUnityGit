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

    }

    private IEnumerator Co_Push()
    {
        // Todo : 메인 머지하고 수정
        yield return null;
    }
}
