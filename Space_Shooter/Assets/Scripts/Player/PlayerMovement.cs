using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference shotAction;
    [SerializeField] InputActionReference bombAction;

    Vector2 moveInput;

    public void ResetPosition()
    {
        transform.position = Vector3.zero;
        moveInput = Vector2.zero;
    }

    private void Awake(){
        moveInput = Vector2.zero;
        ResetPosition();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("START FUNCIONA");
        
    }

    public float MoveSpeed{
        get { return moveSpeed; }
        set { moveSpeed = value; }
    }

    // Update is called once per frame


    void FixedUpdate()
    {
        transform.position += new Vector3(moveInput.x, moveInput.y, 0) * moveSpeed * Time.fixedDeltaTime;
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        shotAction.action.Enable();
        bombAction.action.Enable();

        moveAction.action.started += OnMove;
        moveAction.action.canceled += OnMove;
        moveAction.action.performed += OnMove;
    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log("Move Input: " + moveInput);
    }
    void OnDisable()
    {
        moveAction.action.Disable();
        shotAction.action.Disable();
        bombAction.action.Disable();

        moveAction.action.started -= OnMove;
        moveAction.action.canceled -= OnMove;
        moveAction.action.performed -= OnMove;
    }
}
