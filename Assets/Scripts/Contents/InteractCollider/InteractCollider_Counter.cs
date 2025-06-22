using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InteractCollider_Counter : MonoBehaviour
{
    InteractCollider _interactCollider = null;
    PlayerController _playerController = null;
    StandController _context = null;

    void Start()
    {
        _interactCollider = Util.FindChild<InteractCollider>(gameObject);
        _playerController = ((GameScene)Managers.Scene.CurrentScene).GamePlayer;
        _context = transform.parent.GetComponent<StandController>();

        _interactCollider.TriggerStayEvents -= OnInteractColliderStay;
        _interactCollider.TriggerStayEvents += OnInteractColliderStay;

        _interactCollider.TriggerExitEvents -= OnInteractColliderExit;
        _interactCollider.TriggerExitEvents += OnInteractColliderExit;
    }

    private void OnInteractColliderStay(Collider other)
    {
        if (_context.Stacker.IsEmpty ||
            _context.WaitingLine.IsEmpty ||
            _context.WaitingLine.Peek().State != Define.State.Idle)
        {
            _context.Holder.HoldObject = null;
            _playerController.State = Define.State.Idle;
            return;
        }

        if (_playerController.State == Define.State.Idle)
        {
            _playerController.State = Define.State.Interact;
        }

        _context.Holder.HoldObject = _playerController.gameObject;
    }

    private void OnInteractColliderExit(Collider other) 
    {
        _context.Holder.HoldObject = null;
    }
}
