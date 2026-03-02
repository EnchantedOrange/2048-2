using UnityEngine;

public class SettingsController : MonoBehaviour
{
    public int fieldWidth = 4;
    public int fieldHeight = 4;
    int prevFieldWidth, prevFieldHeight;
    public static SettingsController instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        instance.prevFieldWidth = instance.fieldWidth;
        instance.prevFieldHeight = instance.fieldHeight;
    }

    public bool WasSettingChanged()
    {
        return (fieldWidth != prevFieldWidth) || (fieldHeight != prevFieldHeight);
    }
}