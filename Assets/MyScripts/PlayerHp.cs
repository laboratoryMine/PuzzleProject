using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHp : MonoBehaviour
{

    public float hp = 100;

    float maxhp = 100;

    public Slider hpSlider;

    private void Start()
    {
        hpSlider = FindAnyObjectByType<Slider>();
        hp = maxhp;
        hpSlider.value = hp;
    }
    public void TakeDamage(float amount)
    {
        hp -= amount;
        hpSlider.value = hp;
        if(hp <= 0)
        {
            Reload();
        }
    }

    public void Reload()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
