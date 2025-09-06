using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI numOfNpcs;


    public GameObject losePanels;
    public GameObject winPanel;

    public TextMeshProUGUI Timer;

    public float startTimer = 60f;
    float timeRemain;
    bool isTiming;

    private void Awake()
    {
        Instance = this;

        NPCWorker.workerAlive = 0;

        losePanels.gameObject.SetActive(false);
        winPanel.gameObject.SetActive(false);
    }

    private void Start()
    {
        timeRemain = startTimer;
        isTiming = true;
    }
    public void UpdateNumNpc(int num)
    {
        numOfNpcs.text = num.ToString();

    }
    private void Update()
    {
        if (isTiming) { 
        
        timeRemain -= Time.deltaTime;

            if (timeRemain <= 0) {

                timeRemain = 0f;
                isTiming=false;
                Lost();
            }

            UpdateTimer(timeRemain);
        }
  
    }

    public void UpdateTimer(float time)
    {
        int seconds = Mathf.CeilToInt(time);
        Timer.text = seconds.ToString();
    }
    public void Lost()
    {
      
        losePanels.SetActive(true);
  

    }
    
    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void winPannel()
    {
        winPanel.gameObject.SetActive (true);
    }

}
