using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class LaserBeam: MonoBehaviour 
{
  bool activated = false;

    LineRenderer lineRenderer;
    public LaserRendererSettings laserSettings;

    Vector3 sourcePos;

    const float maxDist = 100f;
    List<Vector3> bouncePos;
    int maxBounce = 4;

    LaserSensor prevStruckLaderSensor = null;

    public GameObject inputGo;

  //  public IInput input {  get; private set; }

    private void Awake()
    {
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        laserSettings.Apply(lineRenderer);
       

    }
    private void Start()
    {
        activated = true;
      
    }

    private void FixedUpdate()
    {
        if (!activated) {
            if (prevStruckLaderSensor != null) { 
            LaserSensor.HandleLaser(this, prevStruckLaderSensor, null);
                prevStruckLaderSensor = null;

            
            }
            return;
        }
        sourcePos = transform.position + transform.forward * 2f;
        bouncePos = new List<Vector3>() { sourcePos };

        CastBeam(sourcePos, transform.forward);

        lineRenderer.positionCount = bouncePos.Count;
        lineRenderer.positionCount = bouncePos.Count;
        for (int i = 0; i < bouncePos.Count; i++)
        {
            lineRenderer.SetPosition(i, bouncePos[i]);
        }

    }
    public void CastBeam(Vector3 origin , Vector3 dir)
    {
        if (bouncePos.Count > maxBounce) return;

        var ray  = new Ray(origin, dir);

        bool didHit = Physics.Raycast(ray, out RaycastHit hitinfo , maxDist);
        if (!didHit) { 
        
        var endPoint = origin + dir * maxDist;
            bouncePos.Add(endPoint);
            if (prevStruckLaderSensor != null) {

                LaserSensor.HandleLaser(this, prevStruckLaderSensor, null);
                prevStruckLaderSensor = null;
                    
            }return;
        
        }
        bouncePos.Add(hitinfo.point);

        var reflectiveObj = hitinfo.collider.GetComponent<IlaserReflective>();

        if (reflectiveObj != null)
            reflectiveObj.Reflect(this, ray, hitinfo);

        else
        {
            var currentLaserSensor = hitinfo.collider.GetComponent<LaserSensor>();
            if(currentLaserSensor != prevStruckLaderSensor)
            {
                LaserSensor.HandleLaser(this, prevStruckLaderSensor, currentLaserSensor);
                    prevStruckLaderSensor = currentLaserSensor;
            }
        }



    }
}
