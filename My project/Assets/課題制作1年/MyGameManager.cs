using UnityEngine;

public class MyGameManager : MonoBehaviour
{
    public static MyGameManager Instance;
    public PlayerState player;
    public PlayerMove playerMove;
    public BossState boss;
    public Canvas upgradeCanvas;
    public GameObject darkPanel;
    public Canvas[] otherCanvases;
    public AudioSource GameAudio;
    public DeathEffect deathEffect;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void OnPlayerDeath()
    {
        FindObjectOfType<ThirdPersonCamera>().StopCamera();

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 他のUIを非表示
        foreach (var c in otherCanvases)
            c.gameObject.SetActive(false);

        GameAudio.Pause();

        playerMove.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        deathEffect.StartFade();
    }

    public void ShowUpgradeUI()
    {
        if (darkPanel != null) darkPanel.SetActive(true);
        if (upgradeCanvas != null) upgradeCanvas.gameObject.SetActive(true);
    }

    // 攻撃力アップボタン
    public void OnAttackUpgrade()
    {
        player.attackPower += 50;
        EndUpgrade();
    }

    // HPアップボタン
    public void OnHPUpgrade()
    {
        player.maxHP += 150;
        EndUpgrade();
    }

     public void OnSpeedUpgrade()
    {
        playerMove.walkSpeed += 1f;
        playerMove.dashSpeed += 1f;
        EndUpgrade();
    }

    private void EndUpgrade()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // UI非表示
        if (darkPanel != null) darkPanel.SetActive(false);
        if (upgradeCanvas != null) upgradeCanvas.gameObject.SetActive(false);

        // 他UIを再表示
        foreach (var c in otherCanvases)
            c.gameObject.SetActive(true);

        playerMove.enabled = true;

        // ゲーム再開
        Time.timeScale = 1f;

        // Playerリセット
        player.HealFull();
        player.transform.position = Vector3.zero;
        deathEffect.ResetEffect();

        // 敵やボスもリセットする場合ここに追加

        boss.HealFull();
        boss.transform.position = boss.PositionStart;
        FindObjectOfType<ThirdPersonCamera>().ResumeCamera();
    }
}