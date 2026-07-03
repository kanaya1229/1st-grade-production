using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HPBarUI : MonoBehaviour
{
    public Image hpBar;      // 緑バー
    public Image flashImage; // 白エフェクト

    public float flashSpeed = 5f;

    public void SetHP(int current, int max)
    {
        float fill = (float)current / max;

        hpBar.fillAmount = fill;

        StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect()
    {
        flashImage.color = new Color(1, 1, 1, 0.8f);

        while (flashImage.color.a > 0)
        {
            Color c = flashImage.color;
            c.a -= Time.deltaTime * flashSpeed;
            flashImage.color = c;

            yield return null;
        }
    }
}