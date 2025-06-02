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

    public GameObject Target { get; set; } = null;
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

        LookTargetOnScreenSpace();
    }

    private void LookTargetOnScreenSpace()
    {
        if(Target == null)
        {
            return;
        }

        Vector3 screenCenterPos = new Vector3(Screen.width / 2, Screen.height / 2, 0f);

        Vector3 targetPos = Target.transform.position;
        Vector3 targetScreenPos = Camera.main.WorldToScreenPoint(targetPos);
        targetScreenPos.z = 0f;

        Vector3 dirToTarget = (targetScreenPos - screenCenterPos).normalized;
        Vector3 originLook = Vector3.left;

        float dot = Vector3.Dot(dirToTarget, originLook);
        float deltaAngle = Mathf.Acos(dot);
        Vector3 axis = Vector3.Cross(originLook, dirToTarget).normalized;

        transform.rotation = Quaternion.AngleAxis(deltaAngle * Mathf.Rad2Deg, axis);
    }

    private void OnEnable()
    {
        StartCoroutine(Co_FadeinImage((int)Images.ArrowIcon, 0.2f));
    }
}