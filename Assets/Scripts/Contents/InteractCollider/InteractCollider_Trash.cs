using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractCollider_Trash : MonoBehaviour
{
    InteractCollider _interactCollider = null;
    PlayerController _playerController = null;
    TableController _context = null;

    void Start()
    {
        _interactCollider = Util.FindChild<InteractCollider>(gameObject);
        _playerController = ((GameScene)Managers.Scene.CurrentScene).GamePlayer;
        _context = transform.parent.GetComponent<TableController>();

        _interactCollider.TriggerEnterEvents -= OnInteractColliderEnter;
        _interactCollider.TriggerEnterEvents += OnInteractColliderEnter;

        _interactCollider.TriggerExitEvents -= OnInteractColliderExit;
        _interactCollider.TriggerExitEvents += OnInteractColliderExit;
    }

    private void OnInteractColliderEnter(Collider collider) 
    {
        CoroutineHelper.MyStartCoroutine(this, Co_GainTrash(), false);
    }

    private void OnInteractColliderExit(Collider collider) 
    {
        CoroutineHelper.MyStopCoroutine(this, Co_GainTrash());
    }

    private IEnumerator Co_GainTrash()
    {
        yield return null;

        while (_context.Trashes.Count != 0) 
        {
            Item trash = _context.Trashes[0];
            _context.Trashes.RemoveAt(0);
            trash.gameObject.SetActive(true);

            _playerController.Stacker.Push(trash.gameObject);

            yield return new WaitForSeconds(0.1f);
        }

        yield break;
    }
}
