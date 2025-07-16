using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Indicator : UI_Base
{
    enum Images
    {
        ArrowIcon,
    }

    [SerializeField]
    float _maxAlpha = 0.75f;

    public float HideRange { get; set; } = 4f;
    public GameObject Target { get; set; } = null;
    bool _isHide = false;
    public bool isHide
    {
        get { return _isHide; }
        set
        {
            if (value != _isHide)
            {
                _isHide = value;
                if (_isHide == true)
                {
                    StartCoroutine(Co_FadeoutImage((int)Images.ArrowIcon, 0.2f));
                }
                else
                {
                    StartCoroutine(Co_FadeinImage((int)Images.ArrowIcon, 0.2f, _maxAlpha));
                }
            }
        }
    }
    public Color Color
    {
        get
        {
            Image image = GetImage((int)Images.ArrowIcon);
            return image.color;
        }

        set
        {
            Image image = GetImage((int)Images.ArrowIcon);
            value.a = image.color.a;
            image.color = value;
        }
    }

    private void Awake()
    {
        Bind<Image>(typeof(Images));
        gameObject.SetActive(false);
    }

    public override void Init()
    {
        Image arrowIcon = GetImage((int)Images.ArrowIcon);
        Color color = arrowIcon.color;
        color.a = _maxAlpha;
        arrowIcon.color = color;

        isHide = false;
    }

    private void Update()
    {
        if (Target == null)
        {
            gameObject.SetActive(false);
            return;
        }
    }

    private void LateUpdate()
    {
        LookTargetOnScreenSpace();
    }

    private void LookTargetOnScreenSpace()
    {
        if (Target == null)
        {
            return;
        }

        GameObject playerObject = (Managers.Scene.CurrentScene as GameScene).GamePlayer.gameObject;
        Vector3 startPos = playerObject.transform.position;
        Vector3 startScreenPos = Camera.main.WorldToScreenPoint(startPos);

        //  Vector3 screenCenterPos = new Vector3(Screen.width / 2, Screen.height / 2, 0f);

        Vector3 targetPos = Target.transform.position;
        Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(targetPos);
        targetScreenPos.z = 0f;

        Vector3 dirToTarget = (targetScreenPos - startScreenPos);
        Vector3 originLook = Vector3.left;

        float worldDist = (startPos - targetPos).magnitude;

        if (worldDist < HideRange)
        {
            isHide = true;
        }
        else
        {
            isHide = false;
        }

        dirToTarget = dirToTarget.normalized;

        float dot = Vector3.Dot(dirToTarget, originLook);
        float deltaAngle = Mathf.Acos(dot);
        Vector3 axis = Vector3.Cross(originLook, dirToTarget).normalized;

        transform.position = startScreenPos;
        transform.rotation = Quaternion.AngleAxis(deltaAngle * Mathf.Rad2Deg, axis);
    }

    private void OnEnable()
    {
        StartCoroutine(Co_FadeinImage((int)Images.ArrowIcon, 0.2f));
    }
}