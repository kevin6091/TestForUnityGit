using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : BaseManager
{
    List<GameObject> _characters = new List<GameObject>();

    public override void Init()
    {
        base.Init();

        _characters = new List<GameObject>(Resources.LoadAll<GameObject>("Prefabs/Characters"));
    }

    public bool AddCharacter(GameObject gameObject, int idx)
    {
        return AddCharacter(gameObject, idx, Vector3.zero);
    }

    public bool AddCharacter(GameObject gameObject, int idx, Vector3 startLocalPos)
    {
        if (gameObject == null)
        {
            return false;
        }

        GameObject characterObject = Instantiate(idx);
        characterObject.transform.SetParent(gameObject.transform);
        characterObject.transform.localPosition = startLocalPos;
        characterObject.name = "Model";

        gameObject.GetComponent<Animator>().Rebind();

        return true;
    }

    public GameObject Instantiate(int idx)
    {
        if (_characters.Count <= idx)
        {
            return null;
        }

        GameObject originObject = _characters[idx];
        return GameObject.Instantiate(originObject);
    }

    public override void Clear()
    {
        base.Clear();

        _characters.Clear();
    }
}
