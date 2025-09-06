using UnityEngine;
using UnityEngine.UI;

public class HPSlider : MonoBehaviour
{
    public Slider HP;

    public float hp = 100;

    public GameObject player;
    private void Start()
    {
        HP.value = 100;

    }

    public void damaged(float damage)
    {
        HP.value -= damage;
        if (HP.value <= 0) {

            Die();
        
        }
    }

    public void Heal(float heal)
    {
        HP.value += heal;
    }
    public void Die()
    {
        Destroy(player.gameObject);
    }
}
