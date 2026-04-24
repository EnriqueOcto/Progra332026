using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI winText;
    [SerializeField] GameObject Leaderboard;
    float timerTime;
    [SerializeField] public float remainigTime = 60;

    public PlayerTriggers playerTriggers;
    public PlayFabManager playFabManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(remainigTime > 0)
        {
            remainigTime -= Time.deltaTime;
        }
        else if(remainigTime < 0)
        {
            remainigTime = 0;
            timerText.color = Color.red;
            EndGame();
            //if(playerTriggers.points < 40)
            //{
            //    Debug.Log(playerTriggers.points);
            //    playFabManager.UpadteScore(playerTriggers.points);
            //    gameOverText.gameObject.SetActive(true);
            //}
            //else
            //{
            //    winText.gameObject.SetActive(true);
            //}
        }
        int minutes = Mathf.FloorToInt(remainigTime/ 60);
        int seconds = Mathf.FloorToInt(remainigTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void EndGame()
    {
        Leaderboard.gameObject.SetActive(true);
        playFabManager.UpadteScore(playerTriggers.points);
        playFabManager.GetLeaderboard();
        
        Time.timeScale = 1f;
    }
}
