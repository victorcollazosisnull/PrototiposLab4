using TMPro;
using UnityEngine;

public class SolarEventUI : MonoBehaviour
{
    public TMP_Text text;

    void OnEnable()
    {
        Sun.OnSolarEvent += ShowEvent;
    }

    void OnDisable()
    {
        Sun.OnSolarEvent -= ShowEvent;
    }

    void ShowEvent()
    {
        text.text = "Solar Event!";
    }
}