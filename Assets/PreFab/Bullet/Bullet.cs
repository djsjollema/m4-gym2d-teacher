using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Vector3 direction = Vector3.right;
    float speed = 10f;

    [System.NonSerialized]
    public BlueEnemy hitEnemy;

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
            return;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            BlueEnemy enemy = collision.gameObject.GetComponent<BlueEnemy>();
            if (enemy != null)
            {
                enemy.speed = 0;
            }
            Destroy(gameObject);
        }
    }

}
