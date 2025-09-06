using UnityEngine;

public class LaserReflectiveRealistic : MonoBehaviour, IlaserReflective
{

    public GameObject PSFire;

   // bool isHit;

    private float offDelay = 0.1f; // time to wait before turning off
    private float timer = 0f;

    private void Start()
    {
        PSFire.SetActive(false);
    }
    public void Reflect(LaserBeam laser, Ray incoming, RaycastHit hitinfo)
    {

        //isHit = true;
        if (!PSFire.activeSelf) { 
        
        PSFire.SetActive(true);
          //  GameLogic.instance.RecordLit();

        }

        timer = offDelay;
        var outGoingDir = Vector3.Reflect(incoming.direction, hitinfo.normal);
        laser.CastBeam(hitinfo.point, outGoingDir);

 
    }

    private void LateUpdate()
    {
        if ( PSFire.activeSelf) {

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                PSFire.SetActive(false);
            }

        }

     
    }

    public bool IsLit()
    {
        return PSFire.activeSelf;
    }


}
