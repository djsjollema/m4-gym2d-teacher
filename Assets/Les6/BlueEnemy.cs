using UnityEngine;
using System.Collections;

public class BlueEnemy : MonoBehaviour
{
    [SerializeField] Animator animator;
    public float speed = 2f;
    public Transform[] waypoints;
    //Path path;

    void Start()
    {
        transform.position = waypoints[0].position;
        
    }

    private void Awake()
    {
        //path = FindAnyObjectByType<Path>();
        //Debug.Log(path.waypoints);
    }


    void Update()
    {
        transform.position += Vector3.right * speed *Time.deltaTime;
        if(transform.position.x > 10f)
        {
            Destroy(gameObject);
        }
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
