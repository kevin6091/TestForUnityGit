using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PackageController : MonoBehaviour
{
    public List<GameObject> Targets { get; set; } = new List<GameObject>();
    [field: SerializeField] public int TargetCount { get; set; } = 0;
    Animator Anim { get; set; } = null;

    private void OnEnable()
    {
        transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        StartCoroutine(Co_EnableRoutine());
    }

    void Start()
    {
        for(int i = 0; i < TargetCount; i++)
        {
            Targets.Add(Util.FindChild(gameObject, $"Target_{i}", false));
        }

        Anim = GetComponent<Animator>();
    }

    public void StartAnimation()
    {
        Anim.PlayInFixedTime("CLOSING");
    }

    IEnumerator Co_EnableRoutine()
    {
        while (true)
        {
            transform.localScale *= 1.1f;
            if(transform.localScale.x >= 1.0f)
            {
                transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
                yield break;
            }    

            yield return null;
        }
    }
}
