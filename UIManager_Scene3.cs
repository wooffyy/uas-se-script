using UnityEngine;
using TMPro;

public class UIManagerScene3 : MonoBehaviour
{
    public static UIManagerScene3 Instance;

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
