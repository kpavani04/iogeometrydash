using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{   private Rigidbody rb;
    private InputSystem inputActions;
    private bool gravityFlipped;

    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject gameFinish;


    [Header("Movement Settings")]
    public float forwardSpeed = 12f;
    public float gravityStrength = 80f;

    void Awake()
    {
        inputActions = new InputSystem();
    }


    void Start()
    {
        
        rb = GetComponent<Rigidbody>();
        Physics.gravity = new Vector3(0, -gravityStrength, 0);

        // Link input events
        inputActions.Player.Flip.performed += ctx => FlipGravity();
        inputActions.UI.Pause.performed += ctx => TogglePause();
    }

    void Update()
    {
        // Auto-run along X-axis
        rb.linearVelocity = new Vector3(forwardSpeed, rb.linearVelocity.y, 0f);
    }

    private void FlipGravity()
    {
        gravityFlipped = !gravityFlipped;

        // Invert gravity direction
        Physics.gravity = new Vector3(0, gravityFlipped ? gravityStrength : -gravityStrength, 0);

        // Rotate player visually 180 degrees
        transform.Rotate(180f, 0f, 0f);

        Debug.Log("Gravity Flipped!");
    }

    private void TogglePause()
    {
        bool isPaused = Time.timeScale == 0;
        Time.timeScale = isPaused ? 1 : 0;

        Debug.Log(isPaused ? "Game Resumed" : "Game Paused");
    }




    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();
}
