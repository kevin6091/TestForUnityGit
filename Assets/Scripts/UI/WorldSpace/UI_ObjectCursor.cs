using UnityEngine;
using UnityEngine.UI;

public class UI_ObjectCursor : UI_World
{
    [SerializeField]
    Vector3 _jumpForce = Vector3.zero;

    [SerializeField]
    float _lerpTime = 0.5f;

    [SerializeField]
    float _scaleFactorY = 0.5f;

    enum Images
    {
        Image,
    }

    private void Awake()
    {
        Bind<Image>(typeof(Images));
    }

    public override void Init()
    {
        Vector3 startPos = transform.localPosition;
        Vector3 topPos = startPos + _jumpForce;
        Vector3 targetPos = startPos;

        Vector3 startScale = transform.localScale;
        Vector3 topScale = startScale;
        topScale.y *= _scaleFactorY;
        Vector3 targetScale = startScale;

        StartCoroutine(Util.Co_LerpLocalPosSin(gameObject, startPos, topPos, targetPos, _lerpTime, true));
        StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, startScale, topScale, targetScale, _lerpTime, true));
    }

    private void Update()
    {
        //  Billboard();
        BilldboardY();
    }
}
