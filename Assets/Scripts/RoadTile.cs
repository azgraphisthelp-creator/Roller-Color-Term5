using UnityEngine;

public class RoadTile : MonoBehaviour
{
    public MeshRenderer meshRenderer;

    [HideInInspector]
    public bool isPainted;

    private Color defaultColor;

    private void Awake()
    {
        defaultColor = meshRenderer.material.color;
        ResetTile();
    }

    public void ResetTile()
    {
        isPainted = false;
        meshRenderer.material.color = defaultColor;
    }
}