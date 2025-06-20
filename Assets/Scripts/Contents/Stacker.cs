using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Stacker : MonoBehaviour
{
    private List<Stack<GameObject>> _stacks = new List<Stack<GameObject>> { new Stack<GameObject>() };
    private HashSet<Define.ItemType> _nonCountableTypes = new HashSet<Define.ItemType>();

    public enum OverflowProcType
    {
        Block,
        Discard,
    }

    public OverflowProcType OverflowProc { get; set; } = OverflowProcType.Block;

    [SerializeField]
    int _maxSize = 999;

    [SerializeField]
    float _offsetFactor = 0.9f;

    public int MaxSize { get { return _maxSize; } set { _maxSize = value; } }
    private List<Vector3> Offsets { get; set; }
    private List<Transform> Roots { get; set; }
    private int NumLine { get { return _stacks.Count; } }
    public int Count
    {
        get
        {
            int numElem = 0;

            for (int i = 0; i < NumLine; ++i)
            {
                numElem += _stacks[i].Count;
            }

            return numElem;
        }
    }
    public bool IsEmpty { get { return Count == 0; } }
    public bool IsFull
    {
        get
        {
            if (IsEmpty ||
                !IsCountable(ItemType))
            {
                return false;
            }

            return Count >= MaxSize;
        }
    }
    private int LastIndex { get { return (Count % NumLine); } }
    private int NextIndex { get { return (LastIndex + 1) % NumLine; } }

    private bool IsCountable(Define.ItemType type)
    {
        return !_nonCountableTypes.Contains(type);
    }

    private bool IsCountable(GameObject gameObject)
    {
        return IsCountable(Managers.Item.GetType(gameObject));
    }

    private Dictionary<GameObject, Coroutine> _moveCoroutinHandles = new Dictionary<GameObject, Coroutine>();
    private Dictionary<GameObject, Coroutine> _rotateCoroutinHandles = new Dictionary<GameObject, Coroutine>();

    public bool Render
    {
        set
        {
            if (value == true)
            {
                Renderer[] renderers = GetComponentsInChildren<Renderer>();
                foreach (Renderer renderer in renderers)
                {
                    renderer.enabled = true;
                }
            }

            else
            {
                Renderer[] renderers = GetComponentsInChildren<Renderer>();
                foreach (Renderer renderer in renderers)
                {
                    renderer.enabled = false;
                }
            }
        }
    }

    private Quaternion TargetRotation
    {
        get; set;
    }

    public void SetLineOffsets(List<Vector3> offsets)
    {
        if (offsets == null ||
            offsets.Count == 0)
        {
            return;
        }

        Offsets = offsets;

        GameObject[] objects = new GameObject[Count];
        for (int i = 0; i < objects.Length; ++i)
        {
            objects[i] = Pop();
        }

        _stacks = new List<Stack<GameObject>>();
        for (int i = 0; i < Offsets.Count; ++i)
        {
            _stacks.Add(new Stack<GameObject>());
        }

        for (int i = 0; i < objects.Length; ++i)
        {
            Push(objects[i]);
        }

        foreach (Transform root in Roots)
        {
            GameObject.Destroy(root.gameObject);
        }
        Roots.Clear();
        for (int i = 0; i < Offsets.Count; ++i)
        {
            Transform root = new GameObject { name = $"Root{i + 1}" }.transform;
            root.parent = transform;
            root.localPosition = Offsets[i];
            root.localScale = Vector3.one;
            Roots.Add(root);
        }

        for (int i = 0; i < objects.Length; ++i)
        {
            if (objects[i] == null)
            {
                Debug.Log("Set Stack Error : null object");
            }
        }
    }

    private GameObject PeekNextIndex()
    {
        if (_stacks[NextIndex].Count == 0)
        {
            return null;
        }

        return _stacks[NextIndex].Peek();
    }

    private GameObject PopLastStack()
    {
        if (IsEmpty)
        {
            Debug.Log("Stacker Empty Pop Failed");
            return null;
        }

        return _stacks[LastIndex].Pop();
    }

    private void PushNextStack(GameObject gameObject)
    {
        _stacks[NextIndex].Push(gameObject);

        if (Count == 1)
        {
            Bounds bounds = Managers.Item.GetWorldBounds(gameObject);

            Vector3 dir = bounds.max - bounds.min;
            dir.x = 0f;
            dir.z = 0f;

            _offsetFromParent = dir;
        }
    }

    private Stack<GameObject> CurLine()
    {
        int minElem = MaxSize;
        Stack<GameObject> minStack = null;

        foreach (Stack<GameObject> stack in _stacks)
        {
            if (minElem > minStack.Count)
            {
                minElem = minStack.Count;
                minStack = stack;
            }
        }

        return minStack;
    }

    private Stack<GameObject> PreLine()
    {
        int minElem = MaxSize;
        Stack<GameObject> minStack = null;

        foreach (Stack<GameObject> stack in _stacks)
        {
            if (minElem > minStack.Count)
            {
                minElem = minStack.Count;
                minStack = stack;
            }
        }

        return minStack;
    }

    /* Local Space Offsets */
    [SerializeField]
    private Vector3 _offsetFromParent = Vector3.zero;

    public Transform LeftHandSocket { get; private set; } = null;
    public Transform RightHandSocket { get; private set; } = null;
    public Define.ItemType ItemType { get; private set; } = Define.ItemType.END;

    public Action popEvent;
    public Action pushEvent;
    public Action emptyEvent;
    public Action fullEvent;

    //  time == 물건을 하나씩 빼서 전달하는 시간
    public void TransferOtherStacker(Stacker other, float time)
    {
        StartCoroutine(Co_TransferAll(other, time));
    }

    private void Awake()
    {
        for (int i = 0; i < transform.childCount; ++i)
        {
            if (transform.GetChild(i).name == "LeftHandSocket")
            {
                LeftHandSocket = transform.GetChild(i);
            }
            else if (transform.GetChild(i).name == "RightHandSocket")
            {
                RightHandSocket = transform.GetChild(i);
            }
        }

        Offsets = new List<Vector3> { Vector3.zero };
        Roots =  new List<Transform>();

        Transform root = new GameObject { name = "Root" }.transform;
        root.parent = transform;
        root.localPosition = Vector3.zero;
        Roots.Add(root);

        _nonCountableTypes.Add(Define.ItemType.Trash);
        _nonCountableTypes.Add(Define.ItemType.Wood);
        _nonCountableTypes.Add(Define.ItemType.Money);
    }

    private void Start()
    {
        _offsetFromParent.y = 0.1f;
    }

    public bool Push(GameObject gameObject)
    {
        const float lerpTime = 0.2f;

        if (null == gameObject)
        {
            return false;
        }

        Define.ItemType newItemType = Managers.Item.GetType(gameObject);
        if (!IsEmpty &&
            newItemType != ItemType)
        {
            return false;
        }

        if (IsFull)
        {
            if (OverflowProc == OverflowProcType.Discard)
            {
                SetParentObject(gameObject);
                gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                StartCoroutine(Co_MoveToStackingPosition(gameObject, lerpTime));
                Item.Destroy(gameObject, lerpTime);

                return true;
            }

            else if (OverflowProc == OverflowProcType.Discard)
            {
                return false;
            }
        }

        ItemType = newItemType;

        SetParentObject(gameObject);

        gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
        Coroutine moveCoroutine = StartCoroutine(Co_MoveToStackingPosition(gameObject, lerpTime));
        if (moveCoroutine != null)
        {
            _moveCoroutinHandles.Add(gameObject, moveCoroutine);
        }

        Coroutine rotationCoroutine = StartCoroutine(Co_LocalRotation(gameObject, lerpTime, Quaternion.identity));
        if (rotationCoroutine != null)
        {
            _rotateCoroutinHandles.Add(gameObject, rotationCoroutine);
        }

        PushNextStack(gameObject);
        pushEvent?.Invoke();

        if (IsFull)
        {
            fullEvent?.Invoke();
        }

        return true;
    }

    public GameObject Pop(Transform parent = null)
    {
        if (IsEmpty)
        {
            return null;
        }

        GameObject gameObject = PopLastStack();
        popEvent?.Invoke();
        gameObject.transform.parent = parent;

        if (_moveCoroutinHandles.TryGetValue(gameObject, out Coroutine moveCoroutine) == true)
        {
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
            }

            _moveCoroutinHandles.Remove(gameObject);
        }

        if (_rotateCoroutinHandles.TryGetValue(gameObject, out Coroutine rotationCoroutine) == true)
        {
            if (rotationCoroutine != null)
            {
                StopCoroutine(rotationCoroutine);
            }

            _rotateCoroutinHandles.Remove(gameObject);
        }

        if (IsEmpty)
        {
            emptyEvent?.Invoke();
        }

        return gameObject;
    }

    private Quaternion ComputeTargetRotationLean(int idx, Quaternion lastRotation)
    {
        Quaternion resultRotation = Quaternion.identity;

        return resultRotation;
    }

    private void SetParentObject(GameObject gameObject)
    {
        GameObject parentObject = PeekNextIndex();
        Transform parent = null;
        if (null == parentObject)
        {
            parent = Roots[NextIndex];
        }
        else
        {
            parent = parentObject.transform;
        }

        gameObject.transform.SetParent(parent);
    }

    public void Lean(Quaternion targetRotation, float time, float waitTime)
    {
        StartCoroutine(Co_Lean(targetRotation, time, waitTime));
    }

    public IEnumerator Co_Lean(Quaternion targetRotation, float time, float waitTime)
    {
        if (0f < waitTime)
        {
            yield return new WaitForSeconds(waitTime);
        }

        Quaternion preRoatation = Quaternion.identity;
        Quaternion curTargetRotation = Quaternion.identity;

        float baseUnit = 30;

        for (int i = 0; i < NumLine; ++i)
        {
            GameObject[] curObjects = _stacks[i].ToArray();
            curObjects = curObjects.Reverse().ToArray();

            for (int j = 0; j < curObjects.Length; ++j)
            {
                GameObject curObject = curObjects[j];

                if (_rotateCoroutinHandles.TryGetValue(curObject, out Coroutine oldHandle) == true)
                {
                    if (oldHandle != null)
                    {
                        StopCoroutine(oldHandle);
                    }

                    _rotateCoroutinHandles.Remove(curObject);
                }

                float ratio = Mathf.Pow(((j + 1) / (float)baseUnit), 1f);
                ratio = ratio / Mathf.Ceil(((j + 1) / (float)baseUnit));

                if (j % baseUnit == 0)
                {
                    curTargetRotation = targetRotation * curTargetRotation;
                }

                Quaternion curLerpedRotation = Quaternion.Slerp(Quaternion.identity, curTargetRotation, ratio);
                Quaternion curTargetLocalRotation = Quaternion.Inverse(preRoatation) * curLerpedRotation;

                preRoatation = curLerpedRotation;

                Coroutine rotationCoroutine = StartCoroutine(Co_LocalRotation(curObject, time, curTargetLocalRotation));
                _rotateCoroutinHandles[curObject] = rotationCoroutine;
            }
        }
    }

    private IEnumerator Co_LocalRotation(GameObject gameObject, float time, Quaternion targetRotation)
    {
        float accTime = 0f;
        float maxTime = time;

        Quaternion startRotation = gameObject.transform.localRotation;

        while (gameObject != null)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime / maxTime, 1f);

            gameObject.transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, ratio);

            if (ratio >= 1f - Mathf.Epsilon)
            {
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator Co_Rotation(GameObject gameObject, float time, Quaternion targetRotation)
    {
        float accTime = 0f;
        float maxTime = time;

        Quaternion startRotation = gameObject.transform.rotation;

        while (gameObject != null)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime / maxTime, 1f);

            gameObject.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, ratio);

            if (ratio >= 1f - Mathf.Epsilon)
            {
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator Co_MoveToStackingPosition(GameObject gameObject, float time)
    {
        float accTime = 0f;
        float maxTime = time;

        Vector3 startPos = gameObject.transform.position;
        Vector3 additionalForce = new Vector3(0f, 2f, 0);

        while (gameObject != null)
        {
            accTime += Time.deltaTime;
            float ratio = Mathf.Min(accTime / maxTime, 1f);

            Vector3 curAdditonalForce = additionalForce * Mathf.Sin(ratio * Mathf.Deg2Rad * 180f);
            Vector3 parentPos = gameObject.transform.parent.position;

            if (gameObject.transform.parent.name.Contains("Root") == true)
            {
                Vector3 targetPos = parentPos + curAdditonalForce;
                gameObject.transform.position = Vector3.Lerp(startPos, targetPos, ratio);
            }

            else
            {
                Vector3 targetPos = parentPos + gameObject.transform.parent.TransformDirection(_offsetFromParent) + curAdditonalForce;
                gameObject.transform.position = Vector3.Lerp(startPos, targetPos, ratio);
            }

            if (ratio >= 1f - Mathf.Epsilon)
            {
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator Co_TransferAll(Stacker other, float time, Func<bool> func = null)
    {
        while (other.MaxSize > other.Count &&
            !IsEmpty)
        {
            if (func != null &&
                !func())
            {
                yield break;
            }

            GameObject popObject = Pop();
            if (other.Push(popObject) == false)
            {
                Push(popObject);
                yield break;
            }

            yield return new WaitForSeconds(time);
        }

        yield break;
    }

    public bool Transfer(Stacker other)
    {
        if (IsFull ||
            other.IsEmpty)
        {
            return false;
        }

        if (!IsEmpty &&
            ItemType != other.ItemType)
        {
            return false;
        }

        return Push(other.Pop());
    }

    //  Todo : Player의 경우에만 충돌로인한 오브젝트와의 협업이 이루어져야함
    //float lastPop = 0f;
    //private void OnTriggerStay(Collider other)
    //{
    //    if (other.tag == "Table")
    //    {
    //        if (lastPop + 0.1f >= Time.time)
    //            return;
    //        other.gameObject.GetComponent<Stacker>().Push(Pop());
    //        lastPop = Time.time;
    //    }
    //}
}
