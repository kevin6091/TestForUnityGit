using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [field : SerializeField]
    public Define.ItemType ItemType { get; set; } = Define.ItemType.END;

    [SerializeField]
    private float _boundsFactor = 1f;
    public float BoundFactor { get => _boundsFactor; }

    private void OnEnable()
    {
        Init();
    }

    private void OnDisable()
    {
        Free();
    }

    private void Init()
    {
        
    }

    private void Free()
    {

    }
}
