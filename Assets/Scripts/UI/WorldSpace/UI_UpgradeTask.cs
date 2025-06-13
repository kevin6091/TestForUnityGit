using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_UpgradeTask : UI_World
{
    enum TMPs
    {
        CostText,
    }

    enum Images
    {
        Icon,
        Frame,
        Background,
        Fill,
    }

    private Coroutine _sizeCoroutine = null;
    private Vector3 _originScale = Vector3.zero;

    [SerializeField]
    private float _interactScale = 1.3f;

    private const float lerpTime = 0.2f;

    public int RemainCost
    {
        get { return int.Parse(GetTMP((int)TMPs.CostText).text); }
        set
        {
            float result = (float)value;
            int devideTimes = 0;
            while (result >= 1000)
            {
                result *= 0.001f;
                ++devideTimes;
            }

            string text = result.ToString();

            if (devideTimes == 1)
            {
                text += "K";
            }

            else if (devideTimes == 2)
            {
                text += "M";
            }

            GetTMP((int)TMPs.CostText).text = text;
        }
    }

    public Sprite Icon
    {
        get { return GetImage((int)Images.Icon).sprite; }
        set
        {
            GetImage((int)Images.Icon).sprite = value;
        }
    }

    float _lastScaleBeginTime = 0f;

    public void Awake()
    {
        Bind<TextMeshProUGUI>(typeof(TMPs));
        Bind<Image>(typeof(Images));

        RemainCost = 0;

        //  fill √ ±‚»≠
        Image fillImage = GetImage((int)Images.Fill);
        fillImage.fillAmount = 0f;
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

        upgradeTask.Progress.OnChangedHandler -= OnProgressChanged;
        upgradeTask.Progress.OnCompleteHandler -= OnProgressComplete;
        upgradeTask.Progress.OnChangedHandler += OnProgressChanged;
        upgradeTask.Progress.OnCompleteHandler += OnProgressComplete;


        upgradeTask.InteractCollider.TriggerEnterEvents -= OnTriggerEnter;
        upgradeTask.InteractCollider.TriggerExitEvents -= OnTriggerExit;
        upgradeTask.InteractCollider.TriggerEnterEvents += OnTriggerEnter;
        upgradeTask.InteractCollider.TriggerExitEvents += OnTriggerExit;

        _originScale = transform.localScale;

        transform.localPosition = transform.localPosition + Vector3.up * 0.1f;
    }

    private void Update()
    {
        transform.rotation = Quaternion.LookRotation(Vector3.down); 
        //  transform.rotation = Quaternion.AngleAxis(-180f, Vector3.up) * transform.rotation; 
    }

    private void OnEnable()         
    {
        StartCoroutine(Co_FadeinImage((int)Images.Icon, 0.2f));
    }

    private void OnTriggerEnter(Collider collider)
    {
        if(_sizeCoroutine != null)
        {
            StopCoroutine(_sizeCoroutine);
            _sizeCoroutine = null;
        }

        _sizeCoroutine = StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, _originScale * _interactScale, lerpTime));
    }

    private void OnTriggerExit(Collider collider)
    {
        if (_sizeCoroutine != null)
        {
            StopCoroutine(_sizeCoroutine);
            _sizeCoroutine = null;
        }

        _sizeCoroutine = StartCoroutine(Util.Co_LerpLocalScale(gameObject, transform.localScale, _originScale, lerpTime));
    }

    private void OnProgressChanged(Progress progress)
    {
        Image fillImage = GetImage((int)Images.Fill);
        fillImage.fillAmount = progress.ProgressRatio;

        TextMeshProUGUI valueText = GetTMP((int)TMPs.CostText);
        valueText.text = $"{progress.MaxProgress - progress.CurProgress}$";            
    }

    private void OnProgressComplete(Progress progress)
    {
        StartCoroutine(Util.Co_LerpLocalScaleSin(gameObject, transform.localScale, transform.localScale * 1.3f, Vector3.zero, lerpTime));
        Managers.Resource.Destroy(transform.parent.gameObject, lerpTime);
    }
}
