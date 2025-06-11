using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class ItemManager : BaseManager
{
    Dictionary<GameObject, Item> Items { get; set; } = new Dictionary<GameObject, Item>();
    private Dictionary<Define.ItemType, Bounds> _bounds { get; set; } = new Dictionary<Define.ItemType, Bounds>();

    public override void Init()
    {
    }
    public override void Clear()
    {
        Items.Clear();
        _bounds.Clear();
    }

    public Define.ItemType GetType(GameObject itemObject)
    {
        Item item = GetItem(itemObject);
        if (item == null)
        {
            return Define.ItemType.END;
        }

        return item.ItemType;
    }

    //  Return Local Bounds
    public Bounds GetLocalBounds(Define.ItemType type)
    {
        if(_bounds.TryGetValue(type, out Bounds bounds) == false)
        {
            Debug.Log("Bounds not included : ItemManager");
            return new Bounds();
        }

        return bounds;
    }

    //  Return Local Bounds
    public Bounds GetLocalBounds(GameObject itemObject)
    {
        return GetLocalBounds(GetType(itemObject));
    }

    //  Return World Bounds
    public Bounds GetWorldBounds(GameObject itemObject)
    {
        Bounds localBounds = GetLocalBounds(GetType(itemObject));

        Vector3 worldMin = itemObject.transform.TransformPoint(localBounds.min);
        Vector3 worldMax = itemObject.transform.TransformPoint(localBounds.max);

        Bounds worldBounds = new Bounds();
        worldBounds.SetMinMax(worldMin, worldMax);

        return worldBounds;
    }

    public Item GetItem(GameObject itemObject)
    {
        if (itemObject == null ||
            Items.TryGetValue(itemObject, out Item item) == false)
        {
            return null;
        }

        return item;
    }

    public Item Create(Define.ItemType type)
    {
        GameObject gameObject = Managers.Resource.Instantiate($"Items/{type.ToString()}");
        Item item = null;

        if (gameObject != null)
        {
            item = gameObject.GetComponent<Item>();
        }

        if (_bounds.TryGetValue(type, out Bounds bounds) == false)
        {
            AddBounds(gameObject, type);
        }

        if (item != null)
        {
            item.ItemType = type;
            Items.Add(gameObject, item);
            return item;
        }
        else
        {
            Debug.Log($"{type.ToString()} Item Prefab Unequipped Item Component");
        }

        Debug.Log($"Failed To Created Item {type.ToString()}");

        return null;
    }

    public bool Destoy(GameObject itemObject, float time = 0f)
    {
        if (Items.ContainsKey(itemObject) == false)
        {
            return false;
        }
        Item item = itemObject.GetComponent<Item>();
        if (item == null)
        {
            return false;
        }

        item.StartCoroutine(Co_Remove(itemObject, time));   

        return true;
    }

    private IEnumerator Co_Remove(GameObject gameObject, float time = 0f)
    {
        yield return new WaitForSeconds(time);

        Items.Remove(gameObject);
        Managers.Resource.Destroy(gameObject, time);
    }

    private void AddBounds(GameObject gameObject, Define.ItemType type)
    {
        MeshRenderer[] renderers = gameObject.transform.GetComponentsInChildren<MeshRenderer>();
        Bounds combindWorldBounds = new Bounds();
        foreach (MeshRenderer renderer in renderers)
        {
            Bounds curBounds = renderer.bounds;
            combindWorldBounds.Encapsulate(curBounds);
        }

        Vector3 localMin = gameObject.transform.InverseTransformPoint(combindWorldBounds.min);
        Vector3 localMax = gameObject.transform.InverseTransformPoint(combindWorldBounds.max);

        Bounds localBounds = new Bounds();
        localBounds.SetMinMax(localMin, localMax);

        _bounds.Add(type, localBounds);
    }
}
