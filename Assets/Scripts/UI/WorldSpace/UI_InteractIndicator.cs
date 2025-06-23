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
    Vector3 _localScaleCache;
    const float scaleLerpTime = 0.2f;

    enum Images
    {
        Images,
    }

    private void Awake()
    {
        Bind<Image>(typeof(Images));
    }

    public override void Init()
    {
        Image image = Get<Image>((int)Images.Images);
        if(image)
        {
            image.material.color = _colorNonInteract;
        }

        _localScaleCache = transform.localScale;
    }

    private void OnInteractEnter()
    {
        Image image = Get<Image>((int)Images.Images);
        if (image)
        {
            image.material.color = _colorInteract;
        }

        if(_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }

        _scaleCoroutine = StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, _localScaleCache * _interactScaleFactor, scaleLerpTime));
    }

    private void OnInteractExit()
    {
        Image image = Get<Image>((int)Images.Images);
        if (image)
        {
            image.material.color = _colorInteract;
        }

        if (_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }

        _scaleCoroutine = StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, _localScaleCache, scaleLerpTime));
    }
}
