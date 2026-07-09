using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [SerializeField] BlueEnemy blueEnemyPrefab;
    [SerializeField] Path path;
    [SerializeField] int numberOfEnemies = 5;

    void Start()
    {
        if (path == null)
        {
            path = FindAnyObjectByType<Path>();
        }
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        for (int i = 0; i < numberOfEnemies; i++)
        {
            BlueEnemy instanceOfBlueEnemy = Instantiate(blueEnemyPrefab, transform.position, Quaternion.identity);
            instanceOfBlueEnemy.waypoints = path.waypoints; 
            yield return new WaitForSeconds(2f);
        }
    }
}
