using UnityEngine;
using TMPro;
using System.Collections;

public class Scene2Intro : MonoBehaviour
{
    public CanvasGroup introGroup;
    public TMP_Text introText;
    public float showDuration = 5f;

    void Start()
    {
        StartCoroutine(IntroRoutine());
    }

    IEnumerator IntroRoutine()
    {
        introGroup.alpha = 1f;
        introText.text = "Because he failed to complete his work,\ntonight he has to sleep in the cage...";

        yield return new WaitForSeconds(showDuration);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            introGroup.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        introGroup.gameObject.SetActive(false);

        UIManagerScene2.Instance.SetObjective("Find a lockpick");
    }
}
