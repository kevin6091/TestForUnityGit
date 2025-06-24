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

    public float HideRange { get; set; } = 500f;
    public GameObject Target { get; set; } = null;
    bool _isHide = false;
    public bool IsHide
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
                    StartCoroutine(Co_FadeinImage((int)Images.ArrowIcon, 0.2f));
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

        if (dirToTarget.magnitude < HideRange)
        {
            IsHide = true;
        }
        else
        {
            IsHide = false;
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