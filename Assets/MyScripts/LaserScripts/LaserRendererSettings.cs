using UnityEngine;


[CreateAssetMenu(fileName ="laser" , menuName ="Laser")]
public class LaserRendererSettings : ScriptableObject
{

    public Color color;
    public float width;
    [SerializeField][Range(1f, 200f)] public float emmsion;

    public void Apply(LineRenderer lineRenderer)
    {
        lineRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
        lineRenderer.material.EnableKeyword("_EMISSION");
        lineRenderer.material.SetColor("_EmissionColor",color * emmsion);

        lineRenderer.startWidth = width;
        lineRenderer.startColor = color;
    }
}
