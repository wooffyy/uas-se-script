using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TextMeshProUGUI counterText;  
    public TextMeshProUGUI objectiveText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateWheatText(int current, int needed)
    {
        counterText.text = $"Wheat {current}/{needed}";
        objectiveText.text = "Collect " + needed + " wheat";
    }
}
