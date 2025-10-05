using UnityEngine;
using System.Collections;

public class UIPopUpEffect : MonoBehaviour
{
    public float popDuration = 0.3f;     // how fast it pops in
    public Vector3 startScale = new Vector3(0f, 0f, 0f);
    public Vector3 endScale = Vector3.one; // normal size
    public AnimationCurve popCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        rect.localScale = startScale;
        gameObject.SetActive(false);
    }

    public void ShowPopup()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(PopRoutine());
    }

    public void HidePopup()
    {
        StopAllCoroutines();
        StartCoroutine(ShrinkRoutine());
    }

    IEnumerator PopRoutine()
    {
        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popDuration;
            rect.localScale = Vector3.LerpUnclamped(startScale, endScale, popCurve.Evaluate(t));
            yield return null;
        }
        rect.localScale = endScale;
    }

    IEnumerator ShrinkRoutine()
    {
        float elapsed = 0f;
        Vector3 currentScale = rect.localScale;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popDuration;
            rect.localScale = Vector3.LerpUnclamped(currentScale, startScale, popCurve.Evaluate(t));
            yield return null;
        }
        rect.localScale = startScale;
        gameObject.SetActive(false);
    }
}
