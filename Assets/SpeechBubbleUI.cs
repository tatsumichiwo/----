using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SpeechBubbleUI : MonoBehaviour
{
    public Canvas canvas;
    public Text text;
    public float displayTime = 2f;

    void Awake()
    {
        if (canvas == null)
            canvas = GetComponentInChildren<Canvas>();
        if (text == null)
            text = GetComponentInChildren<Text>();
        if (canvas != null)
            Hide();
    }

    public void Show(string message, float duration = -1)
    {
        if (text == null || canvas == null)
            return;
        text.text = message;
        canvas.enabled = true;
        // 『疲れた…』の時だけSpriteRendererを青色に
        if (message == "疲れた…")
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null && transform.parent != null)
                sr = transform.parent.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = Color.blue;
        }
        StopAllCoroutines();
        StartCoroutine(HideAfter(duration > 0 ? duration : displayTime));
    }

    public void Hide()
    {
        if (canvas != null)
            canvas.enabled = false;
    }

    IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Hide();
    }
}
