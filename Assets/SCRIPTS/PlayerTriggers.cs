using UnityEngine;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class PlayerTriggers : MonoBehaviour
{
    //[SerializeField] private List<string> buffs;

    ObjectPooling1 objectPooling;

    public int points = 0;

    public TMPro.TextMeshProUGUI pointsCounter;

    public TMPro.TextMeshProUGUI buffIndicator;

    public Movimiento movement;

    public Timer timer;

    bool doublePoints = false;

    private void Awake()
    {
        objectPooling = FindObjectOfType<ObjectPooling1>();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "TicketAzul":
                {
                    objectPooling.ReturnToList(other.transform, other.gameObject);
                    if(doublePoints)
                    {
                        points += 2;
                    }
                    else
                    {
                        points++;
                    }
                    pointsCounter.text = "Points:" + points;
                    break;
                }
            case "TicketPlateado":
                {
                    objectPooling.ReturnToList(other.transform, other.gameObject);
                    if (doublePoints)
                    {
                        points += 4;
                    }
                    else
                    {
                        points += 2;
                    }
                    pointsCounter.text = "Points:" + points;
                    break;
                }
            case "TicketDorado":
                {
                    objectPooling.ReturnToList(other.transform, other.gameObject);
                    if (doublePoints)
                    {
                        points += 6;
                    }
                    else
                    {
                        points += 3;
                    }
                    pointsCounter.text = "Points:" + points;
                    break;
                }
            case "Faster":
                {
                    objectPooling.ReturnToList(other.transform, other.gameObject);
                    StartCoroutine(SpeedBuff());
                    buffIndicator.text = "Faster";
                    break;
                }
            case "TiempoExtra":
                {
                    objectPooling.ReturnToList(other.transform, other.gameObject);
                    StartCoroutine(DoublePointsBuff());
                    buffIndicator.text = "Double Points";
                    break;
                }
        }
    }

    IEnumerator SpeedBuff()
    {
        movement.Faster();
        Debug.Log("Faster");
        yield return new WaitForSeconds(10);
        Debug.Log("Slowed");
        movement.NormalSpeed();
        buffIndicator.text = " ";
    }

    IEnumerator DoublePointsBuff()
    {
        doublePoints = true;
        Debug.Log("DoublePoints");
        yield return new WaitForSeconds(10);
        doublePoints = false;
        buffIndicator.text = " ";
        Debug.Log("NormalPoints");
    }
}
