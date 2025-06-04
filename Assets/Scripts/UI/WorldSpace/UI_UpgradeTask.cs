using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_UpgradeTask : UI_World
{
    enum Texts
    {
        RemainMoneyText,
    }

    enum Images
    {
        FillMask,
        MoneyIcon,
        Frame,
        BackGround,
        ProgressMask,
    }

    float _lastScaleBeginTime = 0f;

    public void Awake()
    {
        Bind<Text>(typeof(Texts));
        Bind<Image>(typeof(Images));
    }


    public override void Init()
    {
        if(transform.parent == null)
        {
            Debug.Log("UI_UpgradeTask is not Child in UpgradeTask");
        }

        UpgradeTask upgradeTask = transform.parent.GetComponent<UpgradeTask>();

        if(upgradeTask == null)
        {
            Debug.Log("UI_UpgradeTask is not Child in UpgradeTask");
        }

        upgradeTask.Progress.ProgressChangedEvents -= OnProgressChanged;
        upgradeTask.Progress.ProgressChangedEvents += OnProgressChanged;

        upgradeTask.Progress.ProgressCompleteEvents -= OnProgressComplete;
        upgradeTask.Progress.ProgressCompleteEvents += OnProgressComplete;

        transform.localPosition = transform.localPosition + Vector3.up * 0.1f;
    }

    private void Update()
    {
        transform.rotation = Quaternion.LookRotation(Vector3.down); 
        transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * transform.rotation; 
    }

    private void OnEnable()
    {
        StartCoroutine(Co_FadeinImage((int)Images.MoneyIcon, 0.2f));
        StartCoroutine(Co_FadeinImage((int)Images.BackGround, 0.2f));
    }

    private void OnProgressChanged(Progress progress)
    {
        Image maskImage = GetImage((int)Images.ProgressMask);
        maskImage.fillAmount = progress.ProgressRatio;

        Text valueText = GetText((int)Texts.RemainMoneyText);
        valueText.text = $"{progress.MaxProgress - progress.CurProgress}$";            

        if (_lastScaleBeginTime + 0.1f <= Time.time)
        {
            _lastScaleBeginTime = Time.time;
            StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, transform.localScale, transform.localScale * 1.1f, transform.localScale, 0.1f));
        }
    }

    private void OnProgressComplete(Progress progress)
    {
        StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, transform.localScale, transform.localScale * 1.3f, Vector3.zero, 0.5f));
        Managers.Resource.Destroy(transform.parent.gameObject, 0.5f);
    }
}
