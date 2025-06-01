using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InteractCollider_Trash : MonoBehaviour
{
    InteractCollider _interactCollider = null;
    PlayerController _playerController = null;
    TableController _context = null;

    float _accTime = 0.0f;

    void Start()
    {
        _interactCollider = Util.FindChild<InteractCollider>(gameObject);
        _playerController = ((GameScene)Managers.Scene.CurrentScene).GamePlayer;
        _context = transform.parent.GetComponent<TableController>();

        _interactCollider.TriggerStayEvents -= OnInteractColliderStay;
        _interactCollider.TriggerStayEvents += OnInteractColliderStay;
    }

    private void OnInteractColliderStay(Collider collider)
    {
        if(_context.State == Define.State.Corrupt && _context.Trashes.Count != 0)
        {
            _accTime += Time.deltaTime;
            if(_accTime >= 0.1f)
            {
                _accTime = 0.0f;
                Item trash = _context.Trashes.Last<Item>();
                _context.Trashes.RemoveAt(_context.Trashes.Count - 1);
                trash.gameObject.SetActive(true);

                _playerController.Stacker.Push(trash.gameObject);
            }
        }
    }
}
