using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeTask : MonoBehaviour
{
    public InteractCollider InteractCollider { get; private set; } = null;

    [SerializeField]
    Progress _progress = null;

    public Progress Progress 
    { 
        get 
        { 
            if (_progress == null) 
                _progress = transform.GetOrAddComponent<Progress>(); 
            return _progress; 
        } 
        
        set
        {
            _progress = value;
        }
    }

    public UI_UpgradeTask UI { get; private set; } = null;

    public Needs Needs { get; set; } = null;

    private void Awake()
    {
        InteractCollider = GetComponentInChildren<InteractCollider>();
        Progress = gameObject.GetOrAddComponent<Progress>();

        InteractCollider.TriggerEnterEvents -= OnTriggerEnter;
        InteractCollider.TriggerStayEvents -= OnTriggerStay;
        InteractCollider.TriggerExitEvents -= OnTriggerExit;

        InteractCollider.TriggerEnterEvents += OnTriggerEnter;
        InteractCollider.TriggerStayEvents += OnTriggerStay;
        InteractCollider.TriggerExitEvents += OnTriggerExit;

        UI = gameObject.GetComponentInChildren<UI_UpgradeTask>();        
    }

    private void Start()
    {
        if(Needs != null)
        {
            switch(Needs.NeedType)
            {
                case Define.ItemType.Wood:
                    UI.Icon = Managers.Resource.Load<Sprite>("Sprites/Icon/Wood");
                    break;
            }
        }

        UI.RemainCost = (int)(Progress.MaxProgress - Progress.CurProgress);


        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        if (scene)
        {
            scene.SceneUI.AddUpgradeIndicator(gameObject);
        }

        Progress.OnCompleteHandler -= OnCompleteProgress;
        Progress.OnCompleteHandler += OnCompleteProgress;
    }

    private void OnCompleteProgress(Progress progress)
    {
        GameScene scene = Managers.Scene.CurrentScene as GameScene;
        if (scene)
        {
            scene.SceneUI.RemoveUpgradeIndicator(gameObject);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {

    }

    private void OnTriggerStay(Collider collision)
    {
        if (collision.tag == "Player")
        {
            Progress.Process();

            UI.RemainCost = (int)(Progress.MaxProgress - Progress.CurProgress);
        }
    }

    private void OnTriggerExit(Collider collision)
    {

    }


}
