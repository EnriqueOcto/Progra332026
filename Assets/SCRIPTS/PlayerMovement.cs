using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jump = 2f;
    public float gravity = -9.81f;

    private CharacterController cc;
    private Vector3 velocity;

    Joystick joystick;
    
    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = transform.right * joystick.Horizontal() + transform.forward * joystick.Vertical();
        cc.Move(move * speed * Time.deltaTime);
        
        if (cc.isGrounded && velocity.y < 0) 
        {
            velocity.y = -2f;
        }

        //if (Input.GetKeyDown("Jump") && cc.isGrounded)
        //{
        //    velocity.y = Mathf.Sqrt(jump * -2f * gravity);
        //}

        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }
}
