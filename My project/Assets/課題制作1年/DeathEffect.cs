using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DeathEffect : MonoBehaviour
{
    public Image redPanel;
    public float fadeSpeed = 0.5f;

    public void StartFade()
    {
        StartCoroutine(FadeRed());
    }

    IEnumerator FadeRed()
    {
        float alpha = 0;

        while (alpha < 0.8f)
        {
            alpha += Time.unscaledDeltaTime * fadeSpeed;

            Color c = redPanel.color;
            c.a = alpha;
            redPanel.color = c;

            yield return null;
        }

        MyGameManager.Instance.ShowUpgradeUI();
    }

    public void ResetEffect()
    {
        Color c = redPanel.color;
        c.a = 0f;
        redPanel.color = c;
    }
}