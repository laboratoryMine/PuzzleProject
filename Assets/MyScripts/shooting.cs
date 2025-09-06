using Unity.VisualScripting;
using UnityEngine;

public class shooting : ScriptableObject
{
    Camera cam;

    
    private void Awake()
    {
        cam = FindAnyObjectByType<Camera>();
    
    }
}
