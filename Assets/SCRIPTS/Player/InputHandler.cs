using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance;

    PlayerControls inputs;

    public void Start()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }

        inputs = new PlayerControls();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    public Vector2 Move()
    {
        return inputs.Player.Move.ReadValue<Vector2>();
    }
}
