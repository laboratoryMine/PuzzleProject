using UnityEngine;

public class RayCasting : MonoBehaviour
{

  public   Camera cam;
    Transform selectedObj;
    float distFromCam;

    Material mat;
    Color originColor;

    private void Awake()
    {
      
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)){

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
        
                if (Physics.Raycast(ray, out hit))
                {
                if (hit.collider != null)
                {
                    Renderer rend = hit.collider.GetComponent<Renderer>();
                
                    rend.material.color = Color.red;
                    selectedObj = hit.transform;
                    distFromCam = Vector3.Distance(cam.transform.position, hit.point);
                }
            }
        }
        if (Input.GetMouseButton(0)) {
            if (selectedObj != null)
            {
                Vector3 mousePos = Input.mousePosition;
                mousePos.z = distFromCam;
                Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);

                selectedObj.position = worldPos;
            ;

            }
        }
        if (Input.GetMouseButtonUp(0)) {

            Renderer rend = selectedObj.GetComponent<Renderer>();
            rend.material.color = Color.blue;
            selectedObj = null;

         
        }
    }
}
