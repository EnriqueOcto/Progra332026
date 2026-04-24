using SimpleJSON;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static WeatherManager;

public class WeatherManager : MonoBehaviour
{
    [SerializeField] private WeatherData[] weatherData;
    [SerializeField] private UnityType unitType;

    [SerializeField] Light light;

    public string apiURL;
    private string appID = "7fe45acb4f5a69f83c45312aad97613a&";

    private string rawJson;

    public Volume volume;
    private Vignette vignette;
    private ColorAdjustments colorAdjustments;

    public float waitTime;

    public float targetIntensity;
    public float targetSaturation;
    public float lerpSpeed = 2f;

    int randomObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        volume.profile.TryGet<Vignette>(out vignette);
        volume.profile.TryGet<ColorAdjustments>(out colorAdjustments);
        StartCoroutine(RetrieveWeatherData());
    }

    private void Update()
    {
        vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, targetIntensity, Time.deltaTime * lerpSpeed);
        colorAdjustments.saturation.value = Mathf.Lerp(colorAdjustments.saturation.value, targetSaturation, Time.deltaTime * lerpSpeed);
    }

    private int RandomCity()
    {
        randomObject = UnityEngine.Random.Range(0, weatherData.Length);
        Debug.Log(randomObject);
        return randomObject;
    }

    public void SetURL(WeatherData data)
    {
        apiURL = "https://api.openweathermap.org/data/3.0/onecall?" +
            $"lat={data.latitude}&" +
            $"lon={data.longitude}&" +
            $"appID={appID}&" +
            $"units={(unitType == 0? "standar" : (int)unitType == 1? "imperial" : "metric")}&" +
            $"exclude=minutely,hourly,daily,alerts";
        Debug.Log(apiURL);
    }

    IEnumerator RetrieveWeatherData()
    {
        yield return new WaitForSeconds(waitTime);
        SetURL(weatherData[RandomCity()]);

        UnityWebRequest request = new UnityWebRequest(apiURL);
        request.downloadHandler = new DownloadHandlerBuffer();

        yield return request.SendWebRequest();

        if(request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(request.error);
        }
        else
        {
            //Debug.Log("Informacion obtenida");
            rawJson = request.downloadHandler.text;

            DecodeJson();
        }
        StartCoroutine(RetrieveWeatherData());
    }

    private void DecodeJson()
    {
        var currentWeather = JSON.Parse(rawJson);

        weatherData[randomObject].timezone = currentWeather["timezone"].Value;
        weatherData[randomObject].temp = float.Parse(currentWeather["current"]["temp"].Value);
        weatherData[randomObject].description = currentWeather["currnet"]["weather"][0]["description"].Value;

        Debug.Log(currentWeather["timezone"].Value);
        Debug.Log(currentWeather["current"]["temp"].Value);
        Debug.Log(currentWeather["currnet"]["weather"][0]["description"].Value);

        ChangeWeather(randomObject);
    }

    private void ChangeWeather(int randomObject)
    {
        switch (weatherData[randomObject].temp) 
        {
            case float cold when weatherData[randomObject].temp > 0 && weatherData[randomObject].temp < 15:
                {
                    light.colorTemperature = 10251;
                    Debug.Log("entre frio y buen clima");
                    break;
                }
            case float sunny when weatherData[randomObject].temp >= 15 && weatherData[randomObject].temp < 22:
                {
                    light.colorTemperature = 5217;
                    Debug.Log("Como que ya hace calorcito");
                    break;
                }
            case float deadly when weatherData[randomObject].temp >= 22 && weatherData[randomObject].temp < 50:
                {
                    light.colorTemperature = 1500;
                    Debug.Log("DX");
                    break;
                }
        }

        switch (randomObject)
        {
            case 0:
                {
                    targetIntensity = 0.5f;
                    targetSaturation = -60f;
                    colorAdjustments.colorFilter.value = Color.red;
                    break;
                }
            case 1:
                {
                    targetIntensity = 0.75f;
                    targetSaturation = 100f;
                    colorAdjustments.colorFilter.value = Color.blue;
                    break;
                }
            case 2:
                {
                    targetIntensity = 1f;
                    targetSaturation = -100f;
                    break;
                }
            case 3:
                {
                    targetIntensity = 0.5f;
                    targetSaturation = -60f;
                    colorAdjustments.colorFilter.value = Color.red;
                    break;
                }
            case 4:
                {
                    targetIntensity = 0.75f;
                    targetSaturation = 100f;
                    colorAdjustments.colorFilter.value = Color.blue;
                    break;
                }
            case 5:
                {
                    targetIntensity = 1f;
                    targetSaturation = -100f;
                    break;
                }
            case 6:
                {
                    targetIntensity = 0.5f;
                    targetSaturation = -60f;
                    colorAdjustments.colorFilter.value = Color.red;
                    break;
                }
            case 7:
                {
                    targetIntensity = 0.75f;
                    targetSaturation = 100f;
                    colorAdjustments.colorFilter.value = Color.blue;
                    break;
                }
            case 8:
                {
                    targetIntensity = 1f;
                    targetSaturation = -100f;
                    break;
                }
            case 9:
                {
                    targetIntensity = 0.5f;
                    targetSaturation = -60f;
                    colorAdjustments.colorFilter.value = Color.red;
                    break;
                }
            case 10:
                {
                    targetIntensity = 0.75f;
                    targetSaturation = 100f;
                    colorAdjustments.colorFilter.value = Color.blue;
                    break;
                } 
        }

    }

    [Serializable]
    public struct WeatherData
    {
        public string location;

        public float latitude;
        public float longitude;

        public string timezone;
        public float temp;
        public string description;

    }

    public enum UnityType
    {
        Standar, Imperial, Metric
    }
}
