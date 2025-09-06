using UnityEngine;

public class RocksDamage : MonoBehaviour
{
    public float damageThreshold = 5f; 
    public int damageAmount = 10;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
      
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject)
        {
            float impactForce = rb.linearVelocity.magnitude;

            if (impactForce >= damageThreshold)
            {
                // damage to hp palyer
                if (collision.gameObject.tag == "NPC")
                {
                    NPCWorker nworker = collision.gameObject.GetComponent<NPCWorker>();
                    nworker.GetDmamaged(damageAmount);
                }
                if (collision.gameObject.tag == "Player")
                {
                    PlayerHp player = collision.gameObject.GetComponent<PlayerHp>();
                    player.TakeDamage(damageAmount);
                }

                }
        }
    }
}
