
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BuildingFromTextures))]
public class BuildingFromTexturesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        BuildingFromTextures building =
            (BuildingFromTextures)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Generate Building",
            GUILayout.Height(35)))
        {
            Generate(building);
        }
    }

    private void Generate(BuildingFromTextures building)
    {
        Transform oldRoot =
            building.transform.Find("__GeneratedBuilding");

        if (oldRoot != null)
            Undo.DestroyObjectImmediate(oldRoot.gameObject);

        GameObject root = new GameObject("__GeneratedBuilding");

        Undo.RegisterCreatedObjectUndo(
            root, "Generate Building");

        Undo.SetTransformParent(
            root.transform,
            building.transform,
            "Parent Building");

        root.transform.localPosition = Vector3.zero;
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        float w = Mathf.Max(0.01f, building.width);
        float h = Mathf.Max(0.01f, building.height);
        float d = Mathf.Max(0.01f, building.depth);

        CreateFace(root.transform, "Front",
            building.front,
            new Vector3(0, h / 2, -d / 2),
            Vector3.zero,
            new Vector2(w, h));

        CreateFace(root.transform, "Back",
            building.back,
            new Vector3(0, h / 2, d / 2),
            new Vector3(0, 180, 0),
            new Vector2(w, h));

        CreateFace(root.transform, "Left",
            building.left,
            new Vector3(-w / 2, h / 2, 0),
            new Vector3(0, 90, 0),
            new Vector2(d, h));

        CreateFace(root.transform, "Right",
            building.right,
            new Vector3(w / 2, h / 2, 0),
            new Vector3(0, -90, 0),
            new Vector2(d, h));

        CreateFace(root.transform, "Roof",
            building.roof,
            new Vector3(0, h, 0),
            new Vector3(90, 0, 0),
            new Vector2(w, d));

        EditorUtility.SetDirty(building);

        Debug.Log("Building Generated: " + building.name);
    }

    private void CreateFace(
        Transform parent,
        string faceName,
        Sprite sprite,
        Vector3 position,
        Vector3 rotation,
        Vector2 size)
    {
        if (sprite == null)
            return;

        GameObject face = new GameObject(faceName);

        Undo.RegisterCreatedObjectUndo(
            face, "Create Building Face");

        face.transform.SetParent(parent, false);

        SpriteRenderer renderer =
            face.AddComponent<SpriteRenderer>();

        renderer.sprite = sprite;
        renderer.color = Color.white;

        Vector2 spriteSize = sprite.bounds.size;

        float scaleX = size.x /
            Mathf.Max(0.0001f, spriteSize.x);

        float scaleY = size.y /
            Mathf.Max(0.0001f, spriteSize.y);

        face.transform.localRotation =
            Quaternion.Euler(rotation);

        face.transform.localScale =
            new Vector3(scaleX, scaleY, 1f);

        // Correctly center sprites with custom pivots.
        Vector3 pivotOffset = new Vector3(
            sprite.bounds.center.x * scaleX,
            sprite.bounds.center.y * scaleY,
            0f);

        face.transform.localPosition =
            position - face.transform.localRotation * pivotOffset;

        Debug.Log(faceName + " Sprite: " + sprite.name);
    }
}
#endif
