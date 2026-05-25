using UnityEngine;
using UnityEngine.UI;

public class LightGameManager : MonoBehaviour
{
    public int totalLights = 5;
    public int lightsOff = 0;
    public GameObject clearPanel;
    public Text statusText;

    void Start()
    {
        Time.timeScale = 1f;
        lightsOff = 0;
        statusText.text = $"²¨¾ß ÇÒ ºÒ: {totalLights}";
    }

    public void RegisterSwitchOff()
    {
        lightsOff++;
        statusText.text = $"²¨¾ß ÇÒ ºÒ: {totalLights - lightsOff}";

        if (lightsOff >= totalLights)
        {
            clearPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
