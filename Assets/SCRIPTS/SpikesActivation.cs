using UnityEngine;
using System.Collections;

public class SpikesActivation : MonoBehaviour
{
    private Coroutine activacion;
    private Coroutine desactivacion;
    public int activationTime;
    public Collider collider;

    public Timer timer;

    private void Awake()
    {
        activacion = StartCoroutine(DeactivateSpikes());
    }

    private IEnumerator ActivateSpikes()
    {
        yield return new WaitForSeconds(activationTime);
        Debug.Log("Activadas");
        collider.enabled = true;
        desactivacion = StartCoroutine(DeactivateSpikes());
    }

    private IEnumerator DeactivateSpikes()
    {
        yield return new WaitForSeconds(activationTime);
        Debug.Log("Desactivadas");
        collider.enabled = false;
        activacion = StartCoroutine(ActivateSpikes());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            timer.EndGame();
        }
    }
}
