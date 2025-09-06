using DG.Tweening;
using UnityEngine;

public class DotweenTest : MonoBehaviour
{
    public Transform[] pathP;

    public float speed = 5f;


    private void Start()
    {

        Vector3[] points = new Vector3[pathP.Length];
        for(int i = 0; i < pathP.Length; i++)
        {
            points[i] = pathP[i].position;

            transform.DOPath(points, speed, PathType.CatmullRom).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        }

    }
}
