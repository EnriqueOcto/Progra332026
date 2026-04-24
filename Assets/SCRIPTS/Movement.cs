using UnityEngine;


[RequireComponent(typeof(Rigidbody),typeof(Gravity))]
public class Movement : MonoBehaviour
{
    [SerializeField] public float walkSpeed = 5f;

    private Rigidbody rb;

    [SerializeField] private Device device;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (device == Device.Mobile)
        {
            MobileMove();
        }
        else if (device == Device.Desktop)
        {
            DesktopMove();
        }
    }

    private void MobileMove()
    {
        rb.linearVelocity = new Vector3(InputHandler.Instance.Move().x, 0, InputHandler.Instance.Move().y) * Time.deltaTime * (walkSpeed * 100);
    }

    private void DesktopMove()
    {
        rb.linearVelocity = new Vector3(InputHandler.Instance.Move().x, 0, InputHandler.Instance.Move().y) * Time.deltaTime * (walkSpeed * 100);
    }

    public enum Device
    {
        Desktop, Mobile
    }
}


