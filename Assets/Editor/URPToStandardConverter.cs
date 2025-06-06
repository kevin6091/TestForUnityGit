using UnityEngine;
using UnityEditor;

public class URPToStandardConverter : EditorWindow
{
    [MenuItem("Tools/Convert URP Materials to Standard")]
    static void ConvertMaterials()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat.shader.name.Contains("Universal Render Pipeline"))
            {
                Color color = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.white;
                Texture mainTex = mat.HasProperty("_BaseMap") ? mat.GetTexture("_BaseMap") : null;

                mat.shader = Shader.Find("Standard");

                if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", color);
                if (mat.HasProperty("_MainTex") && mainTex != null)
                    mat.SetTexture("_MainTex", mainTex);

                Debug.Log($"Converted: {path}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("All URP materials converted to Standard shader.");
    }
}
