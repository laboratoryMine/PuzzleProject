using UnityEngine;

public class TreesSway : MonoBehaviour
{
    public float swaySpeed = 1f;
    public float swayAmount = 5f;

    private Quaternion startRot;

    void Start()
    {
        startRot = transform.rotation;
    }

    void Update()
    {
        float sway = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        transform.rotation = startRot * Quaternion.Euler(0, sway, 0);
    }
}
