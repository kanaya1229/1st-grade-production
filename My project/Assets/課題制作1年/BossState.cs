using UnityEngine;
using UnityEngine.UI;

public class BossState : MonoBehaviour, IDamageable
{
    [Header("ステータス")]
    public int maxHP = 5000;
    public int currentHP;
    public int attackPower = 150;

    [Header("HPバー")]
    public Image hpBarFill;
    public Transform hpBarCanvas;

    [Header("無敵時間")]
    public float invincibleTime = 0.2f;
    private bool isInvincible = false;

    private BossMove controller;
    public Vector3 PositionStart;
    public HPBarUI hpUI;
    void Start()
    {
        currentHP = maxHP;
        UpdateHPBar();
        PositionStart = transform.position;
        controller = GetComponent<BossMove>();
    }

    void Update()
    {
        if (hpBarCanvas != null && Camera.main != null)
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
        StartCoroutine(InvincibleRoutine());
    }

    System.Collections.IEnumerator InvincibleRoutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }

    void UpdateHPBar()
    {
        if (hpBarFill != null)
        {
            hpBarFill.fillAmount = (float)currentHP / maxHP;
        }
    }

    void Die()
    {
        if (controller != null)
        {
            controller.OnDeath();
        }
    }

    public void HealFull()
    {
        currentHP = maxHP;
        UpdateHPBar();
    }
}