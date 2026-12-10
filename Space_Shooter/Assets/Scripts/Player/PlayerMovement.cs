using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference shotAction;
    [SerializeField] InputActionReference bombAction;
    Vector2 moveInput;

    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPoint;

    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float minY = -3.5f;
    [SerializeField] private float maxY = 3.5f;

    private bool shotRequested = false;
    private float nextShotTime = 0f;

    private PlayerStats playerStats;

    public void ResetPosition()
    {
        transform.position = Vector3.zero;
        moveInput = Vector2.zero;
    }

    private void Awake(){
        moveInput = Vector2.zero;
        ResetPosition();
        playerStats = GetComponent<PlayerStats>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public float MoveSpeed{
        get { return moveSpeed; }
        set { moveSpeed = value; }
    }

    // Update is called once per frame


    void FixedUpdate()
    {
        transform.position += new Vector3(moveInput.x, moveInput.y, 0) * moveSpeed * Time.fixedDeltaTime;
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, minX, maxX),
            Mathf.Clamp(transform.position.y, minY, maxY),
            transform.position.z
        );
    }

    void Update(){
        if (shotRequested){
            Instantiate(shotPrefab, shotPoint.position, Quaternion.identity);
            shotRequested = false;
        }
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        shotAction.action.Enable();
        bombAction.action.Enable();

        moveAction.action.started += OnMove;
        moveAction.action.canceled += OnMove;
        moveAction.action.performed += OnMove;

        shotAction.action.started += OnShot;
    }

    void OnDisable()
    {
        moveAction.action.Disable();
        shotAction.action.Disable();
        bombAction.action.Disable();

        moveAction.action.started -= OnMove;
        moveAction.action.canceled -= OnMove;
        moveAction.action.performed -= OnMove;

        shotAction.action.started -= OnShot;
    }

    //-------------------------------------------------

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void OnShot(InputAction.CallbackContext context)
    {
        Debug.Log("Shot action performed");
        if (Time.time >= nextShotTime && playerStats.IsRespawning == false){
            shotRequested = true;
            Debug.Log("Shot requested");
            nextShotTime = Time.time + playerStats.ShotRate;
        }
    }

    
}
