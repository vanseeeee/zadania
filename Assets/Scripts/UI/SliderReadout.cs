using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the current value of a slider in a label on the same row.</summary>
[RequireComponent(typeof(Slider))]
public class SliderReadout : MonoBehaviour
{
    public Text Label;
    public string Format = "0";

    private void Awake()
    {
        var slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(Refresh);
        Refresh(slider.value);
    }

    private void Refresh(float value)
    {
        if (Label != null) Label.text = value.ToString(Format);
    }
}
