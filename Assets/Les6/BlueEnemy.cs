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
        //transform.position += Vector3.right * speed *Time.deltaTime;

        //target = index++;
        if (index >= waypoints.Length)
        {
            //Destroy(gameObject);
        }
        Debug.Log($"index is {index} en target is {target}");
        Vector3 differenceVector = waypoints[index + 1].position - transform.position;
        float distance = differenceVector.magnitude;
        Vector3 direction = differenceVector.normalized;
        if(distance < 0.02f)
        {
            //index++;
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
