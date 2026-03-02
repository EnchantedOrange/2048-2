using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderField : MonoBehaviour
{
    [SerializeField] SettingType settingType;
    [SerializeField] TMP_Text fieldText;
    [SerializeField] Slider slider;

    enum SettingType { fieldWidth, fieldHeight };
    string settingName;
    Func<int> Get;
    Action<int> Set;

    void Start()
    {
        switch (settingType)
        {
            case SettingType.fieldWidth:
                settingName = "Field width";
                Get = () => SettingsController.instance.fieldWidth;
                Set = (v) => SettingsController.instance.fieldWidth = v;
                break;
            case SettingType.fieldHeight:
                settingName = "Field height";
                Get = () => SettingsController.instance.fieldHeight;
                Set = (v) => SettingsController.instance.fieldHeight = v;
                break;
        }

        slider.value = Get();
        UpdateText();
    }

    public void UpdateValue(float value)
    {
        int valueInt = Mathf.RoundToInt(value);
        Set(valueInt);
        UpdateText();
    }

    void UpdateText()
    {
        fieldText.text = $"{settingName}: {Get()}";
    }
}