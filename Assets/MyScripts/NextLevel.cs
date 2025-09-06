using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public string nextLevel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadNext();
        }
    }
    public void LoadNext()
    {
        SceneManager.LoadScene(nextLevel);
    }
}
