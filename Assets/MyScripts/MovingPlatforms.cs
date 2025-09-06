using DG.Tweening;
using UnityEngine;

public class MovingPlatforms : MonoBehaviour
{
    public Transform targetPos;
    public float moveTime = 2f; //how loong
    public Ease ease = Ease.InOutSine;

    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Start()
    {
        Vector3 start = transform.position;
        Vector3 end = targetPos.position;
        rb.DOMove(end, moveTime).SetLoops(-1, LoopType.Yoyo).SetEase(ease);
      
    }

    private void Update()
    {
    
    }
}

