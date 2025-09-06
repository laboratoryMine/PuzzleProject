using System.Linq;
using UnityEngine;

public class GameLogic : MonoBehaviour
{
    public static GameLogic instance;

    public LaserReflectiveRealistic[] reflectors;

    public float allLitDelay = 0.5f;  // Must be lit for 0.5 seconds
    private float litTimer = 0f;

    private void Awake()
    {
        instance = this;
        reflectors = FindObjectsByType<LaserReflectiveRealistic>(FindObjectsSortMode.None);

    }

    private void Update()
    {
        if (AllLit())
        {
            litTimer += Time.deltaTime;
            if (litTimer >= allLitDelay)
            {
                Debug.Log("✅ All reflectors lit at once! YOU WIN!");
                // Trigger win logic
                UIManager.Instance.winPannel();
            }
        }
        else
        {
            litTimer = 0f; // Reset if any reflector is off
        }



        /*   public void RecordLit()
           {
               foreach (GameObject lit in reflectors)
               {

                   var fire = lit.GetComponent<LaserReflectiveRealistic>().PSFire;
                   if (!fire.activeSelf)
                   {
                       return;
                   }
                   Debug.Log("WWinn");*/
    }
    
    private bool AllLit()
    {
        foreach (var r in reflectors)
        {
            if (!r.IsLit())
                return false;
        }
        return true;
    }
}
