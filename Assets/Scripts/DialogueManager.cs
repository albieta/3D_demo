using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text subtitleText; // <- change from Text to TMP_Text
    public Canvas canvas;         // optional

    private Coroutine currentCoroutine;

    public void ShowDialogue(string speakerName, string text, float duration)
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(DisplayDialogue(speakerName, text, duration));
    }

    private IEnumerator DisplayDialogue(string speakerName, string text, float duration)
    {
        subtitleText.text = $"{speakerName}: {text}";
        subtitleText.enabled = true;

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        subtitleText.enabled = false;
    }
}
