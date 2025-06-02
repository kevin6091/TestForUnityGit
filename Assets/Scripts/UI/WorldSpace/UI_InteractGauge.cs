using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_InteractGauge : UI_World
{
    float _ratio = 0f;
    public float Ratio 
    {
        get { return _ratio; } 
        set
        {
            _ratio = value;
            Image fillMaskImage = GetImage((int)Images.FillMask);
            fillMaskImage.fillAmount = _ratio;
        }
    }

    enum Images
    {
        Mask,
        BackGround,
        FillMask,
        Frame,
        Icon,
    }

    public void Awake()
    {
        Bind<Image>(typeof(Images));
    }

    public override void Init()
    {

    }

    private void Update()
    {
        Transform parent = transform.parent;
        transform.position = parent.position + Vector3.up * 2f;
        Billboard();
    }

    private void OnEnable()
    {
        Enter();
    }

    //private IEnumerator RingingAnimation()
    //{

    //}

    private void Enter()
    {
        StartCoroutine(Util.Co_LerpLocalScaleSin(this.gameObject, Vector3.zero, transform.localScale * 1.2f, transform.localScale, 0.5f));
    }

    public void Destroy()
    {
        StartCoroutine(Util.Co_LerpLocalScale(this.gameObject, transform.localScale, Vector3.zero, 0.2f));
        Managers.Resource.Destroy(gameObject, 0.2f);
    }
}
