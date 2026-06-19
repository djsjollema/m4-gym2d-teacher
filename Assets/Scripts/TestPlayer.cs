using UnityEngine;
using UnityEngine.InputSystem;

public class TestPlayer : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
    InputActionMap inputActionMap;
    InputAction inputAction;
    Rigidbody2D rb;

    float speed = 5f;

    private void Awake()
    {
        inputActionMap = inputActionAsset.FindActionMap("TestMap");
        inputAction = inputActionMap.FindAction("Move");

    }

    private void OnEnable()
    {
        inputAction.Enable();
    }

    private void OnDisable()
    {
        inputAction.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        Vector2 movement = inputAction.ReadValue<Vector2>();
        rb.linearVelocity = movement * speed; 
    }
}
