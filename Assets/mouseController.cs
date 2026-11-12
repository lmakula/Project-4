using UnityEngine;
using UnityEngine.InputSystem;

public class mouseController : MonoBehaviour
{
    private CharacterController controller;
    public float mouseSpeed = 50f;
    public float rotationSpeed = 100f;
    public float jumpHeight = 100f;
    public float gravityValue = -9.81f;
    public GameObject YouWinTextObject;

    public Transform movementCamera;
    public InputActionReference moveAction;
    public InputActionReference jumpAction;

    private float verticalSpeed;

    private void FixedUpdated() {
        if(Input.GetKeyDown(KeyCode.Q)) {
            Debug.Log("Q down");
        } else if(Input.GetKeyUp(KeyCode.Q)) {
            Debug.Log("Q up");
        }
    }

    void Awake() {
        controller = GetComponent<CharacterController>();

    }

    void OnEnable() {
        moveAction.action.Enable();
        jumpAction.action.Enable();
    }

    void OnDisable() {
        moveAction.action.Disable();
        jumpAction.action.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        

        Vector3 forward = movementCamera.forward;
        Vector3 right = movementCamera.right;

        forward.y = 0f;
        right.y =0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = right * input.x + forward * input.y;
        move = Vector3.ClampMagnitude(move, 1f);

        if (move != Vector3.zero) {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        bool isGrounded = controller.isGrounded;
        if(isGrounded && verticalSpeed < 0f) {
            verticalSpeed = -0.5f;
        }

        if(isGrounded && jumpAction.action.WasPressedThisFrame()) {
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
        }

        verticalSpeed += gravityValue * Time.deltaTime;
        Vector3 velocity = move * mouseSpeed;
        velocity.y = verticalSpeed;
        controller.Move(velocity * Time.deltaTime);

        if((controller.collisionFlags & CollisionFlags.Above) != 0 && verticalSpeed > 0f) {
            verticalSpeed = 0f;
        }

        if (jumpAction.action.WasPressedThisFrame())
        {
            Debug.Log("SPACE PRESSED!");
         }


    }


    private void OnTriggerEnter(Collider mouse)
    {
       
       if (mouse.gameObject.CompareTag("Cake")) {
        
            YouWinTextObject.SetActive(true);
            mouse.gameObject.SetActive(false);
        
       }

}

}
       



