using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [SerializeField] BlueEnemy blueEnemyPrefab;
    int numberOfEnemies = 5;
    Path path;

    void Start()
    {
        path = FindAnyObjectByType<Path>();
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        for (int i = 0; i < numberOfEnemies; i++)
        {
            BlueEnemy instanceOfBlueEnemy = Instantiate(blueEnemyPrefab, transform.position, Quaternion.identity);
            instanceOfBlueEnemy.waypoints = path.waypoints;
            //instanceOfBlueEnemy.transform.position = 
            yield return new WaitForSeconds(2f);
        }
    }
}
