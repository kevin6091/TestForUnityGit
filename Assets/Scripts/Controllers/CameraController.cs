using Define;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Define.CameraMode _mode = Define.CameraMode.QuarterView_Idle;
    [SerializeField] Vector3 _delta = new Vector3(100f, 100f, 100f);
    [SerializeField] GameObject _player = null;

    public Define.CameraMode Mode { get { return _mode; } }

    Coroutine _focusHandle = null;
    Coroutine _deltaHandle = null;

    Camera _camera;
    Coroutine _coInterpolateFov;
    float _fov;
    void Start()
    {
        _camera = GetComponent<Camera>();
        if (null == _camera)
        {
            Debug.Log("Camera is Null : CameraController");
        }

        if(_player == null)
        {
            GameScene scene = Managers.Scene.CurrentScene as GameScene;
            if (scene != null)
            {
                _player = scene.GamePlayer.gameObject;
                transform.position = _player.transform.position + _delta;
                transform.LookAt(_player.transform);
            }
        }
    }

    void Update()
    {

    }

    private void LateUpdate()
    {
        //  카메라 충돌 비활성화 아이소메트릭환경에서 필요하지않음
        //if (_mode == Define.CameraMode.QuarterView)
        //{
        //    RaycastHit hit;
        //    if (Physics.Raycast(_player.transform.position, _delta, out hit, _delta.magnitude, LayerMask.GetMask("Block")))
        //    {
        //        float dist = (hit.point - _player.transform.position).magnitude * 0.8f;
        //        transform.position = _player.transform.position + _delta.normalized * dist;
        //        transform.LookAt(_player.transform);
        //    }
        //    else
        //    {
        //        transform.position = _player.transform.position + _delta;
        //        transform.LookAt(_player.transform);
        //    }
        //}
        if (_mode == Define.CameraMode.QuarterView_Idle)
        {
            transform.position = _player.transform.position + _delta;
            transform.LookAt(_player.transform);
        }
    }

    public void SetFocus(float targetSize, List<Transform> targetTransforms, float lerpTime, float restTime, float returnTime)
    {
        if (_focusHandle != null)
        {
            return;
        }

        _focusHandle = StartCoroutine(Co_FocusTarget(targetSize, targetTransforms, lerpTime, restTime, returnTime));
    }

    public IEnumerator Co_FocusTarget(float targetSize, List<Transform> targetTransforms, float lerpTime, float restTime, float returnTime)
    {
        Define.CameraMode startMode = _mode;
        _mode = Define.CameraMode.QuarterView_Focus;
        float originSize = _camera.orthographicSize;


        StartCoroutine(Co_LerpSize(targetSize, lerpTime));
        foreach (Transform targetTransform in targetTransforms)
        {
            yield return StartCoroutine(Co_LerpToTarget(targetTransform, lerpTime));
            yield return new WaitForSeconds(restTime);
        }

        StartCoroutine(Co_LerpToTarget(_player.transform, returnTime));
        yield return StartCoroutine(Co_LerpSize(originSize, returnTime));

        _mode = startMode;
        _focusHandle = null;

        yield break;
    }

    private IEnumerator Co_LerpSize(float targetSize, float time)
    {
        float originSize = _camera.orthographicSize;
        float accTime = 0f;
        float timeInv = 1f / time;

        while (true)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Clamp(accTime * timeInv, 0f, 1f);

            _camera.orthographicSize = Mathf.Lerp(originSize, targetSize, ratio);

            if (ratio >= 1f)
            {
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator Co_LerpToTarget(Transform target, float time)
    {
        Vector3 startPos = transform.position;
        Quaternion startQuat = transform.rotation;

        float accTime = 0f;
        float timeInv = 1f / time;

        while (true)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Clamp(accTime * timeInv, 0f, 1f);

            Vector3 curPos = Vector3.Lerp(startPos, target.transform.position + _delta, ratio);
            Vector3 direction = (target.transform.position - curPos).normalized;
            //  Quaternion curRotation = Quaternion.Slerp(startQuat, Quaternion.LookRotation(direction), ratio);

            transform.position = curPos;
            //  transform.rotation = curRotation;

            if (ratio >= 1f)
            {
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator Co_LerpDelta(Vector3 targetDelta, float time)
    {
        float timeInv = 1f / time;
        float accTime = 0f;

        Vector3 startDelta = _delta;

        while(true)
        {
            accTime += Time.deltaTime;

        }
    }
}
