using UnityEngine;
using TMPro;

public class UIManagerScene2 : MonoBehaviour
{
    public static UIManagerScene2 Instance;

    public TMP_Text objectiveText;

    void Awake()
    {
        Instance = this;
    }

    public void SetObjective(string text)
    {
        objectiveText.text = text;
    }
}
