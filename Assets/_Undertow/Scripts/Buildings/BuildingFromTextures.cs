
using UnityEngine;

public class BuildingFromTextures : MonoBehaviour
{
    [Header("Building Textures")]
    public Sprite front;
    public Sprite back;
    public Sprite left;
    public Sprite right;
    public Sprite roof;

    [Header("Building Size")]
    [Min(0.01f)] public float width = 4f;
    [Min(0.01f)] public float height = 8f;
    [Min(0.01f)] public float depth = 4f;

    [Header("Rendering")]
    public bool transparent = false;

    [HideInInspector]
    public Material[] generatedMaterials = new Material[5];
}
