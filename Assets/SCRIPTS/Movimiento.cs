using UnityEngine;

public class Movimiento : MonoBehaviour
{
    [SerializeField] public float speed;
    [SerializeField] private Joystick joystick;
    [SerializeField] private Transform cam;

    private void Update()
    {
        float xMovement = joystick.Horizontal();
        float zMovement = joystick.Vertical();

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement = forward * zMovement + right * xMovement;

        transform.position += movement * speed * Time.deltaTime;
    }

    public void Faster()
    {
        speed += 3;
    }

    public void NormalSpeed()
    {
        speed -= 3;
    }
}
