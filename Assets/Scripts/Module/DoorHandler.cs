using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class DoorHandler : MonoBehaviour
{
    [SerializeField]
    private InteractCollider _interactCollider = null;

    private Coroutine _animCoroutineHandle = null;

    private int _refCnt = 0;

    public void Start()
    {
        Init();
    }

    public void Init()
    { 

        if(_interactCollider == null)
        {
            Debug.Log($"Setup InteractCollider : DoorController {gameObject.name}");
            return;
        }

        _interactCollider.TriggerEnterEvents -= OnTriggerEnter;
        _interactCollider.TriggerExitEvents -= OnTriggerExit;

        _interactCollider.TriggerEnterEvents += OnTriggerEnter;
        _interactCollider.TriggerExitEvents += OnTriggerExit;
    }

    private void OnTriggerEnter(Collider other)
    {
        ++_refCnt;

        if(_refCnt == 1)
        {
            Open(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        --_refCnt;

        if (_refCnt == 0)
        {
            Close();
        }
    }

    private bool IsFront(GameObject target)
    {
        Vector3 right = transform.right;
        Vector3 dirToTarget = (target.transform.position - transform.position).normalized;

        float dot = Vector3.Dot(right, dirToTarget);

        return dot >= 0f;
    }

    private void Open(GameObject opener)
    {
        Vector3 axis = Vector3.up;

        if(IsFront(opener))
        {
            axis *= -1f;
        }

        Quaternion startLocalRotation = transform.localRotation;
        Quaternion targetLocalRotation = Quaternion.AngleAxis(90f, axis);

        if(_animCoroutineHandle != null)
        {
            StopCoroutine(_animCoroutineHandle);
            _animCoroutineHandle = null;
        }

        _animCoroutineHandle = StartCoroutine(Util.Co_SlrpLocalRotation(gameObject, startLocalRotation, targetLocalRotation, 0.5f));
    }

    private void Close()
    {
        Quaternion startLocalRotation = transform.localRotation;
        Quaternion targetLocalRotation = Quaternion.identity;

        if (_animCoroutineHandle != null)
        {
            StopCoroutine(_animCoroutineHandle);
            _animCoroutineHandle = null;
        }

        _animCoroutineHandle = StartCoroutine(Util.Co_SlrpLocalRotation(gameObject, startLocalRotation, targetLocalRotation, 0.5f));
    }
}
