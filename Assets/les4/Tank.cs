using UnityEngine;

public class Tank : MonoBehaviour
{
    float horizontal;
    float vertical;
    float speed = 5f;

    [SerializeField] Bullet prefabBullet;

    void Start()
    {
        
    }

    void Update()
    {
        horizontal = -Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.forward, horizontal);

        vertical = Input.GetAxis("Vertical");
        transform.Translate(Vector3.right * vertical * speed * Time.deltaTime);


        if (Input.GetKeyDown(KeyCode.Space))
        {
            Bullet instanceOfBullet = Instantiate(prefabBullet, transform.position, transform.rotation);
            instanceOfBullet.direction = transform.right;

        }
    }
}
