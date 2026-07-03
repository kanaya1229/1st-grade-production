using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerState : MonoBehaviour,IDamageable
{
    [Header("ステータス")]
    public int maxHP = 100;
    public int currentHP;
    public int attackPower = 10;

    [Header("HPバー")]
    public Image hpBarFill;
    public Transform hpBarCanvas;

    [Header("無敵時間")]
    public float invincibleTime = 0f;
    private bool isInvincible = false;

    public HPBarUI hpUI;
    void Start()
    {
        currentHP = maxHP;
        UpdateHPBar();
    }

    void Update()
    {
        // HPバーをカメラに向ける
        if (hpBarCanvas != null)
        {
            hpBarCanvas.forward = Camera.main.transform.forward;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHP -= damage;

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
        hpUI.SetHP(currentHP, maxHP);
        StartCoroutine(InvincibleCoroutine());
    }

    void UpdateHPBar()
    {
        if (hpBarFill != null)
        {
            hpBarFill.fillAmount = (float)currentHP / maxHP;
        }
    }

    IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }

    void Die()
    {
        Debug.Log("Player Dead");
        // ここにゲームオーバー処理
        currentHP = 0;
        MyGameManager.Instance.OnPlayerDeath();
    }

    public void HealFull()
    {
        currentHP = maxHP;
        UpdateHPBar();
    }
}
