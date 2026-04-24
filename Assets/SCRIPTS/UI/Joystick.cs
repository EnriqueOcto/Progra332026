using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;

public class Joystick : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private float radialLimit;

    [SerializeField] RectTransform joystick;

    [SerializeField] RectTransform center;

    [SerializeField] private float resetTime;

    [SerializeField] private Vector2 axis;

    private Touch currentTouch;

    private Vector3 firstPos;

    private int touchState;

    public RectTransform margen;

    private bool onUse = false;

    private bool isDragging = false; // para saber si el Lerp se esta arrastrando

    //private Vector2 normalizedPoint;

    private void Start()
    {
        //margen = GetComponent<RectTransform>();
        firstPos = center.transform.position; //indico la posicion inicial del joystick
    }

    private void Update()
    {
        if (touchState == 1)
        {
            foreach (Touch touch in Input.touches)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(margen, touch.position))
                {
                    currentTouch = touch;
                    break;
                }
                else
                {
                    currentTouch = touch;
                }
            }

            switch (currentTouch.phase)
            {
                case TouchPhase.Began:
                    {
                        if (!onUse)
                        {
                            OnTouchDown();
                        }
                        break;
                    }
                case TouchPhase.Moved:
                    {
                        if (!isDragging)
                        {
                            OnTouchDrag();
                        }
                        break;
                    }
                case TouchPhase.Ended:
                    {
                        OnTouchUp();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        if (!isDragging && !onUse)
        {
            joystick.position = Vector3.Lerp(joystick.position, center.position, resetTime * Time.deltaTime);
        }

    }

    public void OnTouchDown()
    {
        onUse = true;
        transform.position = currentTouch.position;
    }
    public void OnTouchDrag()
    {
        Vector2 inputVector;
        
        Vector3 touchPosition = currentTouch.position;  // GUARDA LA POSICION DE MI DEDO

        // mueven el joystick y lo limitan segun el radio definido
        joystick.position = touchPosition; // mueve ell joystick siguiendo el dedo
        Vector3 offset = joystick.position - center.position;
        joystick.localPosition = Vector3.ClampMagnitude(offset, radialLimit); //limita un valor segun lo que se indica

        inputVector = new Vector2(joystick.position.x - center.position.x, joystick.position.y - center.position.y);
        inputVector = (inputVector.magnitude > 1) ? inputVector.normalized : inputVector;

        axis = inputVector;
    }

    public void OnTouchUp()
    {
        onUse = false;
        isDragging = false;
        transform.position = firstPos;
        axis = Vector3.zero;
        touchState = 0;
    }
    public void OnPointerDown(PointerEventData data)
    {
        touchState = 1;
    }

    public float Horizontal()
    {

        return axis.x;
    }

    public float Vertical()
    {

        return axis.y;
    }

}
