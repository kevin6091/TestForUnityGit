using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UI_InteractIndicator : UI_World
{
    [SerializeField]
    Color _colorInteract = Color.green;
    [SerializeField]
    Color _colorNonInteract = Color.white;
    [SerializeField]
    float _interactScaleFactor = 1f;

    Coroutine _scaleCoroutine = null;
    Vector3 _localScaleOrigin;
    const float scaleLerpTime = 0.2f;

    [SerializeField]
    InteractCollider _interactCollider = null;

    [SerializeField]
    ObjectHolder _objectHolder = null;

    enum Images
    {
        Image,
    }

    private void Awake()
    {
        Bind<Image>(typeof(Images));

        Image image = GetImage((int)Images.Image);
        image.material = new Material(image.material);
    }

    public override void Init()
    {
        Image image = GetImage((int)Images.Image);
        if(image)
        {
            image.material.color = _colorNonInteract;
        }

        _localScaleOrigin = transform.localScale;

        if(_objectHolder)
        {
            _objectHolder.EnterEvents -= OnInteractEnter;
            _objectHolder.EnterEvents += OnInteractEnter;

            _objectHolder.LeaveEvents -= OnInteractExit;
            _objectHolder.LeaveEvents += OnInteractExit;
        }

        if(_interactCollider)
        {
            _interactCollider.TriggerEnterEvents -= OnInteractEnter;
            _interactCollider.TriggerEnterEvents += OnInteractEnter;

            _interactCollider.TriggerExitEvents -= OnInteractExit;
            _interactCollider.TriggerExitEvents += OnInteractExit;
        }
    }

    private void OnInteractEnter(Collider other)
    {
        OnInteractEnter();
    }

    private void OnInteractExit(Collider other)
    {
        OnInteractExit();
    }

    private void OnInteractEnter()
    {
        Image image = Get<Image>((int)Images.Image);
        if (image)
        {
            image.material.color = _colorInteract;
        }

        if(_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }

        _scaleCoroutine = StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, _localScaleOrigin * _interactScaleFactor, scaleLerpTime));
    }

    private void OnInteractExit()
    {
        Image image = Get<Image>((int)Images.Image);
        if (image)
        {
            image.material.color = _colorNonInteract;
        }

        if (_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }

        _scaleCoroutine = StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, _localScaleOrigin, scaleLerpTime));
    }
}
