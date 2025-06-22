using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class ItemManager : BaseManager
{
    Dictionary<GameObject, Item> Items { get; set; } = new Dictionary<GameObject, Item>();
    private Dictionary<Define.ItemType, Bounds> _bounds { get; set; } = new Dictionary<Define.ItemType, Bounds>();

    private Dictionary<Define.ItemType, List<Material>> _bluePrintMaterials { get; set; } = new Dictionary<Define.ItemType, List<Material>>();

    public override void Init()
    {
    }
    public override void Clear()
    {
        Items.Clear();
        _bounds.Clear();
        _bluePrintMaterials.Clear(); 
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

    public Item CreateBluePrint(Define.ItemType type)
    {
        Item item = Create(type);

        if(item != null)
        {
            if (_bluePrintMaterials.TryGetValue(type, out List<Material> materials) == false)
            {
                AddBluePrintMaterial(item.gameObject, type);
            }

            SetMaterial_BluePrint(item);

            Renderer[] renderers = item.gameObject.GetComponentsInChildren<Renderer>();
            foreach(Renderer renderer in renderers)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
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
            AddBounds(gameObject, type, item.BoundFactor);
        }

        if (item != null)
        {
            if(item.ItemType != type)
            {
                Debug.Log($"ItemType not setup {gameObject.name} ");
            }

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

    private void AddBounds(GameObject gameObject, Define.ItemType type, float boundsFactor)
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
        localBounds.size *= boundsFactor;

        _bounds.Add(type, localBounds);
    }

    private void SetMaterial_BluePrint(Item item)
    {
        if(_bluePrintMaterials.TryGetValue(item.ItemType, out List<Material> materials) == true)
        {
            MeshRenderer[] renderers = item.GetComponentsInChildren<MeshRenderer>();
            
            for(int i = 0; i < renderers.Length; ++i)
            {
                renderers[i].material = materials[i];
            }
        }
    }

    private void AddBluePrintMaterial(GameObject gameObject, Define.ItemType type)
    {
        MeshRenderer[] renderers = gameObject.GetComponentsInChildren<MeshRenderer>();

        List<Material> blendMaterials = new List<Material>();

        foreach(MeshRenderer renderer in renderers)
        {
            Material blendMaterial = new Material(renderer.material);
            SetMaterialTransparent(blendMaterial);

            Color blendCoror = blendMaterial.color;
            blendCoror.a = 0.5f;
            blendMaterial.color = blendCoror;

            blendMaterials.Add(blendMaterial);
        }

        _bluePrintMaterials.Add(type, blendMaterials);
    }

    void SetMaterialOpaque(Material mat)
    {
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
        mat.SetInt("_ZWrite", 1);
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry; // Opaque 큐 설정
    }

    void SetMaterialTransparent(Material mat)
    {
        mat.SetFloat("_Surface", 1); // 0: Opaque, 1: Transparent
        mat.SetFloat("_Blend", 0);   // Blend Mode (Alpha)
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        // 알파 프리멀티플이 적용되지 않게 설정
        mat.SetFloat("_AlphaClip", 0);

        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);

    }

}
