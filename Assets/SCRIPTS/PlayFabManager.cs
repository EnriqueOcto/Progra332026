using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class PlayFabManager : MonoBehaviour
{
    [Header("Create Account")]
    [SerializeField] private TMPro.TMP_InputField CAEmailInput;
    [SerializeField] private TMPro.TMP_InputField CAUsernameInput;
    [SerializeField] private TMPro.TMP_InputField CAPasswordInput;

    [Header("Login")]
    [SerializeField] private TMPro.TMP_InputField LogUsernameInput;
    [SerializeField] private TMPro.TMP_InputField LogPasswordInput;

    [Header("Leaderboards")]
    //public int score;

    [SerializeField] private int passwordMin;
    private string username;

    Action<RegisterPlayFabUserResult> result;

    public GameObject panelLogInCA;

    public TMPro.TextMeshProUGUI Leaderboard;

    public Image avatarImage;

    void Start()
    {
        //if (string.IsNullOrEmpty(PlayFabSharedSettings.DeveloperSecretKey)
        //{
        //    PlayFabSettings.DeveloperSecretKey = "4HDR11US7SIRXMY48QRZEFDM8XKF4E3CWD4URKNGIZ9OWYAGQ9";
        //}

        if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
        {
            PlayFabSettings.TitleId = "C9BF7";
        }
    }

    public void RegisterUser()
    {
        var request = new RegisterPlayFabUserRequest()
        {
            Email = CAEmailInput.text,
            Username = CAUsernameInput.text,
            Password = CAPasswordInput.text,
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, RegisterUserSucces, OnError);
    }

    public void RegisterUserSucces(RegisterPlayFabUserResult result)
    {
        ClosePanels();
    }

    public void LoginWithPlayFab()
    {
        var request = new LoginWithPlayFabRequest()
        {
            Username = LogUsernameInput.text,
            Password = LogPasswordInput.text
        };

        PlayFabClientAPI.LoginWithPlayFab(request, OnLoginSucces, OnError);
    }

    private void OnLoginSucces(LoginResult result)
    {
        Debug.Log("Sesion iniciada correctamente");
        ClosePanels();
    }

    public void UpadteScore(int score)
    {
        var request = new UpdatePlayerStatisticsRequest()
        {
            Statistics = new List<StatisticUpdate>()
            {
                new StatisticUpdate
                {
                    StatisticName = "Score",
                    Value = score
                }
            }
        };

        PlayFabClientAPI.UpdatePlayerStatistics(request, OnUpdateStatisticSucces, OnError);
    }

    private void OnUpdateStatisticSucces(UpdatePlayerStatisticsResult result)
    {
        Debug.Log("Leaderboard actualizado");
    }

    public void OnError(PlayFabError error)
    {
        Debug.Log(error.ToString());
    }

    public void ClosePanels()
    {
        Time.timeScale = 1f;
        panelLogInCA.SetActive(false);
    }

    public void GetLeaderboard()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "Score",
            StartPosition = 0,
            MaxResultsCount = 100
        };

        PlayFabClientAPI.GetLeaderboard(request, OnLeaderboardSuccess, OnError);
    }

    public void OnLeaderboardSuccess(GetLeaderboardResult result)
    {
        var leaderboard = new StringBuilder();
        foreach (var entry in result.Leaderboard)
        {
            leaderboard.AppendLine($"{entry.Position}.- {entry.PlayFabId} - {entry.StatValue}");
            //Leaderboard.text = "Player: " + entry.PlayFabId + " Score: " + entry.StatValue;
            Debug.Log("Player: " + entry.PlayFabId + " Score: " + entry.StatValue);

        }
        Leaderboard.SetText(leaderboard);
    }
}
