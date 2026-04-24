using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    private float fps;
    public TMPro.TextMeshProUGUI counterFPS;
    void Start()
    {
        InvokeRepeating("GetFPS", 1, 1);
    }

    void GetFPS()
    {
        fps = (int)(1 / Time.unscaledDeltaTime);
        counterFPS.text = "FPS:" + fps.ToString();
    }
}
