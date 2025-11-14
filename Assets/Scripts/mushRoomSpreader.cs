using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpreader : MonoBehaviour
{
    [SerializeField] private GameObject mushroomPrefab;
    [SerializeField] private BoxCollider ground;
    [SerializeField] private int numberOfMushrooms = 10;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < numberOfMushrooms; i++)
        {
            Vector3 spawnPosition = RandomPointInBounds(ground.bounds);
            Instantiate(mushroomPrefab, spawnPosition, Quaternion.identity);
        }

    }

    public static Vector3 RandomPointInBounds(Bounds bounds)
    {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            1f,
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
   
}
