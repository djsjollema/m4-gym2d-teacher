using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;
    //float movementSpeed = 5;
    Rigidbody2D rb;
    InputActionMap actionMap;
    InputAction Horizontal;

    private void OnEnable()
    {
        actionMap.Enable();
    }

    private void OnDisable()
    {
        actionMap.Disable();
    }

    private void Awake()
    {
        actionMap = inputActions.FindActionMap("Math");
        Horizontal = actionMap.FindAction("Horizontal");
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(Horizontal.ReadValue<float>());
        //rb.linearVelocity =  Horizontal.ReadValue<Vector2>() * movementSpeed;
    }


}
