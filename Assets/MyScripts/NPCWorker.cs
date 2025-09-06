using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class NPCWorker : MonoBehaviour
{


    public Transform[] items;

    public Transform toPlace;
    public float moveTime = 2f;
    public Ease ease = Ease.Linear;


    public Transform carryPos;
    int currentItemIndex = 0;
    enum NpcState { Idle , WalkToItem, CarryTo, Unload}
    NpcState currentState = NpcState.Idle;

    NavMeshAgent agent;

    Animator anim;


    public float hp = 100f;

 public static    int workerAlive;

    private void Awake()
    {
        anim =GetComponent<Animator>();
   
    }
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    
        TransitionToState(NpcState.WalkToItem);

        workerAlive++;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateNumNpc(workerAlive);
        }
    }
    void TransitionToState(NpcState newState)
    {
        currentState = newState;
        switch (currentState) {
            case NpcState.WalkToItem:
                anim.SetBool("Walk", true);
                Transform item = items[currentItemIndex];
                agent.SetDestination(items[currentItemIndex].position);
                break;

case NpcState.CarryTo:
                anim.SetBool("Walk", false);
                AttachItem(items[currentItemIndex]);
                agent.SetDestination(toPlace.position);
                anim.SetBool("Walk", true);

             
                    if (items[currentItemIndex].parent != carryPos)
                {
                    Debug.LogWarning("Item lost! Resetting...");
                    TransitionToState(NpcState.WalkToItem); // Retry
                    return;
                }
                break;

        case NpcState.Unload:
                DetachItem(items[currentItemIndex]);
                anim.SetBool("Walk", false);
                currentItemIndex++;
                if (currentItemIndex < items.Length) {
                    anim.SetBool("Walk", true);
                    TransitionToState(NpcState.WalkToItem);

                }
                else
                {
                  //  anim.SetBool("Walk", false);
                    TransitionToState(NpcState.Idle);
                }
                break;
            case NpcState.Idle:
                // Do nothing or play idle animation
                break;


        }
    }



    void AttachItem(Transform item)
    {

        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;  // Ignore physics while carried
            rb.detectCollisions = false; // Optional: stop collisions while carried
        }

        item.SetParent(carryPos);
        item.localPosition = Vector3.zero;  // snap exactly to the hold position
        item.localRotation = Quaternion.identity;
    }
    void DetachItem(Transform item)
    {
        item.SetParent(null);

        // Re-enable physics
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;   // Allow physics again
            rb.detectCollisions = true;
        }
    }

    private void Update()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance) {

            if (currentState == NpcState.WalkToItem)
                TransitionToState(NpcState.CarryTo);
            else if (currentState == NpcState.CarryTo)
            {
                TransitionToState(NpcState.Unload);
            }
        
        }
    }

    public void GetDmamaged(int amount)
    {
        hp -= amount;
        if (hp <= 0) {

            workerAlive--;
            UIManager.Instance.UpdateNumNpc(workerAlive);
            anim.SetTrigger("Death");
            agent.isStopped = true;
            agent.ResetPath();

            if(workerAlive <= 0)
            {

            }
        
        }
    }
}
