using UnityEngine;

public class RayCast : MonoBehaviour
{

    public Material red;
    
    public Camera camMain;
    public float timer = 0.2f;
    private void Update()
    {
        timer += Time.deltaTime;
       Debug.DrawRay(transform.position, transform.forward * 100f, Color.red);
            if (Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, 100f))
            {

                if (hit.collider != null)
                {
                    hit.rigidbody.AddForce(transform.up * 10f, ForceMode.Impulse);

                    MeshRenderer rend = hit.collider.gameObject.GetComponent<MeshRenderer>();
                    rend.material = red;
                }

            

        }
     
    }
}
