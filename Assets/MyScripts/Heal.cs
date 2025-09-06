using UnityEngine;

public class Heal : MonoBehaviour
{

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            HPSlider hpslider = FindFirstObjectByType<HPSlider>();
            hpslider.Heal(20);
        }
    }



}
