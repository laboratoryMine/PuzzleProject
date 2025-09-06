using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class OutlineController : MonoBehaviour
{
    Renderer rend;
 Material mat;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        mat = rend.material;
    }

    public void SetOutline(bool state)
    {

      

        mat.SetFloat("_isOut", state ? 1f : 0f);

            }
         }

