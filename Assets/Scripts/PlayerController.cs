using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 4.2f;
    public float runSpeed = 7f;
    public float jumpHeight = 1.2f;
    public float gravity = -18f;
    CharacterController controller;
    Vector3 verticalVelocity;
    Transform cam;
    public Vector2 MobileMove { get; set; }
    public bool RunHeld { get; set; }
    public bool JumpPressed { get; set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main != null ? Camera.main.transform : null;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector2 input = new Vector2(h,v);
        if (input.sqrMagnitude < 0.01f) input = MobileMove;
        input = Vector2.ClampMagnitude(input,1f);

        Vector3 forward = cam ? cam.forward : Vector3.forward;
        Vector3 right = cam ? cam.right : Vector3.right;
        forward.y=0; right.y=0; forward.Normalize(); right.Normalize();
        Vector3 move = forward*input.y + right*input.x;
        float speed = (Input.GetKey(KeyCode.LeftShift) || RunHeld) ? runSpeed : walkSpeed;
        if(move.sqrMagnitude>0.01f)
        {
            controller.Move(move.normalized*speed*Time.deltaTime);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),12f*Time.deltaTime);
        }

        bool jump = Input.GetKeyDown(KeyCode.Space) || JumpPressed;
        JumpPressed=false;
        if(controller.isGrounded && verticalVelocity.y<0) verticalVelocity.y=-2f;
        if(jump && controller.isGrounded) verticalVelocity.y=Mathf.Sqrt(jumpHeight*-2f*gravity);
        verticalVelocity.y += gravity*Time.deltaTime;
        controller.Move(verticalVelocity*Time.deltaTime);
    }
}
