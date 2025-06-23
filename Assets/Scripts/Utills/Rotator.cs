using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField]
    Vector3 _axis = Vector3.zero;

    [SerializeField]
    float _rotatePerSec = 0f;

    private void Start()
    {
        _axis.Normalize();
    }

    private void Update()
    {
        transform.rotation = Quaternion.AngleAxis(_rotatePerSec * Time.deltaTime, _axis) * transform.rotation;
    }
}
