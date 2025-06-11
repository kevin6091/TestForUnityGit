using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeUIHandler : MonoBehaviour
{
    [SerializeField]
    private InteractCollider _interactCollider = null;

    private void Start()
    {
        Init();
    }

    public void Init()
    {

        if (_interactCollider == null)
        {
            Debug.Log($"Setup InteractCollider : UpgradeUIHandler {gameObject.name}");
            return;
        }

        _interactCollider.TriggerEnterEvents -= OnTriggerEnter;
        _interactCollider.TriggerExitEvents -= OnTriggerExit;

        _interactCollider.TriggerEnterEvents += OnTriggerEnter;
        _interactCollider.TriggerExitEvents += OnTriggerExit;
    }
    private void OnTriggerEnter(Collider other)
    {
        Managers.UI.ShowPopupUI<UI_Popup_HR>();
    }

    private void OnTriggerExit(Collider other)
    {
        Managers.UI.ClosePopupUI();
    }
}
