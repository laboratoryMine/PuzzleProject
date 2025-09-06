using System.Collections;
using UnityEngine;

public class LandSlideRocks : MonoBehaviour
{
    public GameObject[] rocks;

    public float minDelay, maxDelay;


    public Transform[] spawnPoints;

    float SpawnForce = 5f;

    private void Start()
    {
        StartCoroutine(SpawnRocks());
    }
    IEnumerator SpawnRocks()
    {
        while (true)
        {

            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            GameObject rockPrefab = rocks[Random.Range(0, rocks.Length)];

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            GameObject newRock = Instantiate(rockPrefab, spawnPoint.position, spawnPoint.rotation);

            Destroy(newRock, 5f);
            Rigidbody rb = newRock.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(spawnPoint.forward * SpawnForce, ForceMode.Impulse);
            }
        }
    }
}