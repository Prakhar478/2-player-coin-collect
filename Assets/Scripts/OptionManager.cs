using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsManager : MonoBehaviour
{
    public Slider speedSlider;
    public TMP_Text speedValueText;

    public static float gameSpeed = 1f;

    void Start()
    {
        speedSlider.minValue = 0.5f;
        speedSlider.maxValue = 2f;

        speedSlider.value = gameSpeed;

        UpdateSpeed();
    }

    public void UpdateSpeed()
    {
        gameSpeed = speedSlider.value;

        speedValueText.text = gameSpeed.ToString("0.00") + "x";
    }
}