
using DG.Tweening;
using UnityEngine;

public class playerInteractions : MonoBehaviour
{
    public float interactRange = 8f;
    public LayerMask interactable;

    TheOutline currentOutline;


    public float rotationAngle = 45f;

    public GameObject qPannel;

    private void Start()
    {
        qPannel.gameObject.SetActive(false);
    }

    private void Update()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 direction = transform.forward;

        Ray ray = new Ray(origin, direction);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange, interactable))
        {
            Debug.DrawRay(origin, direction * hit.distance, Color.red);


            TheOutline outline = hit.collider.GetComponent<TheOutline>();
            if (outline != null)
            {
                if (outline != currentOutline)
                {
                 
                    qPannel.gameObject.SetActive(true);
           
                    currentOutline = outline;
                    currentOutline.OutlineWidth = 6f;


                }


                if (Input.GetKeyDown(KeyCode.Q))
                {
                    Transform target = outline.transform;


                    if (target.parent != null && target.parent.CompareTag("Laser"))
                    {
                        target = target.parent;


                        target.DOKill();

                        target.DORotate(Vector3.up * rotationAngle, 0.5f, RotateMode.WorldAxisAdd)
                        .SetEase(Ease.Linear);

                    }
                }
            }
            else
            {
                ClearOutline();
            }


        }
        else
        {
            ClearOutline();
        }

    
      
    }
    public void ClearOutline()
    {
        if(currentOutline != null)
        {
            currentOutline.OutlineWidth = 0f;
            currentOutline = null;
            qPannel.gameObject.SetActive(false);
        }
    }

}
