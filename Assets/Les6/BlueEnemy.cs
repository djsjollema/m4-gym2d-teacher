using UnityEngine;
using System.Collections;


public class BlueEnemy : MonoBehaviour
{
    [SerializeField] Animator animator;
    public float speed = 2f;
    public Transform[] waypoints;
    int index = 0;
    int target;

    void Start()
    {
        index = 0;
        transform.position = waypoints[0].position;
    }



    void Update()
    {
        if (index >= waypoints.Length - 1)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 differenceVector = waypoints[index + 1].position - transform.position;
        float distanceSqr = differenceVector.sqrMagnitude;
        Vector3 direction = differenceVector.normalized;
        transform.right = direction;

        if (distanceSqr < 0.0004f)
        {
            index++;
        }

        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            //animator.Play("explosion");
            StartCoroutine(explode());
        }
    }

    IEnumerator explode()
    {
        float timer = 0f;
        animator.Play("explosion");
        while (timer < 1f)
        {
            timer += Time.deltaTime;
            //Debug.Log(timer);
            
            yield return null;
        }
        Destroy(gameObject);
    }
}
